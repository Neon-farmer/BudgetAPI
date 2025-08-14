namespace BudgetApi.Models
{
    public class UpdateBudgetSettingsDto
    {
        public int DefaultEnvelopeId { get; set; }
        public int? TitheEnvelopeId { get; set; }
        public bool TitheFeatureEnabled { get; set; }
        public int TithePercentage { get; set; }
        public bool AutoPlan { get; set; } 
    }
}