namespace BusinessInterfaces.Data.Waitlist;

public class DequeueCreatorsRequest
{
    public Guid WaitlistId { get; init; }
    public int NumberOfCreators { get; init; }
}