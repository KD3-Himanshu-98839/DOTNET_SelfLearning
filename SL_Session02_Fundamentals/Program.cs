namespace SL_Session02_Fundamentals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Console Application and ILDASM

            Console.WriteLine("Session 2 - .NET Fundamentals");

            #endregion

            #region Q2 - Object Creation, Method Calls and Exception Handling

            Calculator calculator = new Calculator();

            int result = calculator.Add(10, 20);
            Console.WriteLine("Addition = " + result);

            Console.WriteLine("Subtraction = " + Calculator.Subtract(20, 10));

            try
            {
                int division = calculator.Divide(10, 0);
                Console.WriteLine(division);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block executed!");
            }

            #endregion

            Console.ReadLine();
        }
    }

    public class Calculator
    {
        public Calculator()
        {
            Console.WriteLine("Calculator Object Created!");
        }

        public int Add(int a, int b)
        {
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Divide(int a, int b)
        {
            return a / b;
        }
    }
}
