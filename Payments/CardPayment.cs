namespace CarSharing.Payments;

public class CardPayment : Payment
{
    public string CardNumber { get; set; } = "";
    public string ExpiryDate { get; set; } = "";

    public override void Process()
    {
        Status = "completed";
        string masked = CardNumber.Length >= 4 ? $"****{CardNumber[^4..]}" : CardNumber;
        Console.WriteLine($"  [CardPayment] Charged {Amount:F2} UAH to card {masked} (exp {ExpiryDate})");
    }

    public override void Refund()
    {
        Status = "refunded";
        Console.WriteLine($"  [CardPayment] Refunded {Amount:F2} UAH to card.");
    }
}
