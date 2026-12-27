using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp.Models
{
    public class DailyRateRecord
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal PerDollar { get; set; }

        public class RateRow
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public decimal PerDollar { get; set; }
        }

        public class DailyRatesPayload
        {
            public string Date { get; set; }
            public List<RateRow> Rates { get; set; }
        }
    }
}
