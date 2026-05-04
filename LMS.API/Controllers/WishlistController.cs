using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly LmsDbContext _context;

    public WishlistController(LmsDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddToWishlist(
        [FromQuery] int studentId,
        [FromQuery] int courseId)
    {
        var course = await _context.Courses.FindAsync(courseId);
        if (course is null)
            return NotFound(new { message = "Course not found" });

        var existing = await _context.Wishlists
            .FirstOrDefaultAsync(w => w.StudentId == studentId
                                   && w.CourseId == courseId);

        if (existing is not null)
            return BadRequest(new { message = "Course already in wishlist" });

        var wishlist = new LMS.Domain.Entities.Wishlist
        {
            StudentId = studentId,
            CourseId = courseId
        };

        await _context.Wishlists.AddAsync(wishlist);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Course added to wishlist successfully" });
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetWishlist(int studentId)
    {
        var wishlist = await _context.Wishlists
            .Include(w => w.Course)
                .ThenInclude(c => c.Instructor)
            .Where(w => w.StudentId == studentId)
            .Select(w => new
            {
                w.Id,
                w.CourseId,
                w.Course.Title,
                w.Course.Description,
                w.Course.ThumbnailUrl,
                w.Course.Price,
                w.Course.IsFree,
                InstructorName = $"{w.Course.Instructor.FirstName} {w.Course.Instructor.LastName}",
                w.CreatedAt
            })
            .ToListAsync();

        return Ok(wishlist);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromWishlist(int id)
    {
        var wishlist = await _context.Wishlists.FindAsync(id);
        if (wishlist is null)
            return NotFound(new { message = "Wishlist item not found" });

        _context.Wishlists.Remove(wishlist);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("student/{studentId}/check/{courseId}")]
    public async Task<IActionResult> CheckWishlist(int studentId, int courseId)
    {
        var exists = await _context.Wishlists
            .AnyAsync(w => w.StudentId == studentId && w.CourseId == courseId);

        return Ok(new { isInWishlist = exists });
    }
}