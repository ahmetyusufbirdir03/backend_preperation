using Day03;
using Day03.G01;
using Day03.G02;
using Day03.G03;

//var account = new Account("Ali");
//account.Deposit(50m);
//Console.WriteLine(account.Balance);


// G01
Product product1 = new Product(101,"Razer",250m,"Electronic");
Product product2 = new Product(102, "Razer", 500m, "Electronic");
Customer customer = new Customer(1, "Ayse");
CardPayment cardPayment = new CardPayment();

Order order = new Order(1, customer);
order.AddItem(product1, 2);
order.AddItem(product2, 1);

Console.WriteLine($"Total: {order.Total}, Line : {order.ItemCount} ");


order.Pay(cardPayment);