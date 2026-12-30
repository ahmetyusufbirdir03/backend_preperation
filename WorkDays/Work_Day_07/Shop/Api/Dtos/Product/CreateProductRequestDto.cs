using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos.Product
{
	public class CreateProductRequestDto
	{
		[RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$")]
		[StringLength(60, MinimumLength = 3)]
		[Required]
		public string? Name { get; set; }


		[Range(0, 10000)]
		[Required]
		public decimal? Price { get; set; }

		[RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$")]
		[StringLength(60, MinimumLength = 3)]
		[Required]
		public string? Category { get; set; }

		[Range(0, int.MaxValue)]
		[Required]
		public int Stock { get; set; }
	}
}
