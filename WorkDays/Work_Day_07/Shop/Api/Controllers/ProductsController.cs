using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shop.Api.Dtos.Filter.Dtos;
using Shop.Api.Dtos.Product;
using Shop.Api.Services.ProductServices;
namespace Shop.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductsController : ControllerBase
	{
		private readonly IProductService _productService;
		public ProductsController(IProductService productService)
		{
			_productService = productService;
		}

		[HttpGet]
		public async Task<ActionResult<IReadOnlyList<ProductResponseDto>>> GetAll([FromQuery] ProductFilterRequestDto? filterDto,
			CancellationToken ct)
		{
			var response = await _productService.GetAllAsync(filterDto, ct);

			return Ok(response);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<ProductResponseDto>> GetProductById(int id, CancellationToken ct)
		{
			var response = await _productService.GetByIdAsync(id, ct);

			return response is not null ? Ok(response) : NotFound();
		}

		[HttpPost("AddProduct")]
		public async Task<ActionResult<ProductResponseDto>> AddProduct(CreateProductRequestDto requestDto, CancellationToken ct)
		{
			try
			{
				var response = await _productService.CreateProductAsync(requestDto, ct);

				return CreatedAtAction(nameof(GetProductById), new { id = response.Id }, response);
			}
			catch (ArgumentException ex)
			{
				return Problem(
					statusCode: StatusCodes.Status400BadRequest,
					detail: ex.Message
				);
			}
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateProduct(int id, UpdateProductRequestDto updateDto, CancellationToken ct)
		{
			try
			{
				var response = await _productService.UpdateProductAsync(id, updateDto, ct);

				return response ? NoContent() : NotFound();
			}
			catch (ArgumentException ex)
			{
				return Problem(
					statusCode: StatusCodes.Status400BadRequest,
					detail: ex.Message
				);
			}
			catch (DbUpdateConcurrencyException)
			{
				return Problem(
				   statusCode: StatusCodes.Status409Conflict,
				   title: "Concurrency conflict",
				   detail: "The product has been modified or deleted by another request."
			   );
			}
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProduct(int id, CancellationToken ct)
		{
			try
			{
				var response = await _productService.DeleteProductAsync(id, ct);
				return response ? NoContent() : NotFound();
			}
			catch (DbUpdateException ex)
				when (ex.InnerException is PostgresException pg
					  && pg.SqlState == PostgresErrorCodes.ForeignKeyViolation
					  && pg.ConstraintName == "FK_OrderItems_Products_ProductId")
			{
				return Problem(
					statusCode: StatusCodes.Status409Conflict,
					title: "Product deletion conflict",
					detail: "The product is used in an existing order."
				);
			}
			catch (DbUpdateConcurrencyException)
			{
				return Problem(
				   statusCode: StatusCodes.Status409Conflict,
				   title: "Concurrency conflict",
				   detail: "The product has been modified or deleted by another request."
			   );
			}
		}
	}
}
