using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Infrastructure.Data.Configurations;

public class WishlistConfiguration : IEntityTypeConfiguration<Wishlist>
{
    public void Configure(EntityTypeBuilder<Wishlist> builder)
    {
        builder.HasKey(w => w.Id);

        builder.HasIndex(w => new { w.StudentId, w.CourseId })
            .IsUnique();

        builder.HasOne(w => w.Student)
            .WithMany(s => s.Wishlists)
            .HasForeignKey(w => w.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(w => w.Course)
            .WithMany(c => c.Wishlists)
            .HasForeignKey(w => w.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}