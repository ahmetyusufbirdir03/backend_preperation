namespace Shop.Api.Dtos.OrderItem
{
	public class CreateOrderItemRequestDto
	{
		public int ProductId { get; set; }
		public int Quantity { get; set; }
	}
}
