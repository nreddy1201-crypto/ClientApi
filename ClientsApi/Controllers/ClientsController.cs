using Microsoft.AspNetCore.Mvc;
using ClientsApi.Services;
using ClientsApi.Models;

namespace ClientsApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ClientsController : ControllerBase
	{
		private readonly IClientRepository _repo;
		private readonly ILogger<ClientsController> _logger;

		public ClientsController(IClientRepository repo, ILogger<ClientsController> logger)
		{
			_repo = repo;
			_logger = logger;
		}

		[HttpGet]
		public async Task<IActionResult> GetByCountry([FromQuery(Name = "country_code")] string countryCode, CancellationToken ct)
		{
			if (string.IsNullOrWhiteSpace(countryCode))
				return BadRequest(new { error = "country_code query parameter is required." });

			try
			{
				var clients = await _repo.GetClientsByCountryCodeAsync(countryCode, ct);
				return Ok(clients);
			}
			catch (FileNotFoundException ex)
			{
				_logger.LogError(ex, "CSV file missing");
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Server configuration error: clients CSV missing." });
			}
			catch (OperationCanceledException)
			{
				return BadRequest("Request was cancelled.");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error reading CSV");
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Unexpected server error." });
			}
		}
	}
}
