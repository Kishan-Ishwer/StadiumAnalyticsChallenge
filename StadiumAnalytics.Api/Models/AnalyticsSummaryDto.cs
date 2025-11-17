namespace StadiumAnalytics.Api.Models
{

    public class AnalyticsSummaryDto
    {
        public required string Gate { get; set; }
        public required string Type { get; set; }
        public long NumberOfPeople { get; set; }
    }
}