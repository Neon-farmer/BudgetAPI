namespace BudgetApi.Models
{
    public class PlanDto
    {
        public int? ID { get; set; }  // Optional for creation
        public string Name { get; set; }
        public int EnvelopeId { get; set; }
        public int Priority { get; set; }
        public decimal MonthlyAmount { get; set; }
        public DateTime StartDate { get; set; }
    }
}