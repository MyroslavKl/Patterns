namespace CarSharing.Adapter;

public class PaymentAdapter : IPaymentProcessor
{
    private readonly IExternalPaymentApi _external;
    private string _txId = "";

    public PaymentAdapter(IExternalPaymentApi external) => _external = external;

    public bool ProcessPayment(double amount, string currency)
    {
        int cents = (int)(amount * 100);
        _external.InitiateCharge(cents, currency, "CarSharing payment");
        _txId = _external.GetLastReference();
        return _external.IsChargeSuccessful();
    }

    public bool RefundPayment(string transactionId, double amount)
    {
        int cents = (int)(amount * 100);
        _external.Rollback(transactionId, cents);
        return true;
    }

    public string GetTransactionId() => _txId;
}
