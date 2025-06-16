using APBD1Retake.DTOs;

namespace APBD1Retake.Services;

public interface IProjectService
{
    Task<ProjectDetailsDto?> GetProjectAsync(int id);
    Task AddArtifactAndProjectAsync(CreateArtifactRequest request);
}