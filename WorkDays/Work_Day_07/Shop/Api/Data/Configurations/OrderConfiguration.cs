using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Api.Entities;

namespace Shop.Api.Data.Configurations
{
	public class OrderConfiguration : IEntityTypeConfiguration<Order>
	{
		public void Configure(EntityTypeBuilder<Order> builder)
		{
			builder.ToTable("Orders");

			builder.Ignore(o => o.Total);

			// Navigation Properties
			builder
				.HasOne(a => a.Customer)
				.WithMany(c => c.Orders)
				.HasForeignKey(a => a.CustomerId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
