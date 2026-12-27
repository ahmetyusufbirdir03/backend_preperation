using Shop.Api.Dtos.Filter.Dtos;
using Shop.Api.Dtos.Product;

namespace Shop.Api.Services.ProductServices
{
	public interface IProductService
	{
		public Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(ProductFilterRequestDto? filterDto, CancellationToken ct);
		public Task<ProductResponseDto?> GetByIdAsync(int id, CancellationToken ct);
		public Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto createDto, CancellationToken ct);
		public Task<bool> UpdateProductAsync(int id, UpdateProductRequestDto updateDto, CancellationToken ct);
		public Task<bool> DeleteProductAsync(int id, CancellationToken ct);
	}
}
