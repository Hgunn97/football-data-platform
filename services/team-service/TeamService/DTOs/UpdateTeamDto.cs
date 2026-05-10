namespace TeamService.DTOs;

/// <summary>
/// DTO class used to represent a team when updating an existing team in the database.
/// </summary>
public class UpdateTeamDto: CreateTeamDto
{
  /// <example>1</example>
  public int Id { get; set; }
}