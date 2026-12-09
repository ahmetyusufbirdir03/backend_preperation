using Microsoft.AspNetCore.Mvc;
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
		public ActionResult<IReadOnlyList<ProductResponseDto>> GetAll()
		{
			var response = _productService.GetAll();

			return Ok(response);
		}

		[HttpGet]
		[Route("{id}")]
		public ActionResult<ProductResponseDto> GetProductById(int id)
		{
			var response = _productService.GetById(id);

			return response is not null ? Ok(response) : NotFound();
		}

		[HttpPost(Name = "AddProduct")]
		public ActionResult<ProductResponseDto> AddProduct(CreateProductRequestDto requestDto)
		{
			try
			{
				var response = _productService.CreateProduct(requestDto);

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
		public IActionResult UpdateProduct(int id, UpdateProductRequestDto updateDto)
		{
			try
			{
				var response = _productService.UpdateProduct(id, updateDto);

				return response ? NoContent() : NotFound();
			}
			catch (ArgumentException ex)
			{
				return Problem(
					statusCode: StatusCodes.Status400BadRequest,
					detail: ex.Message
				);
			}
		}

		[HttpDelete("{id}")]
		public IActionResult DeleteProduct(int id)
		{
			var response = _productService.DeleteProduct(id);
			return response ? NoContent() : NotFound();

		}
	}
}
