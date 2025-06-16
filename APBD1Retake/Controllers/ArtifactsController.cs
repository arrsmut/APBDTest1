using APBD1Retake.DTOs;
using APBD1Retake.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD1Retake.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtifactsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ArtifactsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateArtifactRequest request)
    {
        await _projectService.AddArtifactAndProjectAsync(request);
        return Created("", null);
    }
}