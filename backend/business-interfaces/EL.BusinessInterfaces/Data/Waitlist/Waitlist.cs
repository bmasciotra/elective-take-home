using System.ComponentModel.DataAnnotations;

namespace BusinessInterfaces.Data.Waitlist;

public class Waitlist
{
    [Key] public Guid Id { get; init; }
    [StringLength(50)] public required string Name { get; init; }

    // Enforce the capacity as a constraint on the model level
    [Range(3, 50)] public int Capacity { get; init; } = 10; // Set default capacity to 10
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Our "Queue" the ICollection maintains references of cohorts in the waitlist and their perceived order
    public ICollection<Cohort.Cohort> Entries { get; set; } = new List<Cohort.Cohort>();
}