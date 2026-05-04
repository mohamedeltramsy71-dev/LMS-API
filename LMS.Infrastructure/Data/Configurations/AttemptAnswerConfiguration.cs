using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Infrastructure.Data.Configurations;

public class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
    {
        builder.HasKey(aa => aa.Id);

        builder.HasOne(aa => aa.QuizAttempt)
            .WithMany(qa => qa.AttemptAnswers)
            .HasForeignKey(aa => aa.QuizAttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(aa => aa.Question)
            .WithMany(q => q.AttemptAnswers)
            .HasForeignKey(aa => aa.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(aa => aa.SelectedAnswer)
            .WithMany(a => a.AttemptAnswers)
            .HasForeignKey(aa => aa.SelectedAnswerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}