using Microsoft.AspNetCore.Mvc;
using Shop.Api.Dtos.Product;
using Shop.Api.Models;
namespace Shop.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductsController : ControllerBase
	{
		private static int _nextId = 104;
		static private List<Product> products { get; } = new()
		{
			new Product{Id = 101, Name = "Mouse", Price = 250m, Category = "Electronics"},
			new Product{Id = 102, Name = "Keyboard", Price = 500m, Category = "Electronics"},
			new Product{Id = 103, Name = "Notebook", Price = 80m, Category = "Office"}
		};

		[HttpGet]
		public ActionResult<List<ProductResponseDto>> GetBooks()
		{
			var response = products.Select(product => new ProductResponseDto
			{
				Id = product.Id,
				Name = product.Name,
				Price = product.Price,
				Category = product.Category
			}).ToList();
			return Ok(response);
		}

		[HttpGet]
		[Route("{id}")]
		public ActionResult<ProductResponseDto> GetProductById(int id)
		{
			var product = products.FirstOrDefault(p => p.Id == id);
			if (product == null)
				return NotFound();
			ProductResponseDto respone = new ProductResponseDto
			{
				Id = product.Id,
				Name = product.Name,
				Price = product.Price,
				Category = product.Category
			};

			return Ok(respone);
		}

		[HttpPost(Name = "AddProduct")]
		public ActionResult<ProductResponseDto> AddProduct(CreateProductRequestDto requestDto)
		{
			var product = new Product
			{
				Id = _nextId++,
				Name = requestDto.Name!,
				Price = requestDto.Price!.Value,
				Category = requestDto.Category!
			};
			products.Add(product);

			var responseDto = new ProductResponseDto
			{
				Id = product.Id,
				Name = product.Name,
				Price = product.Price,
				Category = product.Category
			};

			return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, responseDto);
		}

		[HttpPut("{id}")]
		public IActionResult UpdateProduct(int id, UpdateProductRequestDto updatedProduct)
		{
			var product = products.FirstOrDefault(p => p.Id == id);
			if (product is null) return NotFound();

			product.Name = updatedProduct.Name!;
			product.Price = updatedProduct.Price!.Value;
			product.Category = updatedProduct.Category!;

			return NoContent();
		}

		[HttpDelete("{id}")]
		public IActionResult DeleteProduct(int id)
		{
			var product = products.FirstOrDefault(p => p.Id == id);
			if (product is null) return NotFound();

			products.Remove(product);
			return NoContent();

		}
	}
}
