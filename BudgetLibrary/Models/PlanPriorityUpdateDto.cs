namespace BudgetApi.Models
{
    public class PlanPriorityDto
    {
        public int Id { get; set; }  // Changed from PlanId to Id to match frontend
        public int Priority { get; set; }
    }

    public class PlanPrioritiesUpdateDto
    {
        public List<PlanPriorityDto> PlanPriorities { get; set; }
    }
}