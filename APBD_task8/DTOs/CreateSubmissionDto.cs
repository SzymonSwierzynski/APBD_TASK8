using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class CreateSubmissionDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "AssignmentId must be a positive integer.")]
    public int AssignmentId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a positive integer.")]
    public int StudentId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "RepositoryUrl is required.")]
    [StringLength(300, MinimumLength = 8, ErrorMessage = "RepositoryUrl must be between 8 and 300 characters.")]
    [RegularExpression(@"^https:\/\/.+", ErrorMessage = "RepositoryUrl must start with https://.")]
    [Url(ErrorMessage = "RepositoryUrl must be a valid URL.")]
    public string RepositoryUrl { get; set; } = null!;
}
