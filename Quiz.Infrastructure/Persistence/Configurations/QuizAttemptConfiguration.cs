using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.Domain.Entities;

namespace Quiz.Infrastructure.Persistence.Configurations
{

   
    public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
    {
        public void Configure(EntityTypeBuilder<QuizAttempt> builder)
        {
            builder.HasKey(a => a.Id);
            builder.HasOne(a => a.Quiz)
                   .WithMany(q => q.QuizAttempts)
                   .HasForeignKey(a => a.QuizId)
                    .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(a => a.User)
                   .WithMany(u => u.QuizAttempts)
                   .HasForeignKey(a => a.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
