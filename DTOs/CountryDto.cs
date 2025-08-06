using System.Text.Json.Serialization;

namespace CountriesIntegration.DTOs
{
    /// <summary>
    /// Comprehensive country data transfer object that supports all versions
    /// of the REST Countries API (v2, v3, and v3.1) with proper null safety
    /// </summary>
    public class CountryDto
    {
        // Core Identification
        [JsonPropertyName("name")]
        public NameDto? Name { get; set; }
        
        [JsonPropertyName("cca2")]
        public string? Alpha2Code { get; set; }
        
        [JsonPropertyName("cca3")]
        public string? Alpha3Code { get; set; }
        
        [JsonPropertyName("ccn3")]
        public string? NumericCode { get; set; }

        // Geographic Information
        [JsonPropertyName("region")]
        public string? Region { get; set; }
        
        [JsonPropertyName("subregion")]
        public string? Subregion { get; set; }
        
        [JsonPropertyName("capital")]
        public List<string>? Capitals { get; set; }
        
        [JsonPropertyName("latlng")]
        public List<double>? Coordinates { get; set; }
        
        [JsonPropertyName("area")]
        public double? AreaInSquareKm { get; set; }

        // Demographic Data
        [JsonPropertyName("population")]
        public long Population { get; set; }
        
        [JsonPropertyName("demonyms")]
        public Dictionary<string, DemonymDto>? Demonyms { get; set; }

        // Political Status
        [JsonPropertyName("independent")]
        public bool? IsIndependent { get; set; }
        
        [JsonPropertyName("status")]
        public string? Status { get; set; }
        
        [JsonPropertyName("unMember")]
        public bool? IsUNMember { get; set; }

        // Codes and Identification
        [JsonPropertyName("tld")]
        public List<string>? TopLevelDomains { get; set; }
        
        [JsonPropertyName("idd")]
        public InternationalDialingDto? DialingCodes { get; set; }

        // Cultural Information
        [JsonPropertyName("languages")]
        public Dictionary<string, string>? Languages { get; set; }
        
        [JsonPropertyName("translations")]
        public Dictionary<string, TranslationDto>? Translations { get; set; }

        // Visual Representations
        [JsonPropertyName("flags")]
        public Dictionary<string, string>? Flags { get; set; }
        
        [JsonPropertyName("coatOfArms")]
        public Dictionary<string, string>? CoatOfArms { get; set; }

        // v2 API Compatibility
        [JsonPropertyName("alpha2Code")]
        public string? LegacyAlpha2Code { get; set; }
        
        [JsonPropertyName("alpha3Code")]
        public string? LegacyAlpha3Code { get; set; }
        
        [JsonPropertyName("nativeName")]
        public string? LegacyNativeName { get; set; }
        
        [JsonPropertyName("flag")]
        public string? LegacyFlagUrl { get; set; }

        // Nested DTO Definitions
        public class NameDto
        {
            [JsonPropertyName("common")]
            public string? CommonName { get; set; }
            
            [JsonPropertyName("official")]
            public string? OfficialName { get; set; }
            
            [JsonPropertyName("nativeName")]
            public Dictionary<string, NativeNameDto>? NativeNames { get; set; }
        }

        public class NativeNameDto
        {
            [JsonPropertyName("official")]
            public string? Official { get; set; }
            
            [JsonPropertyName("common")]
            public string? Common { get; set; }
        }

        public class DemonymDto
        {
            [JsonPropertyName("f")]
            public string? Feminine { get; set; }
            
            [JsonPropertyName("m")]
            public string? Masculine { get; set; }
        }

        public class InternationalDialingDto
        {
            [JsonPropertyName("root")]
            public string? RootCode { get; set; }
            
            [JsonPropertyName("suffixes")]
            public List<string>? Suffixes { get; set; }
        }

        public class TranslationDto
        {
            [JsonPropertyName("official")]
            public string? Official { get; set; }
            
            [JsonPropertyName("common")]
            public string? Common { get; set; }
        }
    }
}