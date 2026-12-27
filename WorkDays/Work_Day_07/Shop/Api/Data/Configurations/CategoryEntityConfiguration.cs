using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Api.Entities;

namespace Shop.Api.Data.Configurations
{
	public class CategoryEntityConfiguration : IEntityTypeConfiguration<CategoryEntity>
	{
		public void Configure(EntityTypeBuilder<CategoryEntity> builder)
		{

			builder.ToTable("Categories", table =>
			{
				table.HasCheckConstraint(
					"CK_Categories_Name",
					"length(btrim(\"Name\")) > 0");
			});

			builder.HasKey(c => c.Id);

			builder.Property(c => c.Name)
				.IsRequired(true)
				.HasMaxLength(60);

			builder
				.HasIndex(c => c.Name)
				.IsUnique();

			// NAVIGATION PROPERTIES

		}
	}
}
