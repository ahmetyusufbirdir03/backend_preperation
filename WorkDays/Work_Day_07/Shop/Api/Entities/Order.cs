namespace Shop.Api.Entities
{
	public class Order
	{
		public int Id { get; set; }
		public decimal Total => OrderItems.Sum(x => x.Subtotal);

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		// Navigation Properties
		public int CustomerId { get; set; }
		public Customer? Customer { get; set; }
		public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
	}
}
