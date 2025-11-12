namespace ExpenseManagementAPI.Models.DTOs
{
    public class ApprovalResult
    {
        public bool Success { get; set; }
        public bool NeedsBudgetRequest { get; set; }
        public decimal ShortfallAmount { get; set; }
        public decimal ExpenseAmount { get; set; }
        public string? ExpenseDescription { get; set; }
        public string? CategoryName { get; set; }
        public decimal CurrentBudget { get; set; }
        public decimal CurrentUsed { get; set; }
    }
}
