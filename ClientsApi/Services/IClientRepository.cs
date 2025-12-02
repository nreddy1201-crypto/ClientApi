using ClientsApi.Models;

namespace ClientsApi.Services
{
	public interface IClientRepository
	{
		Task<IEnumerable<Client>> GetClientsByCountryCodeAsync(string countryCode, CancellationToken ct = default);
	}
}
