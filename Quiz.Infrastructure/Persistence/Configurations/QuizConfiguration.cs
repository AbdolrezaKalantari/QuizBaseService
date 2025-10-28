using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Quiz.Infrastructure.Persistence.Configurations
{
   
    public class QuizConfiguration : IEntityTypeConfiguration<QuizService.Domain.Entities.Quiz>
    {
        public void Configure(EntityTypeBuilder<QuizService.Domain.Entities.Quiz> builder)
        {
            builder.HasKey(q => q.Id);
            builder.Property(q => q.Title)
                     .IsRequired()
                     .HasMaxLength(200);
            builder.Property(q => q.DurationMinutes).IsRequired();
            builder.Property(q => q.PassingScore).HasDefaultValue(0);
        }
    }
}
