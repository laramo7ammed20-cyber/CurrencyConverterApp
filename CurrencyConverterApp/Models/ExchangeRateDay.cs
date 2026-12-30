using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Models
{
    public class ExchangeRateDay
    {
        //يربط كلمة "date" الموجودة داخل ملف JSON بخاصية Date في C#.
        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("base")]
        public string BaseCurrency { get; set; }

        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates { get; set; }

        public ExchangeRateDay()
        {
            Rates = new Dictionary<string, decimal>();
        }
    }
}
