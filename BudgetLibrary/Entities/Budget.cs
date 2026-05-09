using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BudgetApi.Entities
{
    public class Budget
    {
        public Budget()
        {
            TithePercentage = 10;
            TitheFeatureEnabled = false;
            AutoPlan = false; 
        }

        public int Id { get; set; }
        public bool TitheFeatureEnabled { get; set; }
        public int? TitheEnvelopeId { get; set; }
        public Envelope? TitheEnvelope { get; set; }
        public int? TithePercentage { get; set; }
        public int DefaultEnvelopeId { get; set; }
        public Envelope? DefaultEnvelope { get; set; }
        public DateTime? LastPlanApplied { get; set; }  
        public bool AutoPlan { get; set; }       
        [JsonIgnore]
        public ICollection<User>? Users { get; set; } = new List<User>();
        public ICollection<Plan>? Plans { get; set; } = new List<Plan>();
        public ICollection<Envelope>? Envelopes { get; set; } = new List<Envelope>();
        public ICollection<Transaction>? Transactions { get; set; } = new List<Transaction>();
    }
}