using System.Xml.Linq;

namespace Day02
{
    public class ProductManager
    {
        List<(int Id, string Name, decimal Price, string Category)> products
            = new List<(int Id, string Name, decimal Price, string Category)>
        {
            (101, "Mouse", 250m, "Elektronik"),
            (102, "Keyboard", 500m, "Elektronik"),
            (103, "Notebook", 80m, "Ofis"),
            (104, "Pen", 20m, "Ofis")
        };

        public void AddProduct()
        {
            // variables
            int id;
            String name;
            decimal price;
            String category;

            Console.WriteLine("Enter an ID:");
            var r1 = Console.ReadLine();
            if (!Int32.TryParse(r1, out id))
            {
                Console.WriteLine("Enter a number Please!");
                return;
            }
            if (id <= 0)
            {
                Console.WriteLine("ID must be greater than 0");
                return;
            }

            var isIdExist = products
                .Any(p => p.Id == id);

            if (isIdExist)
            {
                Console.WriteLine("ID must be unique");
                return;
            }

            Console.WriteLine("Enter a product name:");
            name = Console.ReadLine()!;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Enter a name Please!");
                return;
            }

            Console.WriteLine("Enter a product category:");
            category = Console.ReadLine()!;
            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("Enter a name Please!");
                return;
            }

            Console.WriteLine("Enter a product price:");
            var r2 = Console.ReadLine();
            if (!decimal.TryParse(r2, out price))
            {
                Console.WriteLine("Enter a number Please!");
                return;
            }

            if (price < 0)
            {
                Console.WriteLine("Enter a number greater than 0!");
                return;
            }

            products.Add((id,name,price,category));

            Console.WriteLine("Product is added.");
        }

        public void ListProducts()
        {

            if (!products.Any())
            {
                Console.WriteLine("No Products!");
                return;
            }

            var orderedProductList = products.OrderBy(p => p.Price);

            foreach (var p in orderedProductList)
            {
                Console.WriteLine($"{p.Id}, {p.Name}, {p.Price}, {p.Category}");
            }
        }

        public void FindProduct()
        {
            int id;
            Console.WriteLine("Enter a product ID");
            var isIdNumber = Int32.TryParse(Console.ReadLine(),out id);
            if (!isIdNumber)
            {
                Console.WriteLine("Enter a number please!");
                return;
            }

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product.Id == 0)
            {
                Console.WriteLine("Product not found");
                return;
            }
            else
            {
                Console.WriteLine($"{product.Id}, {product.Name}, {product.Price}, {product.Category}");
            }
        }

        public void FilterProducts()
        {
            Console.WriteLine("Enter a category:");
            var category = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("Enter a category Please!");
                return;
            }

            var filteredProductList = products
               .Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))  
               .ToList();

            if (!filteredProductList.Any())
            {
                Console.WriteLine("No products found in this category.");
                return;
            }

            foreach (var p in filteredProductList)
            {
                Console.WriteLine($"{p.Id}, {p.Name}, {p.Price}, {p.Category}");
            }
        }

        public void RemoveProduct()
        {
            int id;
            Console.WriteLine("Enter an ID:");
            var r1 = Console.ReadLine();
            if (!Int32.TryParse(r1, out id))
            {
                Console.WriteLine("Enter a number Please!");
                return;
            }
            if (id <= 0)
            {
                Console.WriteLine("ID must be greater than 0");
                return;
            }

            var productToDelete = products
                .FirstOrDefault(p => p.Id == id);

            if (productToDelete.Id == 0)
            {
                Console.WriteLine($"{id} is not exist!");
                return;
            }

            products.Remove(productToDelete);

            Console.WriteLine($"Product {productToDelete.Id} is deleted.");
        }
    }
}
