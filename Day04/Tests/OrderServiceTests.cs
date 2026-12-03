using Day04.CustomerService;
using Day04.OrderService;
using Day04.PaymentService;

namespace Day04.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public void Total_WithTwoLines_Returns1000()
        {
            // Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Product keyboard = new Product(
                102, "Keyboard", 500m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            // Act
            order.AddItem(mouse, 2);
            order.AddItem(keyboard, 1);

            // Assert
            Assert.Equal(1000m, order.Total);
            Assert.Equal(2, order.ItemCount);
        }

        [Fact]
        public void OrderNotChange_WhenProductPriceChange()
        {
            // Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Product keyboard = new Product(
                102, "Keyboard", 500m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);
            order.AddItem(mouse, 2);
            order.AddItem(keyboard, 1);

            // Act
            mouse.ChangePrice(300m);

            // Assert
            Assert.Equal(1000m, order.Total);
            Assert.Equal(300m, mouse.Price);
            Assert.Equal(2, order.ItemCount);
        }

        [Fact]
        public void ItemCount0_Throws_ArguamentOutOfRangeException()
        {
            //Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Product keyboard = new Product(
                102, "Keyboard", 500m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            //Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(mouse, 0));
            Assert.Equal(0, order.ItemCount);
        }

        [Fact]
        public void EmptyOrder_CardPayment_ReturnsFalse()
        {
            //Arrange
            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            CardPayment cardPayment = new CardPayment();

            // Act
            bool result = order.Pay(cardPayment);

            //Assert
            Assert.False(order.IsPaid);
            Assert.False(result);
        }

        [Fact]
        public void EmptyOrder_BankTransferPayment_ReturnsFalse()
        {
            //Arrange
            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            BankTransferPayment bankTransferPayment = new BankTransferPayment();

            // Act
            bool result = order.Pay(bankTransferPayment);

            //Assert
            Assert.False(order.IsPaid);
            Assert.False(result);
        }

        [Fact]
        public void Order_NotPaid_MoreThanOnce()
        {
            //Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            CardPayment cardPayment = new CardPayment();

            order.AddItem(mouse, 1);

            //Act
            bool result_true = order.Pay(cardPayment);
            bool result_false = order.Pay(cardPayment);


            //Assert
            Assert.True(result_true);
            Assert.False(result_false);
            Assert.True(order.IsPaid);

        }

    }
}
