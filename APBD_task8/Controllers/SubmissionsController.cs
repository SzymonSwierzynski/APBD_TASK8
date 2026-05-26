using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _service;

    public SubmissionsController(SubmissionService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<SubmissionDto>> Create([FromBody] CreateSubmissionDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return result.Status switch
        {
            SubmissionOperationStatus.Success => CreatedAtAction(nameof(Create), new { id = result.Value!.SubmissionId }, result.Value),
            SubmissionOperationStatus.NotFound => NotFound(result.Error),
            SubmissionOperationStatus.Conflict => Conflict(result.Error),
            _ => BadRequest(result.Error)
        };
    }

    [HttpPut("{idSubmission:int}/grade")]
    public async Task<ActionResult<SubmissionDto>> Grade(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        var result = await _service.GradeAsync(idSubmission, dto);
        return result.Status switch
        {
            SubmissionOperationStatus.Success => Ok(result.Value),
            SubmissionOperationStatus.NotFound => NotFound(result.Error),
            _ => BadRequest(result.Error)
        };
    }

    [HttpDelete("{idSubmission:int}")]
    public async Task<IActionResult> Delete(int idSubmission)
    {
        var result = await _service.DeleteAsync(idSubmission);
        return result.Status switch
        {
            SubmissionOperationStatus.Success => NoContent(),
            SubmissionOperationStatus.NotFound => NotFound(result.Error),
            _ => BadRequest(result.Error)
        };
    }
}
