using EduBot.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EduBot.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<
    ApplicationUser,
    IdentityRole<int>,
    int,
    IdentityUserClaim<int>,
    IdentityUserRole<int>,
    IdentityUserLogin<int>,
    IdentityRoleClaim<int>,
    IdentityUserToken<int>>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<TextChunk> TextChunks => Set<TextChunk>();
    public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Faculty> Faculties => Set<Faculty>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Student> Students { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<CourseTopic> CourseTopics { get; set; }
    public DbSet<CourseSemester> CourseSemesters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.User)
            .WithOne(u => u.Student)
            .HasForeignKey<Student>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Doctor>()
            .HasOne(ta => ta.User)
            .WithOne(u => u.Doctor)
            .HasForeignKey<Doctor>(ta => ta.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.SelectedCourse)
            .WithMany()
            .HasForeignKey(d => d.SelectedCourseId)
            .OnDelete(DeleteBehavior.SetNull);


        modelBuilder.Entity<CourseTopic>()
        .HasKey(ct => new { ct.CourseId, ct.TopicId });

        modelBuilder.Entity<CourseTopic>()
            .HasOne(ct => ct.Course)
            .WithMany(c => c.CourseTopics)
            .HasForeignKey(ct => ct.CourseId);

        modelBuilder.Entity<CourseTopic>()
            .HasOne(ct => ct.Topic)
            .WithMany(t => t.CourseTopics)
            .HasForeignKey(ct => ct.TopicId);

        modelBuilder.Entity<CourseSemester>()
            .HasKey(ct => new { ct.CourseId, ct.SemesterId });

        modelBuilder.Entity<CourseSemester>()
            .HasOne(ct => ct.Course)
            .WithMany(c => c.CourseSemesters)
            .HasForeignKey(ct => ct.CourseId);

        modelBuilder.Entity<CourseSemester>()
            .HasOne(ct => ct.Semester)
            .WithMany(t => t.CourseSemesters)
            .HasForeignKey(ct => ct.SemesterId);



        var floatArrayComparer = new ValueComparer<float[]>(
            (c1, c2) => c1.SequenceEqual(c2),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToArray()
        );

        modelBuilder.Entity<TextChunk>()
            .Property(e => e.EmbeddingVector)
            .HasConversion(
                v => string.Join(",", v),
                v => v.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(float.Parse).ToArray()
            )
            .Metadata.SetValueComparer(floatArrayComparer);
    }
}
