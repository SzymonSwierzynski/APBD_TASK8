using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class CourseDto
{
    [Required]
    public int CourseId { get; set; }

    [Required]
    [StringLength(20)]
    public string Code { get; set; } = null!;

    [Required]
    [StringLength(160)]
    public string Name { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int Credits { get; set; }

    [Range(0, int.MaxValue)]
    public int AssignmentCount { get; set; }
}
