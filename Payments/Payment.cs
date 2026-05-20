namespace CarSharing.Payments;

public abstract class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Status { get; protected set; } = "pending";

    public abstract void Process();
    public abstract void Refund();
    public string GetStatus() => Status;
}
