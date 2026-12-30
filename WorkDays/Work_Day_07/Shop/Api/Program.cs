using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Shop.Api.Data;
using Shop.Api.Data.Seeders;
using Shop.Api.Entities;
using Shop.Api.Services.OrderService;
using Shop.Api.Services.ProductServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var connectionString = builder.Configuration
	.GetConnectionString("Shop")
	?? throw new InvalidOperationException(
		"Shop connection string not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
	options.UseNpgsql(connectionString);

	options.UseSeeding((context, _) =>
	{
		CatalogSeeder.Seed(context);
	});

	options.UseAsyncSeeding(async (context, _, cancellationToken) =>
	{
		await CatalogSeeder.SeedAsync(context, cancellationToken);
	});
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();

	app.MapScalarApiReference();
}

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();

	var context = scope.ServiceProvider
		.GetRequiredService<AppDbContext>();

	var electronics = await context.Categories
		.SingleAsync(c => c.Name == "Electronics");

	var product = await context.Products
		.FirstOrDefaultAsync(p =>
			p.Name == "EF Demo Cable" &&
			p.CategoryId == electronics.Id);

	if (product == null)
	{
		product = new ProductEntity
		{
			Name = "EF Demo Cable",
			Price = 150m,
			Stock = 0,
			CategoryId = electronics.Id
		};

		context.Products.Add(product);

		await context.SaveChangesAsync();

		Console.WriteLine(
			$"Product created. ID: {product.Id}");
	}
	else
	{
		Console.WriteLine(
			$"Existing product found. ID: {product.Id}");
	}
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
