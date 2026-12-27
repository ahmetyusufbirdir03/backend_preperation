using Microsoft.EntityFrameworkCore;
using Shop.Api.Entities;

namespace Shop.Api.Data.Seeders
{
	public static class CatalogSeeder
	{
		public static void Seed(DbContext context)
		{
			// CATEGORY SEEDING

			var categories = context.Set<CategoryEntity>();

			var electronics = categories
				.FirstOrDefault(c => c.Name == "Electronics");

			if (electronics == null)
			{
				electronics = new CategoryEntity
				{
					Name = "Electronics"
				};

				categories.Add(electronics);
			}

			var office = categories
				.FirstOrDefault(c => c.Name == "Office");

			if (office == null)
			{
				office = new CategoryEntity
				{
					Name = "Office"
				};

				categories.Add(office);
			}

			context.SaveChanges();

			// PRODUCT SEEDING

			var products = context.Set<ProductEntity>();

			var mouse = products.FirstOrDefault(p =>
				p.Name == "Mouse" &&
				p.CategoryId == electronics.Id);

			if (mouse == null)
			{
				products.Add(new ProductEntity
				{
					Name = "Mouse",
					Price = 250m,
					CategoryId = electronics.Id
				});
			}

			var keyboard = products.FirstOrDefault(p =>
				p.Name == "Keyboard" &&
				p.CategoryId == electronics.Id);

			if (keyboard == null)
			{
				products.Add(new ProductEntity
				{
					Name = "Keyboard",
					Price = 500m,
					CategoryId = electronics.Id
				});
			}

			var notebook = products.FirstOrDefault(p =>
				p.Name == "Notebook" &&
				p.CategoryId == office.Id);

			if (notebook == null)
			{
				products.Add(new ProductEntity
				{
					Name = "Notebook",
					Price = 80m,
					CategoryId = office.Id
				});
			}

			context.SaveChanges();
		}

		public static async Task SeedAsync(
		   DbContext context,
		   CancellationToken cancellationToken)
		{
			// CATEGORY SEEDING

			var categories = context.Set<CategoryEntity>();

			var electronics = await categories
				.FirstOrDefaultAsync(
					c => c.Name == "Electronics",
					cancellationToken);

			if (electronics == null)
			{
				electronics = new CategoryEntity
				{
					Name = "Electronics"
				};

				categories.Add(electronics);
			}

			var office = await categories
				.FirstOrDefaultAsync(
					c => c.Name == "Office",
					cancellationToken);

			if (office == null)
			{
				office = new CategoryEntity
				{
					Name = "Office"
				};

				categories.Add(office);
			}

			await context.SaveChangesAsync(cancellationToken);

			// PRODUCT SEEDING

			var products = context.Set<ProductEntity>();

			var mouse = await products
				.FirstOrDefaultAsync(
					p => p.Name == "Mouse" &&
						 p.CategoryId == electronics.Id,
					cancellationToken);

			if (mouse == null)
			{
				products.Add(new ProductEntity
				{
					Name = "Mouse",
					Price = 250m,
					CategoryId = electronics.Id
				});
			}

			var keyboard = await products
				.FirstOrDefaultAsync(
					p => p.Name == "Keyboard" &&
						 p.CategoryId == electronics.Id,
					cancellationToken);

			if (keyboard == null)
			{
				products.Add(new ProductEntity
				{
					Name = "Keyboard",
					Price = 500m,
					CategoryId = electronics.Id
				});
			}

			var notebook = await products
				.FirstOrDefaultAsync(
					p => p.Name == "Notebook" &&
						 p.CategoryId == office.Id,
					cancellationToken);

			if (notebook == null)
			{
				products.Add(new ProductEntity
				{
					Name = "Notebook",
					Price = 80m,
					CategoryId = office.Id
				});
			}

			await context.SaveChangesAsync(cancellationToken);
		}

	}
}
