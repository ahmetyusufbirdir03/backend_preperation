namespace Shop.Api.Dtos.OrderItem
{
	public class OrderItemResponseDto
	{
		public string ProductName { get; set; } = null!;
		public int Quantity { get; set; }
		public decimal UnitPrice { get; set; }
	}
}
