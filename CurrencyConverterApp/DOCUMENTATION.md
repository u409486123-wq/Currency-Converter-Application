# توثيق مشروع نظام تحويل العملات (CurrencyConverterApp)

تطبيق مكتبي بلغة **C#** و**Windows Forms (.NET Framework 4.7.2)** يعمل دون اتصال بالإنترنت وبدون قاعدة بيانات، ويعتمد على ملفات JSON يومية لأسعار الصرف.

---

## 1. الأصناف والواجهات ومبادئ OOP

- **التجريد (Abstraction):**
  - `BaseCurrencyRecord` (`Models/BaseCurrencyRecord.cs`): كلاس مجرد يمثل سجلاً مالياً مرتبطاً بتاريخ.
  - `BaseRateService` (`Services/BaseRateService.cs`): كلاس مجرد للخدمات المشتركة.
  - الواجهات (`Interfaces/`): `IRateRepository`، `IConverterService`، `IFavoritesService`، `IAnalyticsService`.
- **التغليف (Encapsulation):**
  - حماية الخصائص عبر `private set` و`protected set` والتحقق من القيم في البانيات والخصائص (مثل `Date` في `BaseCurrencyRecord` و`Rates` في `ExchangeRateFile`).
- **الوراثة (Inheritance):**
  - `ExchangeRateFile` يرث من `BaseCurrencyRecord`.
  - `JsonRateRepository` و`CurrencyConverterService` و`InMemoryFavoritesService` و`RateAnalyticsService` ترث من `BaseRateService`.
- **تعدد الأشكال (Polymorphism):**
  - إعادة تعريف `IsValid` و`GetSummary` في `ExchangeRateFile`، و`Equals` و`GetHashCode` في `CurrencyPair`، و`ServiceName` في الخدمات.
  - حقن الخدمات في الشاشات عبر الواجهات (`IRateRepository`, `IConverterService`, `IFavoritesService`, `IAnalyticsService`).

---

## 2. تراكيب البيانات المستخدمة

| التركيب | الاستخدام | الموقع |
|---|---|---|
| `Dictionary<string, decimal>` | تخزين أسعار العملات اليومية مقابل `USD` | `ExchangeRateFile.Rates` |
| `SortedList<DateTime, ExchangeRateFile>` | أرشفة ملفات الأسعار مرتبة زمنياً | `JsonRateRepository._archive` |
| `List<CurrencyPair>` | حفظ أزواج العملات المفضلة في الذاكرة خلال الجلسة | `InMemoryFavoritesService._favorites` |
| `List<HistoricalPoint>` | نقاط البيانات التاريخية للرسم البياني والإحصاء | `RateAnalyticsService.GetCurrencyHistory` |

---

## 3. حالات الاختبار والتحقق

| # | الاختبار | المدخلات / الإجراء | النتيجة المتوقعة والفعلية |
|---|---|---|---|
| 1 | تسجيل الدخول | `Admin` / `123` ثم كلمة مرور خاطئة | دخول صحيح يفتح `MainForm`؛ كلمة مرور خاطئة تعرض رسالة خطأ وتمسح حقل كلمة المرور. |
| 2 | أسعار العملات | التبديل من `01-12-2026` إلى `05-12-2026` | عرض 11 عملة، وتغير سعر `ILS` من `3.2482` إلى `3.2839`. |
| 3 | المفضلة | إضافة `USD -> ILS` مرتين ثم النقر المزدوج على الصف | يمنع التكرار ويُبقي صفاً واحداً؛ النقر المزدوج يفتح شاشة التحويل بالزوج `USD -> ILS`. |
| 4 | التحليل التاريخي | عملة `ILS` للفترة `2026-12-01` إلى `2026-12-05` | عرض **5 نقاط**، أدنى سعر `3.2482`، أعلى سعر `3.2904`، المتوسط `3.2693`. |

---

## 4. المراجع

- Microsoft Docs — Windows Forms (.NET Framework 4.7.2)
- Microsoft Docs — `System.Web.Script.Serialization.JavaScriptSerializer`
- Microsoft Docs — `System.Windows.Forms.DataVisualization.Charting`
