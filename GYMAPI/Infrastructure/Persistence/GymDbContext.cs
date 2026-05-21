using GYMAPI.Domain.Common;
using GYMAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GYMAPI.Infrastructure.Persistence;

public sealed class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();
    public DbSet<WorkoutPlanExercise> WorkoutPlanExercises => Set<WorkoutPlanExercise>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedUtc = utcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedUtc = utcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasIndex(member => member.Email).IsUnique();
            entity.Property(member => member.FirstName).HasMaxLength(100);
            entity.Property(member => member.LastName).HasMaxLength(100);
            entity.Property(member => member.Email).HasMaxLength(256);
            entity.Property(member => member.PhoneNumber).HasMaxLength(30);
            entity.HasOne(member => member.AssignedTrainer)
                .WithMany(trainer => trainer.AssignedMembers)
                .HasForeignKey(member => member.AssignedTrainerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasIndex(trainer => trainer.Email).IsUnique();
            entity.Property(trainer => trainer.FirstName).HasMaxLength(100);
            entity.Property(trainer => trainer.LastName).HasMaxLength(100);
            entity.Property(trainer => trainer.Email).HasMaxLength(256);
            entity.Property(trainer => trainer.PhoneNumber).HasMaxLength(30);
            entity.Property(trainer => trainer.Specialty).HasMaxLength(150);
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.Property(membership => membership.Price).HasPrecision(18, 2);
            entity.Property(membership => membership.Type).HasConversion<string>().HasMaxLength(32);
            entity.Property(membership => membership.Status).HasConversion<string>().HasMaxLength(32);
            entity.HasOne(membership => membership.Member)
                .WithMany(member => member.Memberships)
                .HasForeignKey(membership => membership.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.HasIndex(exercise => exercise.Name).IsUnique();
            entity.Property(exercise => exercise.Name).HasMaxLength(180);
            entity.Property(exercise => exercise.MuscleGroup).HasMaxLength(120);
            entity.Property(exercise => exercise.Equipment).HasMaxLength(120);
            entity.Property(exercise => exercise.Instructions).HasMaxLength(2000);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(payment => payment.Amount).HasPrecision(18, 2);
            entity.Property(payment => payment.Method).HasConversion<string>().HasMaxLength(32);
            entity.Property(payment => payment.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(payment => payment.TransactionReference).HasMaxLength(120);
            entity.Property(payment => payment.Notes).HasMaxLength(500);
            entity.HasOne(payment => payment.Member)
                .WithMany(member => member.Payments)
                .HasForeignKey(payment => payment.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(payment => payment.Membership)
                .WithMany(membership => membership.Payments)
                .HasForeignKey(payment => payment.MembershipId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.Property(record => record.Notes).HasMaxLength(500);
            entity.HasOne(record => record.Member)
                .WithMany(member => member.AttendanceRecords)
                .HasForeignKey(record => record.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutPlan>(entity =>
        {
            entity.Property(plan => plan.Name).HasMaxLength(180);
            entity.Property(plan => plan.Goal).HasMaxLength(300);
            entity.Property(plan => plan.Notes).HasMaxLength(1000);
            entity.HasOne(plan => plan.Member)
                .WithMany(member => member.WorkoutPlans)
                .HasForeignKey(plan => plan.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(plan => plan.Trainer)
                .WithMany(trainer => trainer.WorkoutPlans)
                .HasForeignKey(plan => plan.TrainerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<WorkoutPlanExercise>(entity =>
        {
            entity.Property(exercise => exercise.DayOfWeek).HasConversion<string>().HasMaxLength(16);
            entity.Property(exercise => exercise.Notes).HasMaxLength(500);
            entity.HasIndex(exercise => new { exercise.WorkoutPlanId, exercise.DayOfWeek, exercise.SortOrder });
            entity.HasOne(exercise => exercise.WorkoutPlan)
                .WithMany(plan => plan.Exercises)
                .HasForeignKey(exercise => exercise.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(exercise => exercise.Exercise)
                .WithMany(exercise => exercise.WorkoutPlanExercises)
                .HasForeignKey(exercise => exercise.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
