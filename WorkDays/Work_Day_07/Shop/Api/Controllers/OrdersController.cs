using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos.Order;
using Shop.Api.Services.OrderService;

namespace Shop.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class OrdersController : ControllerBase
	{
		private readonly IOrderService _orderService;
		public OrdersController(IOrderService orderService)
		{
			_orderService = orderService;
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetOrderById(int id, CancellationToken ct)
		{
			var response = await _orderService.GetOrderByIdAsync(id, ct);

			return response is not null ? Ok(response) : NotFound();
		}

		[HttpGet]
		public async Task<IActionResult> GetOrders(CancellationToken ct)
		{
			var orders = await _orderService.GetOrdersAsync(ct);
			return Ok(orders);
		}

		[HttpPost]
		public async Task<IActionResult> CreateOrder(
	CreateOrderRequestDto request, CancellationToken ct)
		{
			try
			{
				var order = await _orderService.CreateOrderAsync(request, ct);

				return CreatedAtAction(
					nameof(GetOrderById),
					new { id = order.Id },
					order);
			}
			catch (ArgumentException ex)
			{
				return Problem(
					statusCode: StatusCodes.Status400BadRequest,
					title: "Invalid order request",
					detail: ex.Message);
			}
			catch (DbUpdateConcurrencyException)
			{
				return Problem(
					statusCode: StatusCodes.Status409Conflict,
					title: "Concurrency conflict",
					detail: "Product stock has been modified by another request.");
			}
		}
	}
}
