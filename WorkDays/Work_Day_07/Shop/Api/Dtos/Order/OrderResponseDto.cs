using Shop.Api.Dtos.OrderItem;

namespace Shop.Api.Dtos.Order
{
	public class OrderResponseDto
	{
		public int Id { get; set; }
		public decimal Total { get; set; }
		public DateTime CreatedAt { get; set; }
		public int CustomerId { get; set; }
		public string CustomerName { get; set; } = null!;
		public ICollection<OrderItemResponseDto> OrderItems { get; set; } = new List<OrderItemResponseDto>();
	}
}
