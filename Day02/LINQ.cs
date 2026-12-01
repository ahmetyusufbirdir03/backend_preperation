namespace Day02
{
    public class LINQ
    {
        List<int> numbers = new() { 30, 10, 50, 20 };
        public void Code1()
        {
            numbers = numbers
                .Where(n => n > 20)
                .OrderByDescending(n => n)
                .Select(n => n * 3)
                .ToList();

            foreach (var item in numbers)
            {
                Console.WriteLine(item);
            }
        }

        public void Code2()
        {
            var products = new List<(int Id, string Name,
                decimal Price, string Category)>
            {
                (101, "Mouse", 250m, "Elektronik"),
                (102, "Keyboard", 500m, "Elektronik"),
                (103, "Notebook", 80m, "Ofis"),
                (104, "Pen", 20m, "Ofis")
            };

            var priceMin100 = products
                .Where(p => p.Price >= 100)
                .ToList();

            products.Add((105, "Cable", 150m, "Elektronik"));

            Console.WriteLine("Products");
            foreach(var item in products)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Filtered list");
            foreach (var item in priceMin100)
            {
                Console.WriteLine(item);
            }
        }
    }
}
