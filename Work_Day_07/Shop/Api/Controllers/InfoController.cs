using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class InfoController : ControllerBase
	{
		private readonly IConfiguration _configuration;

		public InfoController(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		[HttpGet]
		public IActionResult Get()
		{
			return Ok(new
			{
				displayName = _configuration["Shop:DisplayName"]
			});
		}
	}
}