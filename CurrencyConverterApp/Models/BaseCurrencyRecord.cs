using System;

namespace CurrencyConverterApp.Models
{
    public abstract class BaseCurrencyRecord
    {
        private DateTime _date;

        public DateTime Date
        {
            get { return _date; }
            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                {
                    throw new ArgumentException("تاريخ السجل غير صالح.");
                }
                _date = value.Date;
            }
        }

        protected BaseCurrencyRecord(DateTime date)
        {
            Date = date;
        }

        public abstract string GetSummary();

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
