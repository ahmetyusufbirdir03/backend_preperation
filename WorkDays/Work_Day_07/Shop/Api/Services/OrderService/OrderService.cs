using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.Dtos.Order;
using Shop.Api.Dtos.OrderItem;
using Shop.Api.Entities;

namespace Shop.Api.Services.OrderService
{
	public class OrderService : IOrderService
	{
		private readonly AppDbContext _context;
		public OrderService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request, CancellationToken ct)
		{
			var customer = await _context.Customers
				.FirstOrDefaultAsync(c => c.Id == request.CustomerId, ct);

			if (customer is null)
			{
				throw new ArgumentException("Customer not found.");
			}

			var productIds = request.OrderItems
				.Select(i => i.ProductId)
				.ToList();

			if (productIds.Count != productIds.Distinct().Count())
			{
				throw new ArgumentException("Duplicate products are not allowed.");
			}

			var products = await _context.Products
				.Where(p => productIds.Contains(p.Id))
				.ToDictionaryAsync(p => p.Id, ct);

			if (products.Count != productIds.Count)
			{
				throw new ArgumentException("One or more products not found.");
			}

			foreach (var item in request.OrderItems)
			{
				var product = products[item.ProductId];

				if (product.Stock < item.Quantity)
				{
					throw new ArgumentOutOfRangeException(
						$"Insufficient stock for {product.Name}.");
				}
			}

			var order = new Order
			{
				CustomerId = customer.Id
			};

			foreach (var item in request.OrderItems)
			{
				var product = products[item.ProductId];

				var orderItem = new OrderItem
				{
					ProductId = product.Id,
					Quantity = item.Quantity,
					UnitPrice = product.Price
				};

				product.Stock -= item.Quantity;

				order.OrderItems.Add(orderItem);
			}

			_context.Orders.Add(order);

			await _context.SaveChangesAsync(ct);

			var orderResponse = new OrderResponseDto
			{
				Id = order.Id,
				CustomerId = order.CustomerId,
				CustomerName = customer.Name,
				Total = order.Total,
				CreatedAt = order.CreatedAt,

				OrderItems = order.OrderItems
					.Select(oi => new OrderItemResponseDto
					{
						ProductName = products[oi.ProductId].Name,
						Quantity = oi.Quantity,
						UnitPrice = oi.UnitPrice
					}).ToList()
			};

			return orderResponse;
		}
		public async Task<OrderResponseDto?> GetOrderByIdAsync(int id, CancellationToken ct)
		{
			var response = await _context.Orders
				.AsNoTracking()
				.Where(o => o.Id == id)
				.Select(o => new OrderResponseDto
				{
					Id = o.Id,
					CustomerId = o.CustomerId,
					CustomerName = o.Customer!.Name,
					CreatedAt = o.CreatedAt,

					Total = o.OrderItems
						.Sum(oi => oi.Quantity * oi.UnitPrice),

					OrderItems = o.OrderItems
						.Select(oi => new OrderItemResponseDto
						{
							ProductName = oi.Product!.Name,
							Quantity = oi.Quantity,
							UnitPrice = oi.UnitPrice
						}).ToList()
				})
				.FirstOrDefaultAsync(ct);

			return response;
		}

		public async Task<IReadOnlyList<OrderResponseDto>> GetOrdersAsync(CancellationToken ct)
		{
			var orders = await _context.Orders
				.AsNoTracking()
				.Select(o => new OrderResponseDto
				{
					Id = o.Id,
					CustomerId = o.CustomerId,
					CustomerName = o.Customer!.Name,
					CreatedAt = o.CreatedAt,

					Total = o.OrderItems
						.Sum(oi => oi.Quantity * oi.UnitPrice),

					OrderItems = o.OrderItems
						.Select(oi => new OrderItemResponseDto
						{
							ProductName = oi.Product!.Name,
							Quantity = oi.Quantity,
							UnitPrice = oi.UnitPrice
						}).ToList()
				})
				.ToListAsync(ct);

			return orders;
		}
	}
}
