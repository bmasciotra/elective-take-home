namespace BusinessInterfaces.Data.Waitlist;

public class AddCreatorsToWaitList
{
    public required Guid WaitlistId { get; init; }
    public required int NumberOfCreators { get; init; }
}