using Day02;
using System;
using System.Runtime.ExceptionServices;
// G01 Ürün Kataloğu İşlemleri
//List<String> electronics = new List<String>() { "Mouse", "Keyboard", "Monitor" };
//electronics.Add("Headset"); 
//electronics.Remove("Keyboard");
//Console.WriteLine(electronics.Contains("Mouse") ? "Mouse exists!" : "Mouse does not exist!");
//Console.WriteLine("Current List:");
//foreach (var item in electronics)
//{
//    Console.WriteLine(item);
//}
//Console.WriteLine($"Total items: {electronics.Count}");

//Dictionary<int, string> electronics = new Dictionary<int, string>();
//electronics.Add(101, "Mouse");
//electronics.Add(102, "Keyboard");
//electronics.Add(103, "Monitor");

//Console.WriteLine(electronics.TryGetValue(102, out string item2) ? $"{item2}" : "Item not found!");
//Console.WriteLine(electronics.TryGetValue(999,out string item3) ? $"{item3}" : "Item not found!");

//Console.WriteLine(electronics.TryAdd(101, "Mouse"));

//LINQ linq = new LINQ();
//linq.Code1();
//linq.Code2();

void Menu()
{
    int isMenuOpen = 1;
    ProductManager productManager = new ProductManager();
    Dictionary<int, String> menuList
                 = new Dictionary<int, string>
             {
                { 1,"Ürünleri Listele" },
                { 2,"Ürün Ekle" },
                { 3,"ID ile ara" },
                { 4,"Kategori ile filtrele" },
                { 5,"Ürün Sil" },
                { 6,"Çıkış" }
             };
    var keys = menuList.Keys.ToList();

    
    while (isMenuOpen != 0)
    {
        Console.Clear();
        int option;
        for (int i = 0; i < keys.Count; i += 2)
        {
            Console.Write($"{keys[i]}. {menuList[keys[i]],-25}");

            if (i + 1 < keys.Count)
                Console.Write($"{keys[i + 1]}. {menuList[keys[i + 1]]}");

            Console.WriteLine();
        }
        var r1 = Int32.TryParse(Console.ReadLine(),out option);
        if(r1)
        {
            switch (option)
            {
                case 1:
                    productManager.ListProducts();
                    break;
                case 2:
                    productManager.AddProduct();
                    break;
                case 3:
                    productManager.FindProduct();
                    break;
                case 4:
                    productManager.FilterProducts();
                    break;
                case 5:
                    productManager.RemoveProduct();
                    break;
                case 0:
                    isMenuOpen = 0;
                    break;
                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
            Console.WriteLine("\nDevam etmek için bir tuşa basın...");
            Console.ReadKey();
        }
        else
        {
            isMenuOpen = 0;
        }

    }
}

Menu();
