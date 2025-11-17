namespace StadiumAnalytics.Api.Models
{

    public class GateActivity
    {
        public int Id { get; set; }
        public required string Gate { get; set; }
        public DateTime Timestamp { get; set; }
        public int NumberOfPeople { get; set; }
        public required string Type { get; set; }
    }
}