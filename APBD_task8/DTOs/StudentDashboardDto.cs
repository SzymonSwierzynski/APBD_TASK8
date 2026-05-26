using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class StudentDashboardDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    [StringLength(20)]
    public string IndexNumber { get; set; } = null!;

    [Required]
    [StringLength(161)]
    public string FullName { get; set; } = null!;

    public bool IsActive { get; set; }

    [Required]
    public List<StudentEnrollmentDto> Enrollments { get; set; } = new();

    [Required]
    public List<StudentSubmissionDto> Submissions { get; set; } = new();
}

public class StudentEnrollmentDto
{
    [Required]
    public int EnrollmentId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = null!;

    [Required]
    [StringLength(160)]
    public string CourseName { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = null!;

    [Required]
    public DateOnly EnrolledAt { get; set; }
}

public class StudentSubmissionDto
{
    [Required]
    public int SubmissionId { get; set; }

    [Required]
    public int AssignmentId { get; set; }

    [Required]
    [StringLength(160)]
    public string AssignmentTitle { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = null!;

    [Required]
    [StringLength(300)]
    [Url]
    public string RepositoryUrl { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int? Score { get; set; }

    [Required]
    public DateTime SubmittedAt { get; set; }
}
