using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.Dtos.Filter.Dtos;
using Shop.Api.Dtos.Product;
using Shop.Api.Entities;

namespace Shop.Api.Services.ProductServices
{
	public class ProductService : IProductService
	{
		private readonly AppDbContext _context;

		public ProductService(AppDbContext context)
		{
			_context = context;
		}
		public async Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(ProductFilterRequestDto? filterDto, CancellationToken ct)
		{
			IQueryable<ProductEntity> query = _context.Products.AsNoTracking();

			if (filterDto?.Category != null)
			{
				query = query.Where(p => p.Category.Name == filterDto.Category);
			}

			if (filterDto?.MinPrice != null)
			{
				query = query.Where(p => p.Price >= filterDto.MinPrice);
			}

			if (filterDto?.MaxPrice != null)
			{
				query = query.Where(p => p.Price <= filterDto.MaxPrice);
			}

			query = query
					.OrderBy(p => p.Price)
					.ThenBy(p => p.Id);
			// Pagination by order
			if (filterDto?.Page != null && filterDto?.PageSize != null)
			{
				query = query
					.Skip((filterDto.Page.Value - 1) * filterDto.PageSize.Value)
					.Take(filterDto.PageSize.Value);
			}

			var response = await query.Select(p => new ProductResponseDto
			{
				Id = p.Id,
				Name = p.Name,
				Price = p.Price,
				Category = p.Category.Name,
				Stock = p.Stock
			}).ToListAsync(ct);

			return response;

		}

		public async Task<ProductResponseDto?> GetByIdAsync(int id, CancellationToken ct)
		{
			var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id, ct);

			return product is null ? null : new ProductResponseDto
			{
				Id = product.Id,
				Name = product.Name,
				Price = product.Price,
				Category = product.Category.Name
			};
		}

		public async Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto createDto, CancellationToken ct)
		{
			ValidateProduct(createDto.Name, createDto.Price, createDto.Category);

			var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == createDto.Category!.Trim(), ct);

			if (category is null)
			{
				category = new CategoryEntity
				{
					Name = createDto.Category!.Trim()
				};
			}

			var product = new ProductEntity
			{
				Name = createDto.Name!,
				Price = createDto.Price!.Value,
				Category = category!,
				Stock = createDto.Stock
			};

			await _context.AddAsync(product, ct);
			await _context.SaveChangesAsync(ct);


			var response = new ProductResponseDto
			{
				Id = product.Id,
				Name = product.Name,
				Price = product.Price,
				Category = product.Category.Name,
				Stock = product.Stock
			};
			return response;

		}

		public async Task<bool> DeleteProductAsync(int id, CancellationToken ct)
		{
			var product = await _context.Products
				.FirstOrDefaultAsync(p => p.Id == id, ct);

			if (product is null)
			{
				return false;
			}

			_context.Products.Remove(product);

			await _context.SaveChangesAsync(ct);

			return true;
		}

		public async Task<bool> UpdateProductAsync(int id, UpdateProductRequestDto updateDto, CancellationToken ct)
		{
			ValidateProduct(updateDto.Name, updateDto.Price, updateDto.Category);

			var product = await _context.Products
				.FirstOrDefaultAsync(p => p.Id == id, ct);

			if (product is null)
				return false;

			var categoryName = updateDto.Category!.Trim();

			var category = await _context.Categories
				.FirstOrDefaultAsync(c => c.Name == categoryName, ct);

			if (category is null)
			{
				category = new CategoryEntity
				{
					Name = categoryName
				};
			}

			product.Name = updateDto.Name!;
			product.Price = updateDto.Price!.Value;
			product.Category = category;

			await _context.SaveChangesAsync(ct);

			return true;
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
