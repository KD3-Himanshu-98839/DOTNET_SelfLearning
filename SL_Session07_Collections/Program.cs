namespace SL_Session07_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Shopping Cart System

            Console.WriteLine("Q1 - Shopping Cart System");

            ShoppingCart cart = new ShoppingCart();

            cart.AddProduct(new Product(){ Id = 1, Name = "Keyboard", Price = 800 }, 2);
            cart.AddProduct(new Product(){ Id = 2, Name = "Mouse", Price = 400 }, 1);
            cart.AddProduct(new Product(){ Id = 1, Name = "Keyboard", Price = 800 }, 1);
            cart.DisplayCart();

            Console.WriteLine("\nAfter updating quantity and removing Mouse:");
            cart.UpdateQuantity(1, 2);
            cart.RemoveProduct(2);
            cart.DisplayCart();

            #endregion

            List<Product> products = new List<Product>()
            {
                new Product(){ Id = 3, Name = "Monitor", Price = 9000 },
                new Product(){ Id = 1, Name = "Keyboard", Price = 800 },
                new Product(){ Id = 2, Name = "Mouse", Price = 400 },
                new Product(){ Id = 4, Name = "Headphone", Price = 800 }
            };

            #region Q2 - Generic Sorting using IComparable

            Console.WriteLine("\nQ2 - Sorting by Id using IComparable<Product>");
            products.Sort();

            foreach (Product product in products)
            {
                Console.WriteLine(product.Id + " | " + product.Name + " | " + product.Price);
            }

            #endregion

            #region Q3 - Generic Sorting using IComparer

            Console.WriteLine("\nQ3 - Sorting by Price using IComparer<Product>");
            products.Sort(new ProductPriceComparer());

            foreach (Product product in products)
            {
                Console.WriteLine(product.Id + " | " + product.Name + " | " + product.Price);
            }

            #endregion

            #region Q4 - List, Dictionary, Queue, Stack and HashSet

            Console.WriteLine("\nQ4 - List");
            List<string> names = new List<string>() { "Himanshu", "Arnav", "Geetish" };
            names.Add("Jayesh");
            names.Remove("Jayesh");

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("\nDictionary");
            Dictionary<int, string> students = new Dictionary<int, string>();
            students.Add(1, "Himanshu");
            students.Add(2, "Arnav");
            students[2] = "Geetish";

            foreach (KeyValuePair<int, string> student in students)
            {
                Console.WriteLine(student.Key + " | " + student.Value);
            }

            Console.WriteLine("\nQueue - FIFO");
            Queue<string> orders = new Queue<string>();
            orders.Enqueue("Order 1");
            orders.Enqueue("Order 2");
            Console.WriteLine("First Order: " + orders.Peek());
            Console.WriteLine("Served: " + orders.Dequeue());

            Console.WriteLine("\nStack - LIFO");
            Stack<string> history = new Stack<string>();
            history.Push("Page 1");
            history.Push("Page 2");
            Console.WriteLine("Current Page: " + history.Peek());
            Console.WriteLine("Back From: " + history.Pop());

            Console.WriteLine("\nHashSet - Unique Elements");
            HashSet<string> cities = new HashSet<string>();
            cities.Add("Pune");
            cities.Add("Mumbai");
            bool isAdded = cities.Add("Pune");
            Console.WriteLine("Duplicate Pune added: " + isAdded);

            foreach (string city in cities)
            {
                Console.WriteLine(city);
            }

            #endregion

            Console.ReadLine();
        }
    }

    public class Product : IComparable<Product>
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }

        public int CompareTo(Product? other)
        {
            if (other == null)
            {
                return 1;
            }

            return Id.CompareTo(other.Id);
        }
    }

    public class ProductPriceComparer : IComparer<Product>
    {
        public int Compare(Product? p1, Product? p2)
        {
            if (p1 == p2)
            {
                return 0;
            }

            if (p1 == null)
            {
                return -1;
            }

            if (p2 == null)
            {
                return 1;
            }

            int result = p1.Price.CompareTo(p2.Price);

            if (result == 0)
            {
                result = p1.Id.CompareTo(p2.Id);
            }

            return result;
        }
    }

    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }
    }

    public class ShoppingCart
    {
        private Dictionary<int, CartItem> cartItems = new Dictionary<int, CartItem>();

        public void AddProduct(Product product, int quantity)
        {
            if (quantity <= 0 || product.Price < 0)
            {
                Console.WriteLine("Invalid quantity or price!");
                return;
            }

            if (cartItems.ContainsKey(product.Id))
            {
                cartItems[product.Id].Quantity += quantity;
            }
            else
            {
                cartItems.Add(product.Id, new CartItem(product, quantity));
            }
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            if (quantity > 0 && cartItems.ContainsKey(productId))
            {
                cartItems[productId].Quantity = quantity;
            }
            else
            {
                Console.WriteLine("Invalid product or quantity!");
            }
        }

        public void RemoveProduct(int productId)
        {
            if (!cartItems.Remove(productId))
            {
                Console.WriteLine("Product not found!");
            }
        }

        public decimal CalculateTotal()
        {
            decimal total = 0;

            foreach (CartItem item in cartItems.Values)
            {
                total = total + item.Product.Price * item.Quantity;
            }

            return total;
        }

        public void DisplayCart()
        {
            Console.WriteLine("Id | Product | Price | Quantity | Amount");

            foreach (CartItem item in cartItems.Values)
            {
                decimal amount = item.Product.Price * item.Quantity;

                Console.WriteLine(item.Product.Id + " | " +
                                  item.Product.Name + " | " +
                                  item.Product.Price + " | " +
                                  item.Quantity + " | " + amount);
            }

            Console.WriteLine("Cart Total = " + CalculateTotal());
        }
    }
}
