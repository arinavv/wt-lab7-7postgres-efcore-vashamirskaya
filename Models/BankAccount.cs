namespace wt_lab7_7postgres_efcore_vashamirskaya.Models;

public class BankAccount
{
    public int Id { get; set; }
    public string OwnerName { get; set; } = "";
    public decimal Balance { get; set; }
    public string AccountType { get; set; } = "";
    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
    public string Description { get; set; } = "";
}