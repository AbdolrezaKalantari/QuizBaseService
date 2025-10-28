using Microsoft.EntityFrameworkCore;
using QuizService.Domain.Entities;


namespace Quiz.Infrastructure.Persistence.Configurations
{
    
    public class ChoiceConfiguration : IEntityTypeConfiguration<Choice>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Choice> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Text).IsRequired()
                   .HasMaxLength(500);
            builder.HasOne(c => c.Question)
                .WithMany(q => q.Choices)
                .HasForeignKey(c => c.QuestionId);
        }
    }
}
