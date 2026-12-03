using Day04.App;
using Day04.App.PaymentService;
using Day04.CustomerService;
using Day04.OrderService;
using Day04.PaymentService;

Product product1 = new Product(101, "Razer", 250m, "Electronic");
Product product2 = new Product(102, "Razer", 500m, "Electronic");
Customer customer = new Customer(1, "Ayse");
CardPayment cardPayment = new CardPayment();
GiftCardPayment giftCardPayment = new GiftCardPayment();

Order order = new Order(1, customer);
order.AddItem(product1, 2);
order.AddItem(product2, 1);

bool isSuccess = order.Pay(giftCardPayment);

var message = OrderSummaryFormatter.Format(order);
if (isSuccess)
{
    Console.WriteLine(message);
}
else
{
    Console.WriteLine("NotPaid");
}



order.Pay(cardPayment);