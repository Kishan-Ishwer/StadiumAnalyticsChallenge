namespace StadiumAnalytics.Api.Events
{
    public record GateActivityEvent(
        string Gate,
        DateTime Timestamp,
        int NumberOfPeople,
        string Type
    );
}