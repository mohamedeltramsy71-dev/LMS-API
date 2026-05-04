using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Infrastructure.Data.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(i => i.Email)
            .IsUnique();

        builder.Property(i => i.PasswordHash)
            .IsRequired();

        builder.Property(i => i.Bio)
            .HasMaxLength(1000);

        builder.Property(i => i.ProfilePictureUrl)
            .HasMaxLength(500);
    }
}