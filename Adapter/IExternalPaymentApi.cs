namespace CarSharing.Adapter;

public interface IExternalPaymentApi
{
    void InitiateCharge(int amountCents, string currencyCode, string description);
    void Rollback(string txRef, int amountCents);
    string GetLastReference();
    bool IsChargeSuccessful();
}
