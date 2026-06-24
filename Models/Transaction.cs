namespace SmartPayAPI.Models
{
    public class Transaction
{
    public int Id { get; set; }
    public required string SenderMobile { get; set; }
    public required string ReceiverMobile { get; set; }
    public decimal Amount { get; set; }
    public required string Type { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}
}
