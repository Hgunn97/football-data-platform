using TeamService.Models;

namespace TeamService.DTOs;

/// <summary>
/// DTO class used to represent a team when creating a team in the database.
/// </summary>
public class CreateTeamDto
{
  /// <example>Manchester United</example>
  public required string Name { get; set; }
  
  /// <example>MUN</example>
  public required string ShortName { get; set; }

  /// <example>Old Trafford</example>
  public required string Stadium { get; set; }
  
  /// <example>1878</example>
  public int FoundedYear { get; set; }

  /// <example>PremierLeague</example>
  public League League { get; set; }
}