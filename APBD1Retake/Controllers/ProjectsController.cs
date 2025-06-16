using APBD1Retake.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD1Retake.Controllers;

[ApiController]
[Route("api/{controller}")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _service;

    public ProjectsController(IProjectService service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(int id)
    {
        var project = await _service.GetProjectAsync(id);
        if(project is null) return NotFound();
        return Ok(project);
    }
    
}