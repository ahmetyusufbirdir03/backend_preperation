using Shop.Api.Dtos.OrderItem;
using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos.Order
{
	public class CreateOrderRequestDto
	{
		[Required]
		[Range(1, int.MaxValue)]
		public int CustomerId { get; set; }

		[Required]
		[MinLength(1)]
		public ICollection<CreateOrderItemRequestDto> OrderItems { get; set; } = new List<CreateOrderItemRequestDto>();
	}
}
