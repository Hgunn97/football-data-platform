using TeamService.DTOs;
using TeamService.Models;

namespace TeamService.Service;

public interface ITeamService
{
    /// <summary>
    /// Get a list of all teams from the database
    /// </summary>
    /// <returns>List of teams</returns>
    Task<List<Team>> GetTeams(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a single team from the db based on the ID
    /// </summary>
    /// <param name="id">Id of the team to filter by</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Single team with matching id. Null is no match found</returns>
    Task<Team?> GetTeam(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new team to add to the db
    /// </summary>
    /// <param name="team">New team to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Team added</returns>
    Task<Team> CreateTeam(CreateTeamDto team, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing team within the db
    /// </summary>
    /// <param name="team">Team to update with new details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Bool value if the team was updated successfully or not</returns>
    Task<bool> UpdateTeam(UpdateTeamDto team, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a team within the db
    /// </summary>
    /// <param name="id">Id of team to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Bool value if the team was deleted successfully or not</returns>
    Task<bool> DeleteTeam(int id, CancellationToken cancellationToken = default);
}