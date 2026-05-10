using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TeamService.DTOs;
using TeamService.Service;

namespace TeamService.Controllers;

/// <summary>
/// Controller to handle all team related API calls
/// </summary>
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class TeamController(ITeamService teamService) : ControllerBase
{
  /// <summary>
  /// Get all teams
  /// </summary>
  [HttpGet]
  [ProducesResponseType(typeof(IEnumerable<TeamResponseDto>), StatusCodes.Status200OK)]
  public async Task<ActionResult<IEnumerable<TeamResponseDto>>> Get(CancellationToken cancellationToken)
  {
    var results = await teamService.GetTeams(cancellationToken);

    var response = results.Select(team => new TeamResponseDto
    {
      Id = team.Id,
      Name = team.Name,
      ShortName = team.ShortName,
      Stadium = team.Stadium,
      FoundedYear = team.FoundedYear,
      League = team.League
    });

    return Ok(response);
  }

  /// <summary>
  /// Get a single team by ID
  /// </summary>
  /// <param name="id">Id of the team to fetch</param>
  /// <param name="cancellationToken">Cancellation token</param>
  [HttpGet("{id}")]
  [ProducesResponseType(typeof(TeamResponseDto), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<TeamResponseDto>> Get(int id, CancellationToken cancellationToken)
  {
    var results = await teamService.GetTeam(id, cancellationToken);

    if (results == null)
      return NotFound();

    var response = new TeamResponseDto
    {
      Id = results.Id,
      Name = results.Name,
      ShortName = results.ShortName,
      Stadium = results.Stadium,
      FoundedYear = results.FoundedYear,
      League = results.League
    };

    return Ok(response);
  }

  /// <summary>
  /// Create a new team
  /// </summary>
  /// <param name="value">Team to create</param>
  /// <param name="cancellationToken">Cancellation token</param>
  [HttpPost]
  [ProducesResponseType(typeof(TeamResponseDto), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<TeamResponseDto>> Post([FromBody] CreateTeamDto value,
    CancellationToken cancellationToken)
  {
    var team = await teamService.CreateTeam(value, cancellationToken);

    var response = new TeamResponseDto
    {
      Id = team.Id,
      Name = team.Name,
      ShortName = team.ShortName,
      Stadium = team.Stadium,
      FoundedYear = team.FoundedYear,
      League = team.League
    };

    return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
  }

  /// <summary>
  /// Update an existing team
  /// </summary>
  /// <param name="id">ID of the team to update</param>
  /// <param name="value">Updated team information</param>
  /// <param name="cancellationToken">Cancellation token</param>
  [HttpPut("{id}")]
  [ProducesResponseType(typeof(TeamResponseDto), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Put(int id, [FromBody] UpdateTeamDto value,
    CancellationToken cancellationToken)
  {
    if (id != value.Id)
      return BadRequest("Id mismatch");

    var updated = await teamService.UpdateTeam(value, cancellationToken);

    if (!updated)
      return NotFound();

    return NoContent();
  }

  /// <summary>
  /// Delete a team
  /// </summary>
  /// <param name="id">ID of the team to delete</param>
  /// <param name="cancellationToken">Cancellation token</param>
  [HttpDelete("{id}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
  {
    var deleted = await teamService.DeleteTeam(id, cancellationToken);

    if (!deleted)
      return NotFound();

    return NoContent();
  }
}