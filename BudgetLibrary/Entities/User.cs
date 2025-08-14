namespace BudgetApi.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string AzureADUserId { get; set; }
        public string? Username { get; set; }
        public string Email { get; set; }

        // Foreign Key to Budget
        public int? BudgetId { get; set; }
        public Budget? Budget { get; set; }
    }


}
