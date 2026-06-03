namespace BusinessInterfaces.Data.Cohort;

public class CohortDto
{
    public required Cohort Cohort { get; set; }
    public required Guid WaitlistId { get; set; }
}