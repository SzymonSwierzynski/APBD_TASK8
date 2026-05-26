using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _db;

    public StudentsController(UniversityTasksDbContext db)
    {
        _db = db;
    }

    [HttpGet("{idStudent:int}/dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetDashboard(int idStudent)
    {
        var dashboard = await _db.Students.AsNoTracking()
            .Where(s => s.StudentId == idStudent)
            .Select(s => new StudentDashboardDto
            {
                StudentId = s.StudentId,
                IndexNumber = s.IndexNumber,
                FullName = s.FirstName + " " + s.LastName,
                IsActive = s.IsActive,
                Enrollments = s.Enrollments.Select(e => new StudentEnrollmentDto
                {
                    EnrollmentId = e.EnrollmentId,
                    CourseId = e.CourseId,
                    CourseCode = e.Course.Code,
                    CourseName = e.Course.Name,
                    Status = e.Status,
                    EnrolledAt = e.EnrolledAt
                }).ToList(),
                Submissions = s.Submissions.Select(sub => new StudentSubmissionDto
                {
                    SubmissionId = sub.SubmissionId,
                    AssignmentId = sub.AssignmentId,
                    AssignmentTitle = sub.Assignment.Title,
                    CourseCode = sub.Assignment.Course.Code,
                    RepositoryUrl = sub.RepositoryUrl,
                    Status = sub.Status,
                    Score = sub.Score,
                    SubmittedAt = sub.SubmittedAt
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (dashboard == null)
        {
            return NotFound($"Student with id {idStudent} not found.");
        }

        return Ok(dashboard);
    }
}
