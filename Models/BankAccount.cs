namespace wt_lab6_6minimalapi_vashamirskaya.Models
{
    public class BankAccount
    {
        public int Id { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public string AccountType { get; set; } = string.Empty;
    }
}