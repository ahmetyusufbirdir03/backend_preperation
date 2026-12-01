// new project starter
// Console.WriteLine("Hello, World!");

// integers and floating point
//https://learn.microsoft.com/en-us/shows/csharp-for-beginners/numbers-integers-and-math-csharp-for-beginners

//int a = 2100000000;
//int b = 2100000000;
//long c = checked(a + b);
//Console.WriteLine(c);

// Test
//var productName = "Keyboard";
//var price = 100m;
//var quantity = 2;
//var stock = 5;
//var  isForSale = true;
//Console.WriteLine($"Product: {productName}");
//Console.WriteLine($"Price: {price}");
//Console.WriteLine($"Quantity: {quantity}");
//Console.WriteLine($"Stock: {stock}");
//Console.WriteLine($"Is For Sale: {isForSale}");
//Console.WriteLine($"Total Value: {quantity * price}");  

//int day = 4;
//switch (day)
//{
//    case 6:
//        Console.WriteLine("Today is Saturday.");
//        break;
//    case 7:
//        Console.WriteLine("Today is Sunday.");
//        break;
//    default:
//        Console.WriteLine("Looking forward to the Weekend.");
//        break;
//}

List<int> array = new List<int> { 1, 2, 3, 4, 5 };
foreach (int i in array)
{
    Console.WriteLine(i);
}
