using System.ComponentModel.DataAnnotations;

namespace BusinessInterfaces.Data.Cohort;

public class Cohort
{
    [Key] public Guid Id { get; init; }
    public int Order { get; set; } // the order in the queue
    public int NumberOfCreators { get; set; } // Amount of users in a cohort
    public DateTime EnqueuedAt { get; init; } = DateTime.UtcNow;
    public DateTime? DequeuedAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}