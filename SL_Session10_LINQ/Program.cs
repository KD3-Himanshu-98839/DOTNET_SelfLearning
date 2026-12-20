using System.Linq;

namespace SL_Session10_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Product Inventory System using LINQ

            Console.WriteLine("Q1 - Product Inventory System");

            Inventory inventory = new Inventory();

            inventory.AddProduct(new Product(){ Id = 1, Name = "Keyboard", Category = "Electronics", Price = 800, Quantity = 10 });
            inventory.AddProduct(new Product(){ Id = 2, Name = "Mouse", Category = "Electronics", Price = 400, Quantity = 15 });
            inventory.AddProduct(new Product(){ Id = 3, Name = "Monitor", Category = "Electronics", Price = 9000, Quantity = 5 });
            inventory.AddProduct(new Product(){ Id = 4, Name = "Notebook", Category = "Stationery", Price = 80, Quantity = 30 });
            inventory.AddProduct(new Product(){ Id = 5, Name = "Pen", Category = "Stationery", Price = 20, Quantity = 50 });
            inventory.AddProduct(new Product(){ Id = 6, Name = "Chair", Category = "Furniture", Price = 2500, Quantity = 8 });

            Console.WriteLine("All Products:");
            Inventory.DisplayProducts(inventory.GetProducts());

            Product? productFound = inventory.GetProductById(2);

            if (productFound != null)
            {
                Console.WriteLine("\nProduct Found: " + productFound.Name);
            }

            inventory.UpdateQuantity(2, 20);

            // Add and remove a sample product to demonstrate Delete.
            inventory.AddProduct(new Product(){ Id = 7, Name = "Table", Category = "Furniture", Price = 3000, Quantity = 2 });
            inventory.RemoveProduct(7);

            List<Product> products = inventory.GetProducts();

            Console.WriteLine("\nUpdated Products:");
            Inventory.DisplayProducts(products);

            #endregion

            #region Q2 - Filter Products by Price

            Console.WriteLine("\nQ2 - Products with Price greater than 500 (Query Syntax)");

            var result1 = (from product in products
                           where product.Price > 500
                           select product).ToList();

            Inventory.DisplayProducts(result1);

            Console.WriteLine("\nSame Filter (Extension Method Syntax)");

            var result2 = products.Where(p => p.Price > 500).ToList();

            Inventory.DisplayProducts(result2);

            #endregion

            #region Q3 - Group Products by Category

            Console.WriteLine("\nQ3 - Group Products by Category");

            var categoryGroups = from product in products
                                 group product by product.Category;

            foreach (var category in categoryGroups)
            {
                Console.WriteLine("Category: " + category.Key);
                Inventory.DisplayProducts(category);
            }

            #endregion

            #region Q4 - Order Products using Multiple Fields

            Console.WriteLine("\nQ4 - Order by Category, then Price (Descending)");

            var sortedProducts = products.OrderBy(p => p.Category)
                                         .ThenByDescending(p => p.Price)
                                         .ThenBy(p => p.Name)
                                         .ToList();

            Inventory.DisplayProducts(sortedProducts);

            #endregion

            #region Q5 - Calculate Aggregate Totals

            Console.WriteLine("\nQ5 - Aggregate Totals");

            Console.WriteLine("Total Products = " + products.Count());
            Console.WriteLine("Total Quantity = " + products.Sum(p => p.Quantity));
            Console.WriteLine("Total Stock Value = " + products.Sum(p => p.Price * p.Quantity));
            Console.WriteLine("Minimum Price = " + products.Min(p => p.Price));
            Console.WriteLine("Maximum Price = " + products.Max(p => p.Price));
            Console.WriteLine("Average Price = " + products.Average(p => p.Price).ToString("F2"));

            #endregion

            #region Q6 - SelectMany(), GroupBy() and ToDictionary()

            Console.WriteLine("\nQ6 - GroupBy()");

            var groups = products.GroupBy(p => p.Category).ToList();

            foreach (var group in groups)
            {
                Console.WriteLine(group.Key + " | " + group.Count() +
                                  " products | Quantity = " + group.Sum(p => p.Quantity));
            }

            Console.WriteLine("\nSelectMany() - Flatten grouped products into one sequence");

            var allProducts = groups.SelectMany(g => g).ToList();

            Inventory.DisplayProducts(allProducts);

            Console.WriteLine("\nToDictionary() - Product Id as Key");

            Dictionary<int, Product> productDictionary =
                products.ToDictionary(p => p.Id, p => p);

            foreach (KeyValuePair<int, Product> item in productDictionary)
            {
                Console.WriteLine(item.Key + " | " + item.Value.Name);
            }

            Console.WriteLine("\nCustom Extension Method - InStock()");

            var inStock = products.InStock().ToList();

            Inventory.DisplayProducts(inStock);

            #endregion

            Console.ReadLine();
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class Inventory
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            bool isAlreadyExists = products.Any(p => p.Id == product.Id);

            if (isAlreadyExists || product.Price < 0 || product.Quantity < 0)
            {
                Console.WriteLine("Invalid or duplicate product!");
                return;
            }

            products.Add(product);
        }

        public Product? GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetProducts()
        {
            return products.ToList();
        }

        public void UpdateQuantity(int id, int quantity)
        {
            Product? product = GetProductById(id);

            if (product == null || quantity < 0)
            {
                Console.WriteLine("Invalid product or quantity!");
                return;
            }

            product.Quantity = quantity;
        }

        public void RemoveProduct(int id)
        {
            Product? product = GetProductById(id);

            if (product != null)
            {
                products.Remove(product);
            }
        }

        public static void DisplayProducts(IEnumerable<Product> products)
        {
            foreach (Product product in products)
            {
                Console.WriteLine(product.Id + " | " +
                                  product.Name + " | " +
                                  product.Category + " | " +
                                  product.Price + " | " +
                                  product.Quantity);
            }
        }
    }

    public static class ProductExtensions
    {
        public static IEnumerable<Product> InStock(this IEnumerable<Product> products)
        {
            return products.Where(p => p.Quantity > 0);
        }
    }
}
