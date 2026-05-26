using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionDto
{
    [Required]
    public int SubmissionId { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Required]
    [StringLength(161)]
    public string StudentFullName { get; set; } = null!;

    [Required]
    public int AssignmentId { get; set; }

    [Required]
    [StringLength(160)]
    public string AssignmentTitle { get; set; } = null!;

    [Required]
    [StringLength(300)]
    [Url]
    public string RepositoryUrl { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int? Score { get; set; }

    [StringLength(1000)]
    public string? Feedback { get; set; }

    [Required]
    public DateTime SubmittedAt { get; set; }
}
