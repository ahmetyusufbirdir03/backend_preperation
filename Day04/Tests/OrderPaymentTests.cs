using Day04.CustomerService;
using Day04.OrderService;
using Day04.PaymentService;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day04.Tests
{
    public class OrderPaymentTests
    {
        private class MoqPayment : IPaymentMethod
        {
            private readonly bool result;
            public int Calls { get; private set; }
            public decimal LastAmount { get; private set; }


            public MoqPayment(bool result)
            {
                this.result = result;
            }
            public bool Pay(decimal amount)
            {
                Calls++;
                LastAmount = amount;
                return result;
            }
        }


        [Fact]
        public void PaymentSuccess_OrderIsPaid()
        {
            // Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            order.AddItem(mouse, 2);

            MoqPayment moqPayment = new MoqPayment(true);

            // Act
            var result = order.Pay(moqPayment);

            // Assert
            Assert.Equal(500m, moqPayment.LastAmount);
            Assert.Equal(1, moqPayment.Calls);
            Assert.True(result);
            Assert.True(order.IsPaid);
        }

        [Fact]
        public void PaymentFailed_OrderIsNotPaid()
        {
            // Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            order.AddItem(mouse, 2);

            MoqPayment moqPayment = new MoqPayment(false);

            // Act
            var result = order.Pay(moqPayment);

            // Assert
            Assert.Equal(500m, moqPayment.LastAmount);
            Assert.Equal(1, moqPayment.Calls);
            Assert.False(result);
            Assert.False(order.IsPaid);
        }

        [Fact]
        public void EmptyOrder_NoPaymentCalls()
        {
            // Arrange
            Product mouse = new Product(
                101, "Mouse", 250m, "Elektronik");

            Customer customer = new Customer(1, "Ayşe");

            Order order = new Order(1, customer);

            MoqPayment moqPayment = new MoqPayment(true);

            // Act
            var result = order.Pay(moqPayment);

            // Assert
            Assert.Equal(0, moqPayment.Calls);
            Assert.False(result);
            Assert.False(order.IsPaid);
        }
    }
}
