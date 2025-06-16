namespace APBD1Retake.DTOs;

public class ProjectDetailsDto
{
    public int ProjectId { get; set; }
    public string Objective { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ArtifactDto Artifact { get; set; } 
    public List<StaffAssignmentDto> StaffAssignments { get; set; } = new();
}