using LMS.Application.DTOs.Rating;
using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RatingsController : ControllerBase
{
    private readonly LmsDbContext _context;

    public RatingsController(LmsDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddRating([FromBody] CreateRatingDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { message = "Rating must be between 1 and 5" });

        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == dto.StudentId
                                   && e.CourseId == dto.CourseId);

        if (enrollment is null)
            return BadRequest(new { message = "Student must be enrolled in the course to rate it" });

        var existing = await _context.CourseRatings
            .FirstOrDefaultAsync(r => r.StudentId == dto.StudentId
                                   && r.CourseId == dto.CourseId);

        if (existing is not null)
            return BadRequest(new { message = "You have already rated this course" });

        var rating = new LMS.Domain.Entities.CourseRating
        {
            StudentId = dto.StudentId,
            CourseId = dto.CourseId,
            Rating = dto.Rating,
            Review = dto.Review
        };

        await _context.CourseRatings.AddAsync(rating);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Rating added successfully", id = rating.Id });
    }

    [HttpGet("course/{courseId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCourseRatings(int courseId)
    {
        var ratings = await _context.CourseRatings
            .Include(r => r.Student)
            .Where(r => r.CourseId == courseId)
            .Select(r => new RatingDto
            {
                Id = r.Id,
                StudentId = r.StudentId,
                StudentName = $"{r.Student.FirstName} {r.Student.LastName}",
                Rating = r.Rating,
                Review = r.Review,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(ratings);
    }

    [HttpGet("course/{courseId}/stats")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCourseStats(int courseId)
    {
        var ratings = await _context.CourseRatings
            .Where(r => r.CourseId == courseId)
            .ToListAsync();

        if (!ratings.Any())
            return Ok(new CourseRatingStatsDto { CourseId = courseId });

        var stats = new CourseRatingStatsDto
        {
            CourseId = courseId,
            AverageRating = Math.Round(ratings.Average(r => r.Rating), 2),
            TotalRatings = ratings.Count,
            FiveStars = ratings.Count(r => r.Rating == 5),
            FourStars = ratings.Count(r => r.Rating == 4),
            ThreeStars = ratings.Count(r => r.Rating == 3),
            TwoStars = ratings.Count(r => r.Rating == 2),
            OneStar = ratings.Count(r => r.Rating == 1)
        };

        return Ok(stats);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRating(int id, [FromBody] CreateRatingDto dto)
    {
        var rating = await _context.CourseRatings
            .FirstOrDefaultAsync(r => r.Id == id
                                   && r.StudentId == dto.StudentId);

        if (rating is null)
            return NotFound(new { message = "Rating not found" });

        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { message = "Rating must be between 1 and 5" });

        rating.Rating = dto.Rating;
        rating.Review = dto.Review;
        rating.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Rating updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRating(int id)
    {
        var rating = await _context.CourseRatings.FindAsync(id);
        if (rating is null)
            return NotFound(new { message = "Rating not found" });

        _context.CourseRatings.Remove(rating);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}