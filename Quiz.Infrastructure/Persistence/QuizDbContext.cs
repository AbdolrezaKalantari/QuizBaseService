using Microsoft.EntityFrameworkCore;
using QuizService.Domain.Entities;


namespace Quiz.Infrastructure.Persistence
{
  
    public class QuizDbContext : DbContext
    {
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<QuizService.Domain.Entities.Quiz> Quizzes => Set<QuizService.Domain.Entities.Quiz>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Choice> Choices => Set<Choice>();
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<AttemptAnswer> Answers => Set<AttemptAnswer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuizDbContext).Assembly);
        }

    }
}
