using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos.OrderItem
{
	public class CreateOrderItemRequestDto
	{
		[Range(1, int.MaxValue)]
		public int ProductId { get; set; }

		[Range(1, int.MaxValue)]
		public int Quantity { get; set; }
	}
}
