using Shop.Api.Dtos.Product;
using Shop.Api.Models;

namespace Shop.Api.Stores
{
	public class InMemoryProductStore
	{
		private readonly object _lock = new();
		private int _nextId = 104;
		private List<Product> Products { get; } = new()
		{
			new Product{Id = 101, Name = "Mouse", Price = 250m, Category = "Electronics"},
			new Product{Id = 102, Name = "Keyboard", Price = 500m, Category = "Electronics"},
			new Product{Id = 103, Name = "Notebook", Price = 80m, Category = "Office"}
		};

		public IReadOnlyList<Product> GetAll()
		{
			lock (_lock)
			{
				var productCopies = Products.Select(p => new Product
				{
					Id = p.Id,
					Name = p.Name,
					Price = p.Price,
					Category = p.Category
				}).ToList();

				return productCopies;
			}
		}

		public Product Add(CreateProductRequestDto createRequest)
		{
			lock (_lock)
			{
				var newProduct = new Product
				{
					Id = _nextId++,
					Name = createRequest.Name!,
					Price = createRequest.Price!.Value,
					Category = createRequest.Category!
				};

				Products.Add(newProduct);

				var copy = new Product
				{
					Id = newProduct.Id,
					Name = newProduct.Name,
					Price = newProduct.Price,
					Category = newProduct.Category

				};

				return copy;
			}
		}

		public bool Delete(int id)
		{
			lock (_lock)
			{
				var ptd = Products.FirstOrDefault(p => p.Id == id);
				if (ptd is null) return false;

				Products.Remove(ptd);
				return true;
			}
		}

		public bool Update(int id, UpdateProductRequestDto updateRequest)
		{
			lock (_lock)
			{
				var ptu = Products.FirstOrDefault(p => p.Id == id);
				if (ptu is null) return false;

				ptu.Name = updateRequest.Name!;
				ptu.Price = updateRequest.Price!.Value;
				ptu.Category = updateRequest.Category!;

				return true;
			}
		}

		public async Task<ProductResponseDto?> GetById(int id)
		{
			lock (_lock)
			{
				var p = Products.FirstOrDefault(p => p.Id == id);
				if (p is null) return null;
				var response = new ProductResponseDto
				{
					Id = p.Id,
					Name = p.Name,
					Price = p.Price,
					Category = p.Category
				};
				return response;
			}
		}
	}
}
