using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class AssignmentDto
{
    [Required]
    public int AssignmentId { get; set; }

    [Required]
    [StringLength(160)]
    public string Title { get; set; } = null!;

    [Required]
    public DateTime DueDate { get; set; }

    [Range(0, int.MaxValue)]
    public int MaxPoints { get; set; }

    public bool IsPublished { get; set; }

    [Range(0, int.MaxValue)]
    public int SubmissionCount { get; set; }
}
