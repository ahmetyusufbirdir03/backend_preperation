using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Api.Entities;

namespace Shop.Api.Data.Configurations
{
	public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
	{
		public void Configure(EntityTypeBuilder<OrderItem> builder)
		{
			builder.ToTable("OrderItems", table =>
			{
				table.HasCheckConstraint(
						"CK_OrderItems_Quantity",
						"\"Quantity\" > 0");

				table.HasCheckConstraint(
					"CK_OrderItems_UnitPrice",
					"\"UnitPrice\" >= 0");
			});

			builder.HasIndex(p => new { p.OrderId, p.ProductId })
				.IsUnique();

			builder.Property(oi => oi.Quantity)
				.HasColumnName("Quantity")
				.IsRequired();

			builder.Property(oi => oi.UnitPrice)
				.HasColumnName("UnitPrice")
				.HasPrecision(18, 2)
				.IsRequired();

			// Navigation Properties
			builder
				.HasOne(oi => oi.Product)
				.WithMany(p => p.OrderItems)
				.HasForeignKey(oi => oi.ProductId)
				.OnDelete(DeleteBehavior.Restrict);

			builder
				.HasOne(oi => oi.Order)
				.WithMany(o => o.OrderItems)
				.HasForeignKey(oi => oi.OrderId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
