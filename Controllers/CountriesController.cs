using CountriesIntegration.Services;
using Microsoft.AspNetCore.Mvc;

namespace CountriesIntegration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;
        
        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet("fetch")]
        public async Task<IActionResult> FetchCountries()
        {
            await _countryService.FetchAndSaveCountriesAsync();
            return Ok("Countries fetched and saved successfully");
        }

        [HttpGet("regions")]
        public async Task<IActionResult> GetCountryCountByRegion()
        {
            var result = await _countryService.GetCountryCountByRegionAsync();
            return Ok(result);
        }

        [HttpGet("population/{minPopulation}")]
        public async Task<IActionResult> GetCountriesWithPopulationAbove(long minPopulation)
        {
            var result = await _countryService.GetCountriesWithPopulationAboveAsync(minPopulation);
            return Ok(result);
        }
    }
}