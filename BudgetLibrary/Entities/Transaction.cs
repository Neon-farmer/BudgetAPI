using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BudgetApi.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        public int BudgetId { get; set; }
        [JsonIgnore]
        public Budget Budget { get; set; }

        public int EnvelopeId { get; set; }
        [JsonIgnore]
        public Envelope Envelope { get; set; }

        public string Notes { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

}
