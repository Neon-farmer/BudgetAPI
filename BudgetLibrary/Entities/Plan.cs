using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BudgetApi.Entities
{
    public class Plan
    {
        public int ID { get; set; }
        public int BudgetId { get; set; }
        [JsonIgnore]
        public Budget Budget { get; set; }
        public string Name { get; set; }
        public int EnvelopeId { get; set; }
        [JsonIgnore]
        public Envelope Envelope { get; set; }
        public int Priority { get; set; }
        public decimal MonthlyAmount { get; set; }
        public decimal PlanBalance { get; set; }
        public DateTime StartDate { get; set; }
    }

}
