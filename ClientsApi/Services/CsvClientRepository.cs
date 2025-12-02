using ClientsApi.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace ClientsApi.Services
{
	public class CsvClientRepository : IClientRepository
	{
		private readonly string _csvPath;
		private readonly CsvConfiguration _csvConfig;

		public CsvClientRepository(IConfiguration configuration, IWebHostEnvironment env)
		{
			var configuredPath = configuration["ClientsCsvPath"];
			_csvPath = !string.IsNullOrWhiteSpace(configuredPath)
				? configuredPath
				: Path.Combine(env.ContentRootPath, "Data", "clients.csv");

			_csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
			{
				HasHeaderRecord = true,
				MissingFieldFound = null,
				HeaderValidated = null
			};
		}

		public async Task<IEnumerable<Client>> GetClientsByCountryCodeAsync(string countryCode, CancellationToken ct = default)
		{
			if (string.IsNullOrWhiteSpace(countryCode))
				return Enumerable.Empty<Client>();

			if (!File.Exists(_csvPath))
				throw new FileNotFoundException($"CSV file not found at '{_csvPath}'");

			using var stream = File.OpenRead(_csvPath);
			using var reader = new StreamReader(stream);
			using var csv = new CsvReader(reader, _csvConfig);

			csv.Context.RegisterClassMap<ClientMap>();

			var records = new List<Client>();
			await foreach (var record in csv.GetRecordsAsync<Client>().WithCancellation(ct))
			{
				if (string.Equals(record.CountryCode?.Trim(), countryCode.Trim(), StringComparison.OrdinalIgnoreCase))
				{
					records.Add(record);
				}
			}

			return records;
		}

		private sealed class ClientMap : ClassMap<Client>
		{
			public ClientMap()
			{
				Map(m => m.ClientId).Name("client_id");
				Map(m => m.Name).Name("name");
				Map(m => m.TaxId).Name("tax_id");
				Map(m => m.CountryCode).Name("country_code");
			}
		}
	}
}
