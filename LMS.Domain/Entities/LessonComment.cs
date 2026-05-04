using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class LessonComment : BaseEntity
{
    public int StudentId { get; set; }
    public int LessonId { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int? ParentId { get; set; } // للـ Replies

    public Student Student { get; set; } = null!;
    public Lesson Lesson { get; set; } = null!;
    public LessonComment? Parent { get; set; }
    public ICollection<LessonComment> Replies { get; set; } = [];
}