using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos.Product
{
	public class UpdateProductRequestDto
	{
		[Required]
		public string? Name { get; set; }

		[Required]
		public decimal? Price { get; set; }

		[Required]
		public string? Category { get; set; }
	}
}
