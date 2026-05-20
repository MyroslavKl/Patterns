namespace CarSharing.Payments;

public class OnlinePayment : Payment
{
    public string Provider { get; set; } = "";
    public string TransactionId { get; private set; } = "";

    public override void Process()
    {
        TransactionId = $"TX-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        Status = "completed";
        Console.WriteLine($"  [OnlinePayment] {Amount:F2} UAH via {Provider} | TxID: {TransactionId}");
    }

    public override void Refund()
    {
        Status = "refunded";
        Console.WriteLine($"  [OnlinePayment] Refunded {Amount:F2} UAH via {Provider} | TxID: {TransactionId}");
    }
}
