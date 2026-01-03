namespace EventPlanner.Persistence.Model
{
    public class Locatie
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public string Beschrijving { get; set; }
        public int GpsLat { get; set; }
        public int GpsLon { get; set; }
    }
}
