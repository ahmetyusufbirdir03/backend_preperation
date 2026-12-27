using Shop.Api.Dtos.Product;

namespace Shop.Api.Services.ProductServices
{
	public interface IProductService
	{
		public IReadOnlyList<ProductResponseDto> GetAll();
		public ProductResponseDto? GetById(int id);
		public ProductResponseDto CreateProduct(CreateProductRequestDto createDto);
		public bool UpdateProduct(int id, UpdateProductRequestDto updateDto);
		public bool DeleteProduct(int id);
	}
}
