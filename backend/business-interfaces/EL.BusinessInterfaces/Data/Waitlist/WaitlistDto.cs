namespace BusinessInterfaces.Data.Waitlist;

public class WaitlistDto
{
    public required Waitlist Waitlist { get; init; }
    public required int CreatorsWaiting { get; init; }
}