namespace CarSharing.Payments;

public class CashPayment : Payment
{
    public double ReceivedAmount { get; set; }
    public double Change => ReceivedAmount - Amount;

    public override void Process()
    {
        Status = "completed";
        Console.WriteLine($"  [CashPayment] Received {ReceivedAmount:F2} UAH, change {Change:F2} UAH.");
    }

    public override void Refund()
    {
        Status = "refunded";
        Console.WriteLine($"  [CashPayment] Returned {Amount:F2} UAH cash.");
    }
}
