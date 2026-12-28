using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shop.Api.Data;

namespace Shop.Tests
{
	public class ProductConcurrencyTests
	{
		private AppDbContext CreateContext()
		{
			var connectionString = Environment
				.GetEnvironmentVariable("SHOP_TEST_CONNECTION_STRING")
				?? throw new InvalidOperationException(
					"Test connection string not found.");

			var connection = new NpgsqlConnectionStringBuilder(connectionString);

			if (connection.Database != "shop_test")
			{
				throw new InvalidOperationException(
					"Tests must use the shop_test database.");
			}

			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseNpgsql(connectionString)
				.Options;

			return new AppDbContext(options);
		}

		private async Task PrepareTestStockAsync()
		{
			await using var context = CreateContext();

			var product = await context.Products
				.SingleAsync(p => p.Name == "Mouse");

			product.Stock = 10;

			await context.SaveChangesAsync();
		}

		[Fact]
		public async Task UpdateStock_ConcurrentUpdates_ThrowsException()
		{
			// Arrange
			await using var contextA = CreateContext();
			await using var contextB = CreateContext();

			await PrepareTestStockAsync();


			Assert.Equal("shop_test",
				contextA.Database.GetDbConnection().Database);

			var productA = await contextA.Products
				.SingleAsync(p => p.Name == "Mouse");

			var productB = await contextB.Products
				.SingleAsync(p => p.Name == "Mouse");

			Assert.Equal(10, productA.Stock);
			Assert.Equal(10, productB.Stock);

			// Act
			productA.Stock -= 3;
			productB.Stock -= 4;

			await contextA.SaveChangesAsync();

			// Assert
			await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
				async () => await contextB.SaveChangesAsync()
			);

			await using var contextC = CreateContext();

			var result = await contextC.Products
				.SingleAsync(p => p.Id == productA.Id);

			Assert.Equal(7, result.Stock);
		}
	}
}
