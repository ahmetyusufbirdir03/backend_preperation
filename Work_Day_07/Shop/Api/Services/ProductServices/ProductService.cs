using Shop.Api.Dtos.Product;
using Shop.Api.Stores;

namespace Shop.Api.Services.ProductServices
{
	public class ProductService : IProductService
	{
		private readonly InMemoryProductStore _store;

		public ProductService(InMemoryProductStore store)
		{
			_store = store;
		}
		public IReadOnlyList<ProductResponseDto> GetAll()
		{
			var response = _store.GetAll().Select(p => new ProductResponseDto
			{
				Id = p.Id,
				Name = p.Name,
				Price = p.Price,
				Category = p.Category
			}).ToList();

			return response;
		}

		public ProductResponseDto CreateProduct(CreateProductRequestDto createDto)
		{
			ValidateProduct(createDto.Name, createDto.Price, createDto.Category);

			var result = _store.Add(createDto);
			var response = new ProductResponseDto
			{
				Id = result.Id,
				Name = result.Name,
				Price = result.Price,
				Category = result.Category
			};
			return response;

		}

		public bool DeleteProduct(int id)
		{
			return _store.Delete(id);
		}

		public ProductResponseDto? GetById(int id)
		{
			var p = _store.GetById(id);

			return p is null ? null : p;
		}

		public bool UpdateProduct(int id, UpdateProductRequestDto updateDto)
		{
			ValidateProduct(updateDto.Name, updateDto.Price, updateDto.Category);

			return _store.Update(id, updateDto);
		}

		private void ValidateProduct(string? name, decimal? price, string? category)
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new ArgumentException("Name is required.", nameof(name));

			if (price is null || price < 0)
				throw new ArgumentException("Price is required and cannot be negative.", nameof(price));

			if (string.IsNullOrWhiteSpace(category))
				throw new ArgumentException("Category is required.", nameof(category));
		}
	}
}
