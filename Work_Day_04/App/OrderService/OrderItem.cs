using Day04.CustomerService;

namespace Day04.OrderService
{
    public class OrderItem
    {
        // Fields
        private Product product;
        private int quantity;
        public decimal UnitPrice { get; private set; }
        public decimal Subtotal => UnitPrice * quantity;

        // Properties (Getters & Setters)
        public Product Product
        {
            get { return product; }
            private set
            {
                if (value is null)
                {
                    throw new ArgumentNullException(nameof(value),"No Product!");
                }
                else
                {
                    product = value;
                }
            }
        }
        public int Quantity
        {
            get { return quantity; }
            private set
            {
                if(value < 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(value),"Quantity must be greater than 1!");
                }
                else
                {
                    quantity = value;
                }
            }
        }
            
        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
            UnitPrice = product.Price;
        }
    }
}
