using System;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// كلاس مجرد أساسي لجميع خدمات النظام.
    /// يطبق مبادئ التجريد (Abstraction) والوراثة (Inheritance) وتعدد الأشكال (Polymorphism).
    /// </summary>
    public abstract class BaseRateService
    {
        // مبدأ تعدد الأشكال (Polymorphism): خاصية افتراضية تعرّف اسم الخدمة
        public virtual string ServiceName
        {
            get { return "خدمة أسعار الصرف الأساسية"; }
        }

        /// <summary>
        /// التحقق من صحة رمز العملة وتنسيقه بشكل موحد.
        /// </summary>
        protected string ValidateCurrencyCode(string code, string fieldLabel)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException(string.Format("يرجى تحديد {0}.", fieldLabel));
            }

            return code.Trim().ToUpperInvariant();
        }

        /// <summary>
        /// تقريب سعر الصرف إلى 4 خانات عشرية باستخدام النوع decimal.
        /// </summary>
        protected virtual decimal RoundRate(decimal rate)
        {
            return Math.Round(rate, 4, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// تقريب المبلغ المالي إلى خانتين عشريتين باستخدام النوع decimal.
        /// </summary>
        protected virtual decimal RoundAmount(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
    }
}
