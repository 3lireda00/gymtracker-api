namespace GymTracker.Api.Models;

public abstract class AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class User : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public string? GoogleSubject { get; set; }
    public ICollection<UserSplit> Splits { get; set; } = [];
}

public sealed class Exercise : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string TargetMuscle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public bool IsDeleted { get; set; }
}

public sealed class UserSplit : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public bool IsTemplate { get; set; }
    public bool IsDeleted { get; set; }
    public ICollection<SplitDay> Days { get; set; } = [];
}

public sealed class SplitDay : AuditableEntity
{
    public Guid UserSplitId { get; set; }
    public UserSplit UserSplit { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public ICollection<SplitDayExercise> Exercises { get; set; } = [];
}

public sealed class SplitDayExercise : AuditableEntity
{
    public Guid SplitDayId { get; set; }
    public SplitDay SplitDay { get; set; } = null!;
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int Order { get; set; }
    public int? TargetSets { get; set; }
    public int? TargetReps { get; set; }
}

public sealed class WorkoutSession : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid? SplitDayId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
    public ICollection<WorkoutSet> Sets { get; set; } = [];
}

public sealed class WorkoutSet : AuditableEntity
{
    public Guid WorkoutSessionId { get; set; }
    public WorkoutSession WorkoutSession { get; set; } = null!;
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int SetNumber { get; set; }
    public int Reps { get; set; }
    public decimal WeightKg { get; set; }
    public string? Notes { get; set; }
}

public sealed class BodyWeight : AuditableEntity
{
    public Guid UserId { get; set; }
    public decimal WeightKg { get; set; }
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
}
