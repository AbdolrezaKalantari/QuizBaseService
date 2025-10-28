using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.Domain.Entities;


namespace Quiz.Infrastructure.Persistence.Configurations
{
   
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
