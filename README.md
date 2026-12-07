# نظام تحويل العملات - Currency Converter Application

المشروع النهائي لمساق البرمجة المرئية - قسم نظم المعلومات الإدارية.

تطبيق سطح مكتب بلغة C# (Windows Forms) لعرض أسعار صرف العملات من ملفات JSON يومية، وتحويل المبالغ بين العملات، وحفظ أزواج مفضلة مؤقتاً، وتحليل تغير السعر مقابل الدولار برسم بياني. البرنامج يعمل بدون إنترنت وبدون قاعدة بيانات.

## التشغيل

- Visual Studio 2019 أو 2022، مشروع **Windows Forms App (.NET Framework 4.8)**.
- افتح الملف `CurrencyConverterApp.sln` ثم Start (F5).
- بيانات الدخول: اسم المستخدم `Admin` وكلمة المرور `123`.
- ملفات الأسعار موجودة في مجلد `CurrencyConverterApp/Data` وتنسخ تلقائياً بجانب البرنامج عند البناء (Copy to Output Directory)، ويتم تحميلها عند بدء التشغيل.
- لا يحتاج المشروع أي حزمة NuGet، كل المكتبات المستخدمة موجودة في .NET Framework.

## هيكل المشروع

```
CurrencyConverterApp/
├── Models/      كلاسات البيانات
├── Services/    منطق البرنامج (قراءة الملفات، الأرشيف، التحويل، المفضلة، الإحصاءات)
├── Forms/       الشاشات
├── Data/        ملفات الأسعار اليومية JSON
└── Program.cs   نقطة البداية
TestFiles/       ملفات JSON خاطئة لاختبار الاستيراد
```

## شرح الأصناف (Classes)

### Models

| الصنف | الوظيفة |
|---|---|
| `DailyRates` | أسعار يوم واحد: التاريخ، العملة المرجعية، وقاموس الأسعار. الحقول private والقاموس ما بيتعدل من برا الكلاس، والوصول للسعر عن طريق `GetRate` و `HasCurrency`. |
| `RateFile` | نفس شكل ملف JSON، بستخدمه وقت القراءة فقط وبعدها بحوله لـ `DailyRates`. |
| `RateRow` | صف في جدول الأسعار (الرمز، العملة، لكل دولار). |
| `RatePoint` | نقطة على الرسم البياني (تاريخ + سعر). |

### Services

| الصنف | الوظيفة |
|---|---|
| `IRatesReader` | واجهة (Interface) فيها دالة `Read` لقراءة ملف أسعار. |
| `RatesReaderBase` | كلاس مجرد (abstract) بيطبق الواجهة: بيقرأ الملف وبيتحقق من البيانات (USD = 1، الأسعار موجبة)، أما تحويل النص لكائن فهو دالة abstract اسمها `Parse`. |
| `JsonRatesReader` | بيرث من `RatesReaderBase` وبيعمل override لـ `Parse` باستخدام `JavaScriptSerializer`، وبيتحقق من صيغة التاريخ `yyyy-MM-dd`. |
| `RatesFileException` | استثناء خاص بيرث من `Exception`، بيحمل اسم الملف وسبب الخطأ. |
| `RatesArchive` | أرشيف الأيام مرتب حسب التاريخ، فيه أحدث يوم (`Latest`) والبحث بالتاريخ وأسعار عملة خلال فترة (`GetHistory`). |
| `RatesImporter` | بيستورد مجموعة ملفات للأرشيف، الملف الخاطئ ما بيوقف الباقي وبيرجع قائمة بالأخطاء (`ImportResult`). |
| `ConversionService` | منطق التحويل لحاله ومفصول عن الأزرار: الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر). |
| `FavoritesManager` | قائمة المفضلة بالذاكرة، بيمنع تكرار الزوج. |
| `RateStatistics` | عدد الأيام وأدنى وأعلى سعر والمتوسط لفترة التحليل. |
| `AuthService` | التحقق من بيانات الدخول. |
| `CurrencyNames` | أسماء العملات بالعربي للجدول. |
| `AppData` | كلاس static فيه الكائنات المشتركة بين الشاشات (الأرشيف، المفضلة، خدمة التحويل). |

### Forms

| الصنف | الوظيفة |
|---|---|
| `LoginForm` | شاشة الدخول، كلمة المرور مخفية، وعند الخطأ رسالة ومسح كلمة المرور. |
| `MainForm` | الشاشة الرئيسية: قائمة جانبية يمين قابلة للطي، ومنطقة محتوى (Panel) بتنعرض فيها الصفحات. |
| `BasePage` | الأب لكل الصفحات، فيه دالة virtual اسمها `RefreshPage`. |
| `HomePage` | الصفحة الترحيبية. |
| `RatesPage` | جدول الأسعار حسب التاريخ واستيراد ملفات JSON. |
| `ConverterPage` | التحويل بأحدث الأسعار، تبديل العملات، والإضافة للمفضلة. |
| `FavoritesPage` | جدول المفضلة (عمودين)، استخدام الزوج والحذف والنقر المزدوج. |
| `HistoryPage` | الرسم البياني والإحصاءات لفترة يحددها المستخدم. |
| `PairSelectedEventArgs` | بيانات الحدث لما المستخدم يختار زوج من المفضلة. |
| `UiHelper` | الألوان وتنسيق الجداول ورسائل MessageBox من اليمين لليسار. |

## مبادئ البرمجة الكائنية في المشروع

- **التغليف Encapsulation:** حقول `DailyRates` و `RatesArchive` و `FavoritesManager` كلها private، والتعامل معها من خلال خصائص للقراءة فقط ودوال (مثلاً المفضلة بترجع `AsReadOnly`).
- **التجريد Abstraction:** `RatesReaderBase` كلاس abstract والشاشات بتتعامل مع `IRatesReader` بدون ما تعرف نوع الملف.
- **الوراثة Inheritance:** `JsonRatesReader : RatesReaderBase`، وكل الصفحات بترث من `BasePage`، و `RatesFileException : Exception`، و `PairSelectedEventArgs : EventArgs`.
- **تعدد الأشكال Polymorphism:** الشاشة الرئيسية بتنادي `page.RefreshPage()` على متغير من نوع `BasePage` وكل صفحة بتنفذها بطريقتها (override). وكمان `Parse` بتتنفذ حسب نوع القارئ.
- **الواجهات Interface:** `IRatesReader`، و `RatesImporter` بياخدها بالـ constructor فممكن نضيف قارئ CSV مثلاً بدون تغيير باقي الكود.

## تراكيب البيانات المستخدمة

| التركيب | وين | ليش |
|---|---|---|
| `Dictionary<string, decimal>` | أسعار اليوم في `DailyRates` | البحث عن سعر العملة برمزها سريع ومباشر. |
| `SortedList<DateTime, DailyRates>` | `RatesArchive` | الأيام بتضل مرتبة حسب التاريخ تلقائياً، فأحدث يوم آخر عنصر والتحليل التاريخي بيطلع مرتب. |
| `List<Tuple<string, string>>` | `FavoritesManager` | كل زوج (من، إلى)، و Tuple بيقارن بالقيم فمنع التكرار سهل بـ `Contains`. |
| `List<RateRow>` | مصدر بيانات جدول الأسعار | ربط الجدول بـ `DataSource` مع `DataPropertyName` لكل عمود. |
| `List<RatePoint>` | الرسم البياني والإحصاءات | نقاط الفترة بالترتيب، والإحصاءات بـ LINQ (`Min`, `Max`, `Average`). |

كل المبالغ والأسعار من نوع `decimal` عشان الدقة في الحسابات المالية.

## الأجزاء الجديدة اللي تعلمتها

- **قراءة JSON:** استخدمت `JavaScriptSerializer` من مكتبة `System.Web.Extensions` لأنها موجودة مع .NET Framework وما بتحتاج NuGet. بتحول النص لكائن `RateFile` مباشرة، والقاموس `rates` بيتحول لـ `Dictionary<string, decimal>`.
- **تنسيق التاريخ داخل ComboBox:** عناصر القائمة من نوع `DateTime` نفسه، والعرض بالخاصية `FormatString = "yyyy-MM-dd"` مع `FormattingEnabled = true`، فلما يختار المستخدم بنجيب التاريخ مباشرة بدون تحويل نص.
- **عرض Form داخل Panel:** لازم `TopLevel = false` و `FormBorderStyle = None` و `Dock = Fill` ثم إضافة الفورم لـ `panelContent.Controls` و `Show()`.
- **النقر المزدوج في DataGridView:** حدث `CellDoubleClick`، وإذا `e.RowIndex < 0` يعني النقر على رأس العمود فبتجاهله.
- **الرسم البياني:** أداة `Chart` من `System.Windows.Forms.DataVisualization`، نوع السلسلة `Line`، وكل نقطة بضيفها بـ `AddY` وبحط التاريخ كـ `AxisLabel`. استخدمت `IsXValueIndexed` عشان تظهر بس الأيام الموجودة فعلاً.
- **ErrorProvider:** لإظهار أيقونة خطأ جنب حقل المبلغ لما تكون القيمة غير صحيحة بدون ما تطلع رسالة مع كل حرف.
- **الأرقام في الواجهة العربية:** لما يكون العنصر من اليمين لليسار الويندوز ممكن يعرض الأرقام بالشكل الهندي (٣٫٢٨). خليت حقول المبالغ `RightToLeft = No` مع محاذاة يمين، وفي جدول الأسعار حطيت الحرف `‎` قبل تنسيق الرقم.

## المصادر والمراجع

- Microsoft Learn - JavaScriptSerializer Class: https://learn.microsoft.com/en-us/dotnet/api/system.web.script.serialization.javascriptserializer
- Microsoft Learn - SortedList<TKey,TValue> Class: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sortedlist-2
- Microsoft Learn - ListControl.FormatString Property: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.listcontrol.formatstring
- Microsoft Learn - Form.TopLevel Property: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.toplevel
- Microsoft Learn - DataGridView.CellDoubleClick Event: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.celldoubleclick
- Microsoft Learn - Chart Class (DataVisualization): https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datavisualization.charting.chart
- Microsoft Learn - ErrorProvider Class: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.errorprovider
- Microsoft Learn - OpenFileDialog.Multiselect Property: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog.multiselect
- Microsoft Learn - Control.RightToLeft Property: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.righttoleft
- Microsoft Learn - DateTime.TryParseExact Method: https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryparseexact

## حالات الاختبار (Test Cases)

| # | الاختبار | الخطوات | النتيجة المتوقعة |
|---|---|---|---|
| 1 | دخول صحيح | Admin / 123 | تفتح الشاشة الرئيسية |
| 2 | كلمة مرور خاطئة | Admin / 1234 | رسالة خطأ، تمسح كلمة المرور، والنظام لا يفتح |
| 3 | حقول فارغة | الضغط على تسجيل الدخول بدون إدخال | رسالة تنبيه |
| 4 | إغلاق شاشة الدخول | زر X | البرنامج ينتهي |
| 5 | تغيير التاريخ | أسعار العملات: اختيار 2026-12-01 ثم 2026-12-05 | سعر ILS يتغير من 3.2482 إلى 3.2839، عدد العملات 11 |
| 6 | استيراد ملفات خاطئة | استيراد ملفات مجلد TestFiles | `2026-12-08.json` ينضاف للتواريخ، والباقي يظهر سبب رفضه (تاريخ خاطئ، سعر سالب، بدون USD، JSON تالف) |
| 7 | تحويل مباشر | 100 USD إلى ILS (أسعار 12-01) | 324.82 |
| 8 | تحويل عكسي | 100 ILS إلى USD (أسعار 12-01) | 30.79 |
| 9 | تحويل بين عملتين | 1000 ILS إلى JOD (أسعار 12-01) | 218.27 |
| 10 | أحدث الأسعار | شاشة التحويل: 100 USD إلى ILS | 328.3900 ILS و 1 USD = 3.283900 ILS |
| 11 | مبلغ غير صحيح | كتابة -5 أو abc ثم تحويل | أيقونة خطأ ورسالة، لا يظهر ناتج |
| 12 | تبديل العملات | الضغط على تبديل العملات | تتبادل العملتان ويتحدث الناتج |
| 13 | منع التكرار بالمفضلة | إضافة USD إلى ILS مرتين | صف واحد فقط ورسالة أن الزوج موجود |
| 14 | استخدام الزوج | نقر مزدوج على صف بالمفضلة | تفتح شاشة التحويل بنفس العملتين |
| 15 | نقر على رأس العمود | نقر مزدوج على عنوان العمود | لا يحدث شيء |
| 16 | حذف من المفضلة | تحديد صف ثم حذف المحدد | يختفي الصف |
| 17 | تسجيل الخروج | تسجيل الخروج ثم الدخول مرة ثانية | ترجع شاشة الدخول، والمفضلة فارغة |
| 18 | التحليل التاريخي | ILS من 2026-12-01 إلى 2026-12-05 | 5 نقاط، أدنى 3.2482، أعلى 3.2904 |
| 19 | ترتيب التواريخ | من تاريخ بعد إلى تاريخ | رسالة تنبيه |
| 20 | فترة بدون بيانات | من 2026-11-01 إلى 2026-11-10 | رسالة لا توجد بيانات، بدون اختلاق قيم |
