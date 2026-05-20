namespace CarSharing.Adapter;

public class ExternalPaymentService : IExternalPaymentApi
{
    private string _lastRef = "";
    private bool _lastSuccess;

    public void InitiateCharge(int amountCents, string currencyCode, string description)
    {
        _lastRef = $"EXT-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        _lastSuccess = true;
        Console.WriteLine($"  [ExternalPaymentService] Charge: {amountCents / 100.0:F2} {currencyCode} | \"{description}\" | ref={_lastRef}");
    }

    public void Rollback(string txRef, int amountCents)
    {
        Console.WriteLine($"[ExternalPaymentService] Rollback: {amountCents / 100.0:F2} | ref={txRef}");
        _lastSuccess = false;
    }

    public string GetLastReference() => _lastRef;
    public bool IsChargeSuccessful() => _lastSuccess;
}
