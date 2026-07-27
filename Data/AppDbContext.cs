using GymTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<UserSplit> UserSplits => Set<UserSplit>();
    public DbSet<SplitDay> SplitDays => Set<SplitDay>();
    public DbSet<SplitDayExercise> SplitDayExercises => Set<SplitDayExercise>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<WorkoutSet> WorkoutSets => Set<WorkoutSet>();
    public DbSet<BodyWeight> BodyWeights => Set<BodyWeight>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<WorkoutSet>().Property(x => x.WeightKg).HasPrecision(6, 2);
        modelBuilder.Entity<BodyWeight>().Property(x => x.WeightKg).HasPrecision(5, 2);
        modelBuilder.Entity<SplitDay>().HasMany(x => x.Exercises).WithOne(x => x.SplitDay).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserSplit>().HasMany(x => x.Days).WithOne(x => x.UserSplit).OnDelete(DeleteBehavior.Cascade);
    }
}
