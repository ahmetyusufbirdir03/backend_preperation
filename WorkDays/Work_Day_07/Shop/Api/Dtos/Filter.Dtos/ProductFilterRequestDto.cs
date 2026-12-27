using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos.Filter.Dtos
{
	public class ProductFilterRequestDto : IValidatableObject
	{
		[RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$")]
		[StringLength(60, MinimumLength = 3)]
		public string? Category { get; set; }

		[Range(0, 10000)]
		public decimal? MinPrice { get; set; }

		[Range(0, 10000)]
		public decimal? MaxPrice { get; set; }

		[Range(1, int.MaxValue)]
		public int? Page { get; set; }

		[Range(1, 100)]
		public int? PageSize { get; set; }

		public IEnumerable<ValidationResult> Validate(
	   ValidationContext validationContext)
		{
			if (MinPrice.HasValue && MaxPrice.HasValue)
			{
				if (MinPrice > MaxPrice)
				{
					yield return new ValidationResult(
						"MinPrice cannot be greater than MaxPrice.",
						new[] { nameof(MinPrice), nameof(MaxPrice) });
				}
			}

			if (Page.HasValue != PageSize.HasValue)
			{
				yield return new ValidationResult(
					"Page and PageSize must be provided together.",
					new[] { nameof(Page), nameof(PageSize) });
			}

			if (Page.HasValue && PageSize.HasValue)
			{
				long offset = ((long)Page.Value - 1) * PageSize.Value;

				if (offset > int.MaxValue)
				{
					yield return new ValidationResult(
						"Pagination offset exceeds the maximum allowed value.",
						new[] { nameof(Page), nameof(PageSize) });
				}
			}
		}
	}
}


