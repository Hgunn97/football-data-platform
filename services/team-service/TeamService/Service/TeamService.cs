using Microsoft.EntityFrameworkCore;
using TeamService.Data;
using TeamService.DTOs;
using TeamService.Models;

namespace TeamService.Service;

/// <summary>
/// Service for managing team operations
/// </summary>
public class TeamService(AppDbContext appDbContext) : ITeamService
{
  /// <summary>
  /// Get a list of all teams from the database
  /// </summary>
  /// <param name="cancellationToken">Cancellation token</param>
  /// <returns>List of teams</returns>
  public async Task<List<Team>> GetTeams(CancellationToken cancellationToken = default)
  {
    return await appDbContext.Teams.ToListAsync(cancellationToken);
  }

  /// <summary>
  /// Get a single team from the db based on the ID
  /// </summary>
  /// <param name="id">Id of the team to filter by</param>
  /// <param name="cancellationToken">Cancellation token</param>
  /// <returns>Single team with matching id. Null if no match found</returns>
  public async Task<Team?> GetTeam(int id, CancellationToken cancellationToken = default)
  {
    return await appDbContext.Teams.FindAsync([id],
      cancellationToken: cancellationToken);
  }

  /// <summary>
  /// Create a new team to add to the db
  /// </summary>
  /// <param name="team">New team to add</param>
  /// <param name="cancellationToken">Cancellation token</param>
  /// <returns>Team added</returns>
  public async Task<Team> CreateTeam(CreateTeamDto team, CancellationToken cancellationToken = default)
  {
    var newTeam = new Team
    {
      Name = team.Name,
      ShortName = team.ShortName,
      Stadium = team.Stadium,
      FoundedYear = team.FoundedYear,
      League = team.League
    };

    appDbContext.Teams.Add(newTeam);
    await appDbContext.SaveChangesAsync(cancellationToken);

    return newTeam;
  }

  /// <summary>
  /// Update an existing team within the db
  /// </summary>
  /// <param name="team">Team to update with new details</param>
  /// <param name="cancellationToken">Cancellation token</param>
  /// <returns>Bool value if the team was updated successfully or not</returns>
  public async Task<bool> UpdateTeam(UpdateTeamDto team, CancellationToken cancellationToken = default)
  {
    var teamToUpdate = await appDbContext.Teams.FindAsync(
      [team.Id], cancellationToken: cancellationToken);
    if (teamToUpdate == null)
      return false;

    teamToUpdate.Name = team.Name;
    teamToUpdate.ShortName = team.ShortName;
    teamToUpdate.Stadium = team.Stadium;
    teamToUpdate.FoundedYear = team.FoundedYear;
    teamToUpdate.League = team.League;

    await appDbContext.SaveChangesAsync(cancellationToken);

    return true;
  }

  /// <summary>
  /// Deletes a team within the db
  /// </summary>
  /// <param name="id">Id of team to delete</param>
  /// <param name="cancellationToken">Cancellation token</param>
  /// <returns>Bool value if the team was deleted successfully or not</returns>
  public async Task<bool> DeleteTeam(int id, CancellationToken cancellationToken = default)
  {
    var team = await appDbContext.Teams.FindAsync(
      [id], cancellationToken: cancellationToken);

    if (team == null)
      return false;

    appDbContext.Teams.Remove(team);
    await appDbContext.SaveChangesAsync(cancellationToken);

    return true;
  }
}