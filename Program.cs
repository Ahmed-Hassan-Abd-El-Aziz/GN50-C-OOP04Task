namespace GN50_C_OOP04Task_C_OOP04Task;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the task sheet above it.
internal class Program
{
    #region Requirement 1
    // 1. Create the PaymentMethod Type (Abstract Class) Create an abstract class named
    // PaymentMethod that contains the following members: Amount (decimal) — the payment amount, set
    // through the constructor. PrintReceipt() — a shared (concrete) method that prints a receipt
    // showing the payment type and the amount. Pay() — an abstract method (no body) that each
    // payment type must implement in its own way. Note: The PaymentMethod class cannot be
    // instantiated directly.
    public abstract class PaymentMethod
    {
        protected PaymentMethod(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");
            Amount = amount;
        }

        public decimal Amount { get; }

        public void PrintReceipt() => Console.WriteLine($"Receipt: {GetType().Name} - {Amount:N2}");

        public abstract void Pay();
    }
    #endregion

    #region Requirement 2
    // 2. Create the IRefundable Type (Interface) Create an interface named IRefundable that
    // contains: Refund() — a method with no body that must be implemented by any refundable
    // payment.
    public interface IRefundable
    {
        void Refund();
    }
    #endregion

    #region Requirement 3
    // 3. Create the CashPayment Type Create a class named CashPayment that: Inherits from
    // PaymentMethod. Implements Pay() to display that the amount is paid in cash. Is NOT refundable
    // (does not implement IRefundable).
    public class CashPayment : PaymentMethod
    {
        public CashPayment(decimal amount) : base(amount) { }

        public override void Pay() => Console.WriteLine($"{Amount:N2} paid in cash.");
    }
    #endregion

    #region Requirement 4
    // 4. Create the CreditCardPayment Type Create a class named CreditCardPayment that: Inherits
    // from PaymentMethod and implements IRefundable. Implements Pay() to display that the amount is
    // paid with a credit card. Implements Refund() to display that the amount is refunded to the
    // credit card. Payment types summary: Payment Type Inherits / Implements Refundable?
    // CashPayment PaymentMethod No CreditCardPayment PaymentMethod, IRefundable Yes
    public class CreditCardPayment : PaymentMethod, IRefundable
    {
        public CreditCardPayment(decimal amount) : base(amount) { }

        public override void Pay() => Console.WriteLine($"{Amount:N2} paid with a credit card.");

        public void Refund() => Console.WriteLine($"{Amount:N2} refunded to the credit card.");
    }
    #endregion

    static void Main(string[] args)
    {

    }
}
