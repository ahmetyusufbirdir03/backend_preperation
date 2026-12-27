namespace Shop.Api.Entities
{
	public class ProductEntity
	{
		public int Id { get; set; }
		public string Name { get; set; } = null!;
		public decimal Price { get; set; }
		public int Stock { get; set; }
		public int CategoryId { get; set; }
		public CategoryEntity Category { get; set; } = null!;
		public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
	}
}
