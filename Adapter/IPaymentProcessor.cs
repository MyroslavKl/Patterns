namespace CarSharing.Adapter;

public interface IPaymentProcessor
{
    bool ProcessPayment(double amount, string currency);
    bool RefundPayment(string transactionId, double amount);
    string GetTransactionId();
}
