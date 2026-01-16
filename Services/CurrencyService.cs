using System.Text.Json;
using CurrencyTracker.Models;

namespace CurrencyTracker.Services;

public class CurrencyService
{
    private const string ApiUrl = "https://api.frankfurter.app/latest?from=TRY";
    private readonly HttpClient _httpClient;

    public CurrencyService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<Currency>> GetCurrenciesAsync()
    {
        try
        {
            var json = await _httpClient.GetStringAsync(ApiUrl);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var response = JsonSerializer.Deserialize<CurrencyResponse>(json, options);

            if (response == null || response.Rates == null)
            {
                return new List<Currency>();
            }

            // Map Dictionary to List<Currency>
            var currencies = response.Rates.Select(kvp => new Currency
            {
                Code = kvp.Key,
                Rate = kvp.Value
            }).ToList();

            return currencies;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API Hatası: {ex.Message}");
            return new List<Currency>();
        }
    }
}
