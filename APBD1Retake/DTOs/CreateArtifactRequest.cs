namespace APBD1Retake.DTOs;

public class CreateArtifactRequest
{
    public ArtifactInputDto Artifact { get; set; }
    public ProjectInputDto Project { get; set; }
}

public class ArtifactInputDto
{
    public int  ArtifactId { get; set; }
    public string Name { get; set; }
    public DateTime OriginDate { get; set; }
    public int InstitutionId { get; set; }
}

public class ProjectInputDto
{
    public int  ProjectId { get; set; }
    public string Objective { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}