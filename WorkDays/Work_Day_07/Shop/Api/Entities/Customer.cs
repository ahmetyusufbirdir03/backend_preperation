namespace Shop.Api.Entities
{
	public class Customer
	{
		public int Id { get; set; }

		public string Name { get; set; } = null!;

		public string? Email { get; set; }

		public ICollection<Order> Orders { get; set; } = new List<Order>();
	}
}
