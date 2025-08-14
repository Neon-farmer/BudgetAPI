namespace BudgetApi.Models
{
    public class TransactionDto
    {
        public int? Id { get; set; }  // Optional for creation
        public int EnvelopeId { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }
}