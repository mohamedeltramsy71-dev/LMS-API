namespace LMS.Application.DTOs.Rating;

public class CreateRatingDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Rating { get; set; }
    public string? Review { get; set; }
}

public class RatingDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Review { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CourseRatingStatsDto
{
    public int CourseId { get; set; }
    public double AverageRating { get; set; }
    public int TotalRatings { get; set; }
    public int FiveStars { get; set; }
    public int FourStars { get; set; }
    public int ThreeStars { get; set; }
    public int TwoStars { get; set; }
    public int OneStar { get; set; }
}