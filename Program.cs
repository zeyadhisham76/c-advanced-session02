using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RouteAssignment2
{
    internal class Program
    {
        public class Product
        {
            public string Name { get; set; } = "";
            public string Category { get; set; } = "";
            public decimal Price { get; set; }
            public int Stock { get; set; }
        }

        public static class ProductService
        {
            // Task 01
            // Func<Product, bool>: takes a product and returns true/false.
            // New search rules are passed in as lambdas, so this method never changes.
            public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            {
                var result = new List<Product>();
                foreach (var p in products)
                    if (filter(p))
                        result.Add(p);
                return result;
            }

            // Task 3.1
            // Action<Product>: performs something (printing) and returns nothing.
            // The caller controls the report format.
            public static void PrintReport(List<Product> products, Action<Product> print)
            {
                foreach (var p in products)
                    print(p);
            }

            // Task 3.2
            // Func<Product, TResult>: converts each product into another value.
            public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
            {
                var result = new List<TResult>();
                foreach (var p in products)
                    result.Add(transform(p));
                return result;
            }

            // Task 3.3
            // Predicate<Product>: the built-in delegate meant for yes/no conditions.
            public static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
            {
                var result = new List<Product>();
                foreach (var p in products)
                    if (match(p))
                        result.Add(p);
                return result;
            }
        }
            static void Main()
            {
                // STAND-IN data: replace with the catalog from your assignment.
                var products = new List<Product>
            {
                new Product { Name = "Laptop",     Category = "Electronics", Price = 1200, Stock = 15 },
                new Product { Name = "Mouse",      Category = "Electronics", Price = 25,   Stock = 100 },
                new Product { Name = "T-Shirt",    Category = "Clothing",    Price = 20,   Stock = 50 },
                new Product { Name = "Jacket",     Category = "Clothing",    Price = 150,  Stock = 0 },
                new Product { Name = "Headphones", Category = "Electronics", Price = 80,   Stock = 10 }
            };

                // ---------- Task 01: Smart Product Search ----------
                Action<Product> detailed = p =>
                    Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");

                Console.WriteLine("--- Electronics ---");
                ProductService.PrintReport(
                    ProductService.SearchProducts(products, p => p.Category == "Electronics"), detailed);

                Console.WriteLine("\n--- Cheaper than $50 ---");
                ProductService.PrintReport(
                    ProductService.SearchProducts(products, p => p.Price < 50), detailed);

                Console.WriteLine("\n--- In Stock ---");
                ProductService.PrintReport(
                    ProductService.SearchProducts(products, p => p.Stock > 0), detailed);

                Console.WriteLine("\n--- Clothing under $100 ---");
                ProductService.PrintReport(
                    ProductService.SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100), detailed);

                Console.WriteLine("\n--- Short Report ---");
                ProductService.PrintReport(products, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

                Console.WriteLine("\n--- Detailed Report ---");
                ProductService.PrintReport(products, detailed);

                Console.WriteLine("\n--- Summary List ---");
                var summaries = ProductService.TransformProducts(products, p => $"{p.Name} (${p.Price})");
                foreach (var s in summaries)
                    Console.WriteLine(s);

                Console.WriteLine("\n--- Price Labels ---");
                var labels = ProductService.TransformProducts(products,
                    p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
                foreach (var label in labels)
                    Console.WriteLine(label);

                Console.WriteLine("\n--- Low-Stock Alert ---");
                var lowStock = ProductService.FilterProducts(products, p => p.Stock < 20);
                ProductService.PrintReport(lowStock,
                    p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
            }
        }
    }
}