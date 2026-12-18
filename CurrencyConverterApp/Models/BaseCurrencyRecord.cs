using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// كلاس مجرد يمثل سجلاً مالياً مرتبطاً بتاريخ محدد.
    /// مبدأ التجريد (Abstraction) والوراثة (Inheritance).
    /// </summary>
    public abstract class BaseCurrencyRecord
    {
        private DateTime _date;

        // مبدأ التغليف (Encapsulation): حماية خاصية التاريخ والتحقق منها عند التعيين
        public DateTime Date
        {
            get { return _date; }
            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                {
                    throw new ArgumentException("تاريخ سجل الصرف غير صالح.");
                }
                _date = value.Date;
            }
        }

        protected BaseCurrencyRecord(DateTime date)
        {
            Date = date;
        }

        // مبدأ تعدد الأشكال (Polymorphism): دالة مجردة يجب على الأصناف الفرعية تنفيذها
        public abstract string GetSummary();

        // دالة افتراضية يمكن للأصناف الفرعية إعادة تعريفها (override)
        public virtual bool IsValid(out string errorMessage)
        {
            if (_date == DateTime.MinValue)
            {
                errorMessage = "التاريخ غير محدد.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}
