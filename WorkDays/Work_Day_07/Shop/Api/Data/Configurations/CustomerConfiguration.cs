using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Api.Entities;

namespace Shop.Api.Data.Configurations
{
	public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
	{
		public void Configure(EntityTypeBuilder<Customer> builder)
		{
			builder.ToTable("Customers", table =>
			{
				table.HasCheckConstraint(
					"CK_Customers_Name",
					"length(btrim(\"Name\")) > 0");

				table.HasCheckConstraint(
					"CK_Customers_Email",
					"length(btrim(\"Email\")) > 0");
			});

			builder.Property(c => c.Name)
				.HasColumnName("Name")
				.HasMaxLength(100)
				.IsRequired();

			builder.Property(c => c.Email)
				.HasColumnName("Email")
				.HasMaxLength(100)
				.IsRequired(false);

			// Navigation Properties
		}
	}
}
