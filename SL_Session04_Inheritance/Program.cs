namespace SL_Session04_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Static and Instance Constructor

            Console.WriteLine("Q1 - Static and Instance Constructor");
            Employee emp1 = new Employee();
            Employee emp2 = new Employee();

            #endregion

            #region Q2 - Constructor Chaining using base() and this()

            Console.WriteLine("\nQ2 - Constructor Chaining");
            Student student = new Student();
            student.ShowDetails();

            #endregion

            #region Q3 - Method Overriding

            Console.WriteLine("\nQ3 - Method Overriding");
            Animal animal = new Dog();
            animal.MakeSound();

            #endregion

            #region Q4 - Method Hiding

            Console.WriteLine("\nQ4 - Method Hiding");
            Parent parent = new Child();
            Child child = new Child();
            parent.Show();
            child.Show();

            #endregion

            #region Q5 - Singleton Pattern

            Console.WriteLine("\nQ5 - Singleton Pattern");
            Logger logger1 = Logger.GetInstance();
            Logger logger2 = Logger.GetInstance();
            logger1.Log("First message");
            logger2.Log("Second message");
            Console.WriteLine("Same object: " + Object.ReferenceEquals(logger1, logger2));

            #endregion

            #region Q6 - Template Method Pattern

            Console.WriteLine("\nQ6 - Template Method Pattern");
            Report report1 = new PDFReport();
            report1.GenerateReport();

            Console.WriteLine();
            Report report2 = new ExcelReport();
            report2.GenerateReport();

            #endregion

            Console.ReadLine();
        }
    }

    public class Employee
    {
        static Employee()
        {
            Console.WriteLine("Static Constructor Called!");
        }

        public Employee()
        {
            Console.WriteLine("Instance Constructor Called!");
        }
    }

    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
            Console.WriteLine("Person Parameterized Constructor");
        }
    }

    public class Student : Person
    {
        public int RollNo { get; set; }

        public Student() : this("Himanshu", 1)
        {
            Console.WriteLine("Student Default Constructor");
        }

        public Student(string name, int rollNo) : base(name)
        {
            RollNo = rollNo;
            Console.WriteLine("Student Parameterized Constructor");
        }

        public void ShowDetails()
        {
            Console.WriteLine(RollNo + " | " + Name);
        }
    }

    public class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Animal makes sound");
        }
    }

    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dog barks");
        }
    }

    public class Parent
    {
        public void Show()
        {
            Console.WriteLine("Parent Show Method");
        }
    }

    public class Child : Parent
    {
        public new void Show()
        {
            Console.WriteLine("Child Show Method");
        }
    }

    public sealed class Logger
    {
        private static readonly Logger logger = new Logger();

        private Logger()
        {
            Console.WriteLine("Logger Object Created!");
        }

        public static Logger GetInstance()
        {
            return logger;
        }

        public void Log(string message)
        {
            Console.WriteLine("Log: " + message);
        }
    }

    public abstract class Report
    {
        protected abstract void Create();
        protected abstract void Validate();
        protected abstract void Save();

        // Fixed algorithm, implemented step by step by derived classes.
        public void GenerateReport()
        {
            Create();
            Validate();
            Save();
        }
    }

    public class PDFReport : Report
    {
        protected override void Create()
        {
            Console.WriteLine("PDF Report Created");
        }

        protected override void Validate()
        {
            Console.WriteLine("PDF Report Validated");
        }

        protected override void Save()
        {
            Console.WriteLine("PDF Report Saved");
        }
    }

    public class ExcelReport : Report
    {
        protected override void Create()
        {
            Console.WriteLine("Excel Report Created");
        }

        protected override void Validate()
        {
            Console.WriteLine("Excel Report Validated");
        }

        protected override void Save()
        {
            Console.WriteLine("Excel Report Saved");
        }
    }
}
