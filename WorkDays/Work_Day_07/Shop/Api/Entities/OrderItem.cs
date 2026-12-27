namespace Shop.Api.Entities
{
	public class OrderItem
	{
		public int Id { get; set; }
		public decimal UnitPrice { get; set; }
		public int Quantity { get; set; }

		public decimal Subtotal => Quantity * UnitPrice;

		// Navigation Properties
		public int OrderId { get; set; }
		public Order? Order { get; set; }

		public int ProductId { get; set; }
		public ProductEntity? Product { get; set; }
	}
}
