namespace SL_Session09_ExceptionAndEvents
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 and Q2 - Custom Exceptions and Multiple Catch Blocks

            Console.WriteLine("Q1 and Q2 - Custom Exception Hierarchy and Multiple Catch Blocks");
            OrderService service = new OrderService();

            // Each order demonstrates a different catch block.
            for (int choice = 1; choice <= 4; choice++)
            {
                try
                {
                    if (choice == 1)
                    {
                        service.PlaceOrder(0, 5, 1000);
                    }
                    else if (choice == 2)
                    {
                        service.PlaceOrder(10, 5, 1000);
                    }
                    else if (choice == 3)
                    {
                        service.PlaceOrder(2, 5, 100);
                    }
                    else
                    {
                        service.PlaceOrder(2, 5, 1000);
                    }
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine("Validation: " + ex.Message);
                }
                catch (InventoryException ex)
                {
                    Console.WriteLine("Inventory: " + ex.Message);
                }
                catch (PaymentException ex)
                {
                    Console.WriteLine("Payment: " + ex.Message);
                }
                catch (OrderException ex)
                {
                    Console.WriteLine("Order: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            #endregion

            #region Q3 - Inner Exceptions

            Console.WriteLine("\nQ3 - Inner Exceptions");

            try
            {
                service.MakePayment("abc");
            }
            catch (PaymentException ex)
            {
                Console.WriteLine("Outer Exception: " + ex.Message);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception Type: " + ex.InnerException.GetType().Name);
                    Console.WriteLine("Inner Exception: " + ex.InnerException.Message);
                }
            }

            #endregion

            #region Q4 - Observer Pattern using Interfaces

            Console.WriteLine("\nQ4 - Observer Pattern using Interfaces");

            StockPublisher publisher = new StockPublisher();

            IStockObserver email = new EmailObserver();
            IStockObserver sms = new SmsObserver();

            publisher.Attach(email);
            publisher.Attach(sms);

            publisher.SetStock(5);

            publisher.Detach(sms);
            publisher.SetStock(2);

            #endregion

            #region Q5 - Observer Pattern using Events and Delegates

            Console.WriteLine("\nQ5 - Observer Pattern using Events and Delegates");

            Account account = new Account(1000);

            EmailService emailService = new EmailService();
            SmsService smsService = new SmsService();

            account.LowBalance += emailService.SendEmail;
            account.LowBalance += smsService.SendSms;

            account.Withdraw(600);

            account.LowBalance -= smsService.SendSms;

            account.Withdraw(100);

            #endregion

            Console.ReadLine();
        }
    }

    public class OrderException : Exception
    {
        public OrderException(string message) : base(message)
        {
        }

        public OrderException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class PaymentException : OrderException
    {
        public PaymentException(string message) : base(message)
        {
        }

        public PaymentException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class InventoryException : OrderException
    {
        public InventoryException(string message) : base(message)
        {
        }
    }

    public class ValidationException : OrderException
    {
        public ValidationException(string message) : base(message)
        {
        }
    }

    public class OrderService
    {
        public void PlaceOrder(int quantity, int stock, decimal balance)
        {
            if (quantity <= 0)
            {
                throw new ValidationException("Quantity must be greater than zero!");
            }

            if (quantity > stock)
            {
                throw new InventoryException("Insufficient Stock!");
            }

            decimal total = quantity * 200;

            if (balance < total)
            {
                throw new PaymentException("Insufficient Balance!");
            }

            Console.WriteLine("Order Placed Successfully! Amount = " + total);
        }

        public void MakePayment(string amount)
        {
            try
            {
                decimal payment = Convert.ToDecimal(amount);
                Console.WriteLine("Payment Amount = " + payment);
            }
            catch (FormatException ex)
            {
                throw new PaymentException("Invalid Payment Amount!", ex);
            }
        }
    }

    public interface IStockObserver
    {
        void Update(int stock);
    }

    public class StockPublisher
    {
        private List<IStockObserver> observers = new List<IStockObserver>();
        private int stock;

        public void Attach(IStockObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void Detach(IStockObserver observer)
        {
            observers.Remove(observer);
        }

        public void SetStock(int stock)
        {
            this.stock = stock;
            NotifyObservers();
        }

        private void NotifyObservers()
        {
            foreach (IStockObserver observer in observers)
            {
                observer.Update(stock);
            }
        }
    }

    public class EmailObserver : IStockObserver
    {
        public void Update(int stock)
        {
            Console.WriteLine("Email: Updated Stock = " + stock);
        }
    }

    public class SmsObserver : IStockObserver
    {
        public void Update(int stock)
        {
            Console.WriteLine("SMS: Updated Stock = " + stock);
        }
    }

    public class BalanceEventArgs : EventArgs
    {
        public decimal Balance { get; set; }
    }

    public delegate void BalanceHandler(object sender, BalanceEventArgs e);

    public class Account
    {
        public decimal Balance { get; private set; }

        public event BalanceHandler? LowBalance;

        public Account(decimal balance)
        {
            Balance = balance;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
            {
                Console.WriteLine("Invalid withdrawal!");
                return;
            }

            Balance = Balance - amount;
            Console.WriteLine("Balance = " + Balance);

            if (Balance < 500)
            {
                if (LowBalance != null)
                {
                    LowBalance(this, new BalanceEventArgs() { Balance = Balance });
                }
            }
        }
    }

    public class EmailService
    {
        public void SendEmail(object sender, BalanceEventArgs e)
        {
            Console.WriteLine("Email: Low Balance Alert! Balance = " + e.Balance);
        }
    }

    public class SmsService
    {
        public void SendSms(object sender, BalanceEventArgs e)
        {
            Console.WriteLine("SMS: Low Balance Alert! Balance = " + e.Balance);
        }
    }
}
