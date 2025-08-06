using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using CountriesIntegration.Data;
using CountriesIntegration.DTOs;
using CountriesIntegration.Models;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Retry;
using System.Collections.Concurrent;

namespace CountriesIntegration.Services
{
    public class CountryService : ICountryService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;
        private readonly ILogger<CountryService> _logger;
        private readonly AsyncRetryPolicy _retryPolicy;
        
        private const string ApiBaseUrl = "https://restcountries.com/v3.1/";
        private const string RequiredFields = "name,cca2,capital,region,subregion,population,flags,latlng";

        public CountryService(
            HttpClient httpClient, 
            AppDbContext context,
            ILogger<CountryService> logger)
        {
            _httpClient = httpClient;
            _context = context;
            _logger = logger;
            
            _retryPolicy = Policy.Handle<HttpRequestException>()
                .Or<JsonException>()
                .Or<DbUpdateException>()
                .WaitAndRetryAsync(3, retryAttempt => 
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (exception, delay, retryCount, context) =>
                    {
                        _logger.LogWarning("Retry {RetryCount} due to {Exception}. Waiting {Delay}s...", 
                            retryCount, exception.Message, delay.TotalSeconds);
                    });
        }

        public async Task FetchAndSaveCountriesAsync()
        {
            await _retryPolicy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("Starting country data synchronization");
                
                var apiResponse = await FetchCountriesFromApi();
                var countries = await ProcessApiResponse(apiResponse);
                
                await ClearExistingData();
                await SaveCountries(countries);
                
                _logger.LogInformation("Successfully synchronized {Count} countries", countries.Count);
            });
        }

        private async Task<string> FetchCountriesFromApi()
        {
            try
            {
                // First try with fields parameter to reduce payload size
                var response = await _httpClient.GetAsync($"{ApiBaseUrl}all?fields={RequiredFields}");
                
                if (!response.IsSuccessStatusCode)
                {
                    // Fallback to basic endpoint if fields parameter fails
                    _logger.LogWarning("Fields parameter failed, trying basic endpoint");
                    response = await _httpClient.GetAsync($"{ApiBaseUrl}all");
                    response.EnsureSuccessStatusCode();
                }

                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch countries from API");
                throw new Exception("Country API unavailable. Please try again later.", ex);
            }
        }

        private async Task<List<Country>> ProcessApiResponse(string jsonContent)
        {
            try
            {
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };

                // First try parsing as array
                try
                {
                    var countriesDto = JsonSerializer.Deserialize<List<CountryDto>>(jsonContent, options);
                    
                    if (countriesDto == null || !countriesDto.Any())
                    {
                        _logger.LogWarning("API returned empty country list");
                        return new List<Country>();
                    }

                    return MapToDomainModels(countriesDto);
                }
                catch (JsonException)
                {
                    // If array parsing fails, try parsing as single object
                    try
                    {
                        var singleCountry = JsonSerializer.Deserialize<CountryDto>(jsonContent, options);
                        
                        if (singleCountry == null)
                        {
                            _logger.LogWarning("Failed to parse single country response");
                            return new List<Country>();
                        }

                        return new List<Country> { MapToDomainModel(singleCountry) };
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Failed to parse API response");
                        throw new Exception("Invalid API response format", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process API response");
                throw;
            }
        }

        private List<Country> MapToDomainModels(List<CountryDto> countriesDto)
        {
            return countriesDto.Select(MapToDomainModel).ToList();
        }

        private Country MapToDomainModel(CountryDto dto)
        {
            return new Country
            {
                CommonName = dto.Name?.CommonName?.Trim() ?? "Unknown",
                OfficialName = dto.Name?.OfficialName?.Trim() ?? "Unknown",
                CountryCode = dto.Alpha2Code?.Trim() ?? dto.LegacyAlpha2Code?.Trim() ?? "XX",
                Capital = dto.Capitals?.FirstOrDefault()?.Trim() ?? "No capital",
                Region = dto.Region?.Trim() ?? "Unknown",
                Subregion = dto.Subregion?.Trim() ?? "Unknown",
                Population = dto.Population,
                FlagUrl = dto.Flags?.GetValueOrDefault("png")?.Trim() ?? dto.LegacyFlagUrl?.Trim() ?? string.Empty,
                Latitude = dto.Coordinates?.FirstOrDefault() ?? 0,
                Longitude = dto.Coordinates?.Count > 1 ? dto.Coordinates[1] : 0
            };
        }

        private async Task ClearExistingData()
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM Countries");
                await transaction.CommitAsync();
                _logger.LogInformation("Cleared existing country data");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clear existing data");
                throw new Exception("Database maintenance failed", ex);
            }
        }

        private async Task SaveCountries(List<Country> countries)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                
                await _context.Countries.AddRangeAsync(countries);
                await _context.SaveChangesAsync();
                
                await transaction.CommitAsync();
                _logger.LogInformation("Saved {Count} countries to database", countries.Count);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update failed");
                throw new Exception("Failed to save countries to database", ex);
            }
        }

        public async Task<List<Country>> GetAllCountriesAsync()
        {
            return await _context.Countries
                .AsNoTracking()
                .OrderBy(c => c.CommonName)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetCountryCountByRegionAsync()
        {
            var countries = await GetAllCountriesAsync();
            var result = new ConcurrentDictionary<string, int>();
            
            Parallel.ForEach(countries, country =>
            {
                result.AddOrUpdate(country.Region, 1, (_, count) => count + 1);
            });
            
            return result.OrderBy(kv => kv.Key)
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        public async Task<List<Country>> GetCountriesWithPopulationAboveAsync(long population)
        {
            var countries = await GetAllCountriesAsync();
            var result = new ConcurrentBag<Country>();
            
            Parallel.ForEach(countries, country =>
            {
                if (country.Population > population)
                {
                    result.Add(country);
                }
            });
            
            return result.OrderByDescending(c => c.Population).ToList();
        }

        public async Task<List<Country>> SearchCountriesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllCountriesAsync();

            return await _context.Countries
                .AsNoTracking()
                .Where(c => c.CommonName.Contains(searchTerm) || 
                       c.OfficialName.Contains(searchTerm) ||
                       c.Region.Contains(searchTerm) ||
                       c.Subregion.Contains(searchTerm))
                .OrderBy(c => c.CommonName)
                .ToListAsync();
        }

        public async Task<Country?> GetCountryByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 2)
                return null;

            return await _context.Countries
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CountryCode == code.ToUpper());
        }
    }
}