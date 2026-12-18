namespace CurrencyConverterApp.Models
{
    public class HistoricalStats
    {
        public int AvailableDays { get; private set; }
        public decimal MinRate { get; private set; }
        public decimal MaxRate { get; private set; }
        public decimal AverageRate { get; private set; }

        public HistoricalStats(int availableDays, decimal minRate, decimal maxRate, decimal averageRate)
        {
            AvailableDays = availableDays;
            MinRate = minRate;
            MaxRate = maxRate;
            AverageRate = averageRate;
        }
    }
}
