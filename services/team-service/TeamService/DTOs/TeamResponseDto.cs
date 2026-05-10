namespace TeamService.DTOs;

/// <summary>
/// DTO class used to represent a team when sending data back to the client.
/// Inherits from CreateTeamDto to include the Name and Stadium properties,
/// and adds an Id property to represent the unique identifier of the team in the database.
/// </summary>
public class TeamResponseDto : CreateTeamDto
{
  /// <example>1</example>
  public int Id { get; set; }
}