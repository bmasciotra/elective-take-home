namespace BusinessInterfaces.Data.Waitlist;

public class AddCohortToWaitlistRequest
{
    public required Guid CohortId { get; init; }
    public required Guid WaitlistId { get; init; }
}