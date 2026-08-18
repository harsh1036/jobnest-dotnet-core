using JobNest.Domain.Entities;
using JobNest.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace JobNest.Infrastructure.Data;

public class JobNestDbContext(DbContextOptions<JobNestDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<AptitudeTest> AptitudeTests => Set<AptitudeTest>();
    public DbSet<AptitudeQuestion> AptitudeQuestions => Set<AptitudeQuestion>();
    public DbSet<AptitudeOption> AptitudeOptions => Set<AptitudeOption>();
    public DbSet<TestAttempt> TestAttempts => Set<TestAttempt>();
    public DbSet<AttemptAnswer> AttemptAnswers => Set<AttemptAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.PasswordHash).HasColumnName("password").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Role).HasColumnName("role").HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        });

        modelBuilder.Entity<CandidateProfile>(entity =>
        {
            entity.ToTable("candidate_profiles");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.Property(x => x.Headline).HasColumnName("headline").HasMaxLength(255);
            entity.Property(x => x.Location).HasColumnName("location").HasMaxLength(255);
            entity.Property(x => x.Bio).HasColumnName("bio").HasColumnType("TEXT");
            entity.Property(x => x.TechStack).HasColumnName("tech_stack").HasColumnType("TEXT");
            entity.Property(x => x.ExperienceLevel).HasColumnName("experience_level").HasMaxLength(50);
            entity.Property(x => x.GithubUrl).HasColumnName("github_url").HasMaxLength(500);
            entity.Property(x => x.LinkedinUrl).HasColumnName("linkedin_url").HasMaxLength(500);
            entity.Property(x => x.ProfileImageUrl).HasColumnName("profile_image_url").HasMaxLength(500);
            entity.Property(x => x.ResumeFileName).HasColumnName("resume_file_name").HasMaxLength(255);
            entity.Property(x => x.ProfileCompleted).HasColumnName("profile_completed").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
            entity.HasOne(x => x.User).WithOne(x => x.CandidateProfile).HasForeignKey<CandidateProfile>(x => x.UserId);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.ToTable("jobs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.RecruiterId).HasColumnName("recruiter_id");
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Company).HasColumnName("company").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Location).HasColumnName("location").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Salary).HasColumnName("salary").HasMaxLength(100);
            entity.Property(x => x.ExpLevel).HasColumnName("exp_level").HasMaxLength(50);
            entity.Property(x => x.AptitudeCutoff).HasColumnName("aptitude_cutoff").HasDefaultValue(70);
            entity.Property(x => x.Skills).HasColumnName("skills").HasColumnType("TEXT").IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasColumnType("TEXT");
            entity.Property(x => x.Deadline).HasColumnName("deadline").HasMaxLength(50);
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        });

        modelBuilder.Entity<Resume>(entity =>
        {
            entity.ToTable("resumes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(x => x.FilePath).HasColumnName("file_path").HasMaxLength(500).IsRequired();
            entity.Property(x => x.FileName).HasColumnName("file_name").HasMaxLength(255).IsRequired();
            entity.Property(x => x.ParsedJson).HasColumnName("parsed_json").HasColumnType("TEXT");
            entity.Property(x => x.UploadedAt).HasColumnName("uploaded_at").IsRequired();
            entity.HasOne(x => x.User).WithMany(x => x.Resumes).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(x => new { x.UserId, x.UploadedAt });
        });

        modelBuilder.Entity<AptitudeTest>(entity =>
        {
            entity.ToTable("aptitude_tests");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasColumnType("TEXT");
            entity.Property(x => x.DurationMinutes).HasColumnName("duration_minutes").IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        });

        modelBuilder.Entity<AptitudeQuestion>(entity =>
        {
            entity.ToTable("aptitude_questions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.TestId).HasColumnName("test_id").IsRequired();
            entity.Property(x => x.Section).HasColumnName("section").HasMaxLength(100).IsRequired();
            entity.Property(x => x.Text).HasColumnName("text").HasColumnType("TEXT").IsRequired();
            entity.Property(x => x.Points).HasColumnName("points").IsRequired();
            entity.HasOne(x => x.Test).WithMany(x => x.Questions).HasForeignKey(x => x.TestId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AptitudeOption>(entity =>
        {
            entity.ToTable("aptitude_options");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.QuestionId).HasColumnName("question_id").IsRequired();
            entity.Property(x => x.Text).HasColumnName("text").HasMaxLength(500).IsRequired();
            entity.Property(x => x.IsCorrect).HasColumnName("is_correct").IsRequired();
            entity.HasOne(x => x.Question).WithMany(x => x.Options).HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TestAttempt>(entity =>
        {
            entity.ToTable("test_attempts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.TestId).HasColumnName("test_id").IsRequired();
            entity.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(x => x.StartedAt).HasColumnName("started_at").IsRequired();
            entity.Property(x => x.SubmittedAt).HasColumnName("submitted_at");
            entity.Property(x => x.TotalScore).HasColumnName("total_score");
            entity.Property(x => x.MaxScore).HasColumnName("max_score").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(50).IsRequired();
            entity.HasOne(x => x.Test).WithMany().HasForeignKey(x => x.TestId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User).WithMany(x => x.TestAttempts).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AttemptAnswer>(entity =>
        {
            entity.ToTable("attempt_answers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.AttemptId).HasColumnName("attempt_id").IsRequired();
            entity.Property(x => x.QuestionId).HasColumnName("question_id").IsRequired();
            entity.Property(x => x.SelectedOptionId).HasColumnName("selected_option_id");
            entity.Property(x => x.IsCorrect).HasColumnName("is_correct").IsRequired();
            entity.Property(x => x.ScoreAwarded).HasColumnName("score_awarded").IsRequired();
            entity.HasOne(x => x.Attempt).WithMany(x => x.Answers).HasForeignKey(x => x.AttemptId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Question).WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.SelectedOption).WithMany().HasForeignKey(x => x.SelectedOptionId).OnDelete(DeleteBehavior.SetNull);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Job>().HasData(
            new Job { Id = 1, Title = "Frontend React Engineer", Company = "Acme Corp", Location = "Remote / Bengaluru", Salary = "₹8 LPA - ₹12 LPA", ExpLevel = "0-2", AptitudeCutoff = 80, Skills = "React, JavaScript, CSS, HTML", Description = "Build responsive, high-performance web applications.", Deadline = "2026-12-31", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Job { Id = 2, Title = "Full Stack Java Developer", Company = "Enterprise Scale", Location = "Pune / Hybrid", Salary = "₹10 LPA - ₹15 LPA", ExpLevel = "1-3", AptitudeCutoff = 85, Skills = "Java, Spring Boot, SQL, React", Description = "Implement robust enterprise backend microservices.", Deadline = "2026-12-31", CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Job { Id = 3, Title = "Backend Node.js Engineer", Company = "CloudScale Technologies", Location = "Hyderabad / Remote", Salary = "₹9 LPA - ₹14 LPA", ExpLevel = "0-3", AptitudeCutoff = 80, Skills = "Node.js, Express, JavaScript, PostgreSQL, SQL, REST API", Description = "Develop scalable REST APIs.", Deadline = "2026-12-31", CreatedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<AptitudeTest>().HasData(
            new AptitudeTest { Id = 1, Title = "Graduate Aptitude Baseline", Description = "Core aptitude baseline assessment.", DurationMinutes = 30, IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<AptitudeQuestion>().HasData(
            new AptitudeQuestion { Id = 1, TestId = 1, Section = "Quantitative", Text = "What is 15% of 200?", Points = 5 },
            new AptitudeQuestion { Id = 2, TestId = 1, Section = "Logical", Text = "If all A are B and all B are C, then all A are C. True or False?", Points = 5 }
        );

        modelBuilder.Entity<AptitudeOption>().HasData(
            new AptitudeOption { Id = 1, QuestionId = 1, Text = "30", IsCorrect = true },
            new AptitudeOption { Id = 2, QuestionId = 1, Text = "20", IsCorrect = false },
            new AptitudeOption { Id = 3, QuestionId = 1, Text = "25", IsCorrect = false },
            new AptitudeOption { Id = 4, QuestionId = 1, Text = "40", IsCorrect = false },
            new AptitudeOption { Id = 5, QuestionId = 2, Text = "True", IsCorrect = true },
            new AptitudeOption { Id = 6, QuestionId = 2, Text = "False", IsCorrect = false }
        );
    }
}
