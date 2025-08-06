namespace CountriesIntegration.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string CommonName { get; set; }
        public string OfficialName { get; set; }
        public string Capital { get; set; }
        public string Region { get; set; }
        public long Population { get; set; }
        public string FlagUrl { get; set; }
        public string Subregion { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string CountryCode { get; set; }
    }
}