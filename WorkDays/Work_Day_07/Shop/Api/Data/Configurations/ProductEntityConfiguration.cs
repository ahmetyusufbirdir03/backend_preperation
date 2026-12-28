using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Api.Entities;

namespace Shop.Api.Data.Configurations
{
	public class ProductEntityConfiguration : IEntityTypeConfiguration<ProductEntity>
	{
		public void Configure(EntityTypeBuilder<ProductEntity> builder)
		{
			builder.ToTable("Products", table =>
			{
				table.HasCheckConstraint(
					"CK_Products_Price",
					"\"Price\" >= 0");

				table.HasCheckConstraint(
					"CK_Products_Stock",
					"\"Stock\" >= 0");
			});

			builder.HasKey(b => b.Id);

			builder.Property(b => b.Name)
				.IsRequired(true)
				.HasMaxLength(60);

			builder.Property(b => b.Price)
				.HasPrecision(18, 2)
				.IsRequired(true);

			builder.Property(p => p.Stock)
				.IsRequired(true)
				.HasDefaultValue(0);

			builder.Property<uint>("Version").IsRowVersion();

			// NAVIGATION PROPERTIES

			// Product M -> Category 1
			builder
				.HasOne(a => a.Category)
				.WithMany(c => c.Products)
				.HasForeignKey(a => a.CategoryId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
