using Shop.Api.Dtos.Order;

namespace Shop.Api.Services.OrderService
{
	public interface IOrderService
	{
		public Task<IReadOnlyList<OrderResponseDto>> GetOrdersAsync(CancellationToken ct);
		public Task<OrderResponseDto?> GetOrderByIdAsync(int id, CancellationToken ct);
		public Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request, CancellationToken ct);
	}
}
