using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public enum SubmissionOperationStatus
{
    Success,
    NotFound,
    BadRequest,
    Conflict
}

public class SubmissionOperationResult<T>
{
    public SubmissionOperationStatus Status { get; init; }
    public string? Error { get; init; }
    public T? Value { get; init; }

    public static SubmissionOperationResult<T> Ok(T value) => new() { Status = SubmissionOperationStatus.Success, Value = value };
    public static SubmissionOperationResult<T> NotFound(string error) => new() { Status = SubmissionOperationStatus.NotFound, Error = error };
    public static SubmissionOperationResult<T> BadRequest(string error) => new() { Status = SubmissionOperationStatus.BadRequest, Error = error };
    public static SubmissionOperationResult<T> Conflict(string error) => new() { Status = SubmissionOperationStatus.Conflict, Error = error };
}

public class SubmissionService
{
    private readonly UniversityTasksDbContext _db;

    public SubmissionService(UniversityTasksDbContext db)
    {
        _db = db;
    }

    public async Task<SubmissionOperationResult<SubmissionDto>> CreateAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) ||
            !dto.RepositoryUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return SubmissionOperationResult<SubmissionDto>.BadRequest("RepositoryUrl must be non-empty and start with https://.");
        }

        var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);
        if (student == null)
        {
            return SubmissionOperationResult<SubmissionDto>.NotFound($"Student with id {dto.StudentId} not found.");
        }

        if (!student.IsActive)
        {
            return SubmissionOperationResult<SubmissionDto>.BadRequest("Student is not active.");
        }

        var assignment = await _db.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);
        if (assignment == null)
        {
            return SubmissionOperationResult<SubmissionDto>.NotFound($"Assignment with id {dto.AssignmentId} not found.");
        }

        if (!assignment.IsPublished)
        {
            return SubmissionOperationResult<SubmissionDto>.BadRequest("Assignment is not published.");
        }

        var isEnrolled = await _db.Enrollments.AnyAsync(e =>
            e.StudentId == dto.StudentId &&
            e.CourseId == assignment.CourseId &&
            (e.Status == "Active" || e.Status == "Completed"));
        if (!isEnrolled)
        {
            return SubmissionOperationResult<SubmissionDto>.BadRequest("Student is not enrolled (Active/Completed) in the course owning this assignment.");
        }

        var duplicate = await _db.Submissions.AnyAsync(s =>
            s.AssignmentId == dto.AssignmentId && s.StudentId == dto.StudentId);
        if (duplicate)
        {
            return SubmissionOperationResult<SubmissionDto>.Conflict("This student already submitted this assignment.");
        }

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = now,
            Status = assignment.IsOverdue(now) ? "Late" : "Submitted"
        };

        _db.Submissions.Add(submission);
        await _db.SaveChangesAsync();

        var result = new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            StudentId = student.StudentId,
            StudentFullName = student.FullName,
            AssignmentId = assignment.AssignmentId,
            AssignmentTitle = assignment.Title,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback,
            SubmittedAt = submission.SubmittedAt
        };

        return SubmissionOperationResult<SubmissionDto>.Ok(result);
    }

    public async Task<SubmissionOperationResult<SubmissionDto>> GradeAsync(int submissionId, GradeSubmissionDto dto)
    {
        var submission = await _db.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
            .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

        if (submission == null)
        {
            return SubmissionOperationResult<SubmissionDto>.NotFound($"Submission with id {submissionId} not found.");
        }

        if (dto.Score < 0)
        {
            return SubmissionOperationResult<SubmissionDto>.BadRequest("Score cannot be lower than 0.");
        }

        if (dto.Score > submission.Assignment.MaxPoints)
        {
            return SubmissionOperationResult<SubmissionDto>.BadRequest(
                $"Score cannot be higher than the assignment's MaxPoints ({submission.Assignment.MaxPoints}).");
        }

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _db.SaveChangesAsync();

        var result = new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            StudentId = submission.StudentId,
            StudentFullName = submission.Student.FullName,
            AssignmentId = submission.AssignmentId,
            AssignmentTitle = submission.Assignment.Title,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback,
            SubmittedAt = submission.SubmittedAt
        };

        return SubmissionOperationResult<SubmissionDto>.Ok(result);
    }

    public async Task<SubmissionOperationResult<bool>> DeleteAsync(int submissionId)
    {
        var submission = await _db.Submissions.FirstOrDefaultAsync(s => s.SubmissionId == submissionId);
        if (submission == null)
        {
            return SubmissionOperationResult<bool>.NotFound($"Submission with id {submissionId} not found.");
        }

        if (submission.Status == "Graded")
        {
            return SubmissionOperationResult<bool>.BadRequest("A graded submission cannot be deleted.");
        }

        _db.Submissions.Remove(submission);
        await _db.SaveChangesAsync();

        return SubmissionOperationResult<bool>.Ok(true);
    }
}
