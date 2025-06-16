using APBD1Retake.DTOs;
using APBD1Retake.Models;
using Microsoft.Data.SqlClient;

namespace APBD1Retake.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly IConfiguration _configuration;

    public ProjectRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<ProjectDetailsDto?> GetProjectAsync(int id)
{
    using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
    await conn.OpenAsync();

    var projectCmd = new SqlCommand("SELECT ProjectId, Objective, StartDate, EndDate, ArtifactId FROM Preservation_Project WHERE ProjectId = @id", conn);
    projectCmd.Parameters.AddWithValue("@id", id);
    using var reader = await projectCmd.ExecuteReaderAsync();
    if (!await reader.ReadAsync()) return null;

    var dto = new ProjectDetailsDto
    {
        ProjectId = reader.GetInt32(0),
        Objective = reader.GetString(1),
        StartDate = reader.GetDateTime(2),
        EndDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3)
    };
    int artifactId = reader.GetInt32(4);
    await reader.CloseAsync();

    var artifactCmd = new SqlCommand("SELECT Name, OriginDate, InstitutionId FROM Artifact WHERE ArtifactId = @id", conn);
    artifactCmd.Parameters.AddWithValue("@id", artifactId);
    using var artReader = await artifactCmd.ExecuteReaderAsync();
    await artReader.ReadAsync();
    dto.Artifact = new ArtifactDto
    {
        Name = artReader.GetString(0),
        OriginDate = artReader.GetDateTime(1),
        Institution = new InstitutionDto()
    };
    int institutionId = artReader.GetInt32(2);
    await artReader.CloseAsync();

    var instCmd = new SqlCommand("SELECT InstitutionId, Name, FoundedYear FROM Institution WHERE InstitutionId = @id", conn);
    instCmd.Parameters.AddWithValue("@id", institutionId);
    using var instReader = await instCmd.ExecuteReaderAsync();
    await instReader.ReadAsync();
    dto.Artifact.Institution = new InstitutionDto
    {
        InstitutionId = instReader.GetInt32(0),
        Name = instReader.GetString(1),
        FoundedYear = instReader.GetInt32(2)
    };
    await instReader.CloseAsync();

    var staffCmd = new SqlCommand(@"
        SELECT s.FirstName, s.LastName, s.HireDate, sa.Role
        FROM Staff_Assignment sa
        JOIN Staff s ON sa.StaffId = s.StaffId
        WHERE sa.ProjectId = @id", conn);
    staffCmd.Parameters.AddWithValue("@id", id);
    using var staffReader = await staffCmd.ExecuteReaderAsync();
    while (await staffReader.ReadAsync())
    {
        dto.StaffAssignments.Add(new StaffAssignmentDto
        {
            FirstName = staffReader.GetString(0),
            LastName = staffReader.GetString(1),
            HireDate = staffReader.GetDateTime(2),
            Role = staffReader.GetString(3)
        });
    }

    return dto;
}

    public async Task AddArtifactAndProjectAsync(Artifact artifact, PreservationProject project)
    {
        using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        await conn.OpenAsync();
        using var transaction = await conn.BeginTransactionAsync();

        try
        {
            var insertArtifact = new SqlCommand("INSERT INTO Artifact (ArtifactId, Name, OriginDate, InstitutionId) VALUES (@id, @n, @d, @i)", conn, (SqlTransaction)transaction);
            insertArtifact.Parameters.AddWithValue("@id", artifact.ArtifactId);
            insertArtifact.Parameters.AddWithValue("@n", artifact.Name);
            insertArtifact.Parameters.AddWithValue("@d", artifact.OriginDate);
            insertArtifact.Parameters.AddWithValue("@i", artifact.InstitutionId);
            await insertArtifact.ExecuteNonQueryAsync();

            var insertProject = new SqlCommand("INSERT INTO Preservation_Project (ProjectId, Objective, StartDate, EndDate, ArtifactId) VALUES (@id, @o, @s, @e, @a)", conn, (SqlTransaction)transaction);
            insertProject.Parameters.AddWithValue("@id", project.ProjectId);
            insertProject.Parameters.AddWithValue("@o", project.Objective);
            insertProject.Parameters.AddWithValue("@s", project.StartDate);
            insertProject.Parameters.AddWithValue("@e", (object?)project.EndDate ?? DBNull.Value);
            insertProject.Parameters.AddWithValue("@a", project.ArtifactId);
            await insertProject.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}