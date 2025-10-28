using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.Domain.Entities;


namespace Quiz.Infrastructure.Persistence.Configurations
{
   
    public class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
    {
        public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
        {
            builder.HasKey(a => a.Id);
            builder.HasOne(a => a.Attempt)
                   .WithMany(at => at.Answers)
                   .HasForeignKey(a => a.AttemptId)
              .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(a => a.Question)
                   .WithMany()
                   .HasForeignKey(a => a.QuestionId)
                     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
