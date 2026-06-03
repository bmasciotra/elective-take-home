namespace BusinessInterfaces.Data.Waitlist;

public class UpdateWaitlistRequest
{
    public required Guid WaitlistId { get; init; }
    public int? Creators { get; init; }
}