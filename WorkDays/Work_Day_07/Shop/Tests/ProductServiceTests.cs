using Shop.Api.Dtos.Product;
using Shop.Api.Services.ProductServices;
using Shop.Api.Stores;

namespace Shop.Tests;

public class ProductServiceTests
{
	private readonly ProductService _service = new(new InMemoryProductStore());

	[Fact]
	public void GetAll_NewStore_ReturnsThreeProducts()
	{
		// Arrange: xUnit creates a new test instance and store for each test.
		// Act
		var products = _service.GetAllAsync();

		// Assert
		Assert.Equal(3, products.Count);
	}

	[Fact]
	public void GetById_UnknownId_ReturnsNull()
	{
		// Arrange
		const int id = 999;

		// Act
		var product = _service.GetById(id);

		// Assert
		Assert.Null(product);
	}

	[Fact]
	public void CreateProduct_ValidRequest_AssignsIdAndStoresProduct()
	{
		// Arrange
		var request = new CreateProductRequestDto
		{
			Name = "Cable",
			Price = 150m,
			Category = "Electronics"
		};

		// Act
		var created = _service.CreateProduct(request);
		var found = _service.GetById(created.Id.Value);

		// Assert
		Assert.Equal(104, created.Id);
		Assert.NotNull(found);
		Assert.Equal(created.Id, found!.Id);
		Assert.Equal("Cable", found.Name);
		Assert.Equal(150m, found.Price);
		Assert.Equal("Electronics", found.Category);
	}

	[Fact]
	public void CreateProduct_NegativePrice_ThrowsAndPreservesCount()
	{
		// Arrange
		var request = new CreateProductRequestDto
		{
			Name = "Cable",
			Price = -1m,
			Category = "Electronics"
		};

		// Act & Assert
		Assert.ThrowsAny<ArgumentException>(() => _service.CreateProduct(request));
		Assert.Equal(3, _service.GetAllAsync().Count);
	}

	[Fact]
	public void UpdateProduct_ExistingId_UpdatesFieldsAndPreservesId()
	{
		// Arrange
		const int id = 101;
		var request = new UpdateProductRequestDto
		{
			Name = "Mouse Pro",
			Price = 300m,
			Category = "Electronics"
		};

		// Act
		var result = _service.UpdateProduct(id, request);
		var found = _service.GetById(id);

		// Assert
		Assert.True(result);
		Assert.NotNull(found);
		Assert.Equal(id, found!.Id);
		Assert.Equal("Mouse Pro", found.Name);
		Assert.Equal(300m, found.Price);
		Assert.Equal("Electronics", found.Category);
	}

	[Fact]
	public void DeleteProduct_SameIdTwice_ReturnsTrueThenFalse()
	{
		// Arrange
		const int id = 103;

		// Act
		var first = _service.DeleteProduct(id);
		var second = _service.DeleteProduct(id);

		// Assert
		Assert.True(first);
		Assert.False(second);
		Assert.Null(_service.GetById(id));
	}
}
