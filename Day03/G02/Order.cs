using Day03.G01;
using Day03.G03;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day03.G02
{
    public class Order
    {
        // Fields
        public bool IsPaid { get; private set; }
        private readonly List<OrderItem> items = new List<OrderItem>();
        private int id;
        private Customer customer;
        public decimal Total => items.Sum(item => item.Subtotal);
        public int ItemCount => items.Count;

        // Properties (Getters & Setters)
        public int Id
        {
            get { return id; }
            private set
            {
                if(value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value),"Id must be greater than 0!");
                }
                else
                {
                    id = value;
                }
            }
        }
        public Customer Customer
        {
            get { return customer; }
            private set
            {
                if (value is null)
                {
                    throw new ArgumentNullException(nameof(value), "Customer is Empty!");
                }
                else
                {
                    customer = value;
                }
            }
        }

        // Methods & Constructors
        public Order(int id, Customer customer)
        {
            Id = id;
            Customer = customer;
        }

        public void AddItem(Product product, int quantity)
        {
            if (IsPaid)
            {
                throw new InvalidOperationException("Order is already paid.");
            }

            OrderItem item = new OrderItem(product, quantity);
            items.Add(item);
        }

        public bool Pay(IPaymentMethod paymentMethod)
        {
            if (paymentMethod is null)
            {
                throw new ArgumentNullException(nameof(paymentMethod));
            }

            if (Total <= 0) // toplamı sıfır veya daha küçük 
            {
                return false;
            }
            else if (IsPaid) // daha önce ödenmiş
            {
                return false;
            }
            else if(items.Count == 0) // boş sipariş
            {
                return false;
            }
            else
            {
                bool isSuccess = paymentMethod.Pay(Total);
                if (isSuccess)
                {
                    IsPaid = true;
                    return true;
                }
                else
                {
                    return false;
                }
               
            }
        }
    }
}
