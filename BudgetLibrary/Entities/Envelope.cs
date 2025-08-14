using BudgetApi.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BudgetApi.Entities
{
    public class Envelope
    {
        public int Id { get; set; }
        public int? BudgetId { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public bool IsSystemEnvelope => Id == Constants.IncomeEnvelopeId || Id == Constants.ExpenseEnvelopeId;
        [JsonIgnore]
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        [JsonIgnore]
        public ICollection<Plan> Plans { get; set; } = new List<Plan>();

    }

}
