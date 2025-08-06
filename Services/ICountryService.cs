using CountriesIntegration.Models;

namespace CountriesIntegration.Services
{
    public interface ICountryService
    {
        Task FetchAndSaveCountriesAsync();
        Task<List<Country>> GetAllCountriesAsync();
        Task<Dictionary<string, int>> GetCountryCountByRegionAsync();
        Task<List<Country>> GetCountriesWithPopulationAboveAsync(long population);
    }
}