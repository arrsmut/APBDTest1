using APBD1Retake.DTOs;
using APBD1Retake.Models;
using APBD1Retake.Repositories;

namespace APBD1Retake.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDetailsDto?> GetProjectAsync(int id)
    {
       return await _projectRepository.GetProjectAsync(id);
    }

    public async Task AddArtifactAndProjectAsync(CreateArtifactRequest request)
    {
        var artifact = new Artifact
        {
            ArtifactId = request.Artifact.ArtifactId,
            Name = request.Artifact.Name,
            OriginDate = request.Artifact.OriginDate,
            InstitutionId = request.Artifact.InstitutionId
        };
        var project = new PreservationProject
        {
            ProjectId = request.Project.ProjectId,
            Objective = request.Project.Objective,
            StartDate = request.Project.StartDate,
            EndDate = request.Project.EndDate,
            ArtifactId = request.Artifact.ArtifactId
        };
        await _projectRepository.AddArtifactAndProjectAsync(artifact,project);
    }
}