using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class GradeSubmissionDto
{
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Score cannot be lower than 0.")]
    public int Score { get; set; }

    [StringLength(1000, ErrorMessage = "Feedback cannot exceed 1000 characters.")]
    public string? Feedback { get; set; }
}
