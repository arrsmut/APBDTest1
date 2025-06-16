using APBD1Retake.DTOs;
using APBD1Retake.Models;

namespace APBD1Retake.Repositories;

public interface IProjectRepository
{
    Task<ProjectDetailsDto?> GetProjectAsync(int id);
    Task AddArtifactAndProjectAsync(Artifact artifact,PreservationProject project);
}