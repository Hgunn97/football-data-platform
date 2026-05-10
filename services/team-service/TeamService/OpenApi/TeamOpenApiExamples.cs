using TeamService.DTOs;
using TeamService.Models;

namespace TeamService.OpenApi;

/// <summary>
/// Centralized OpenAPI example payloads for Team-related endpoints.
/// </summary>
public static class TeamOpenApiExamples
{
    /// <summary>
    /// Example request body for creating a team.
    /// </summary>
    public static CreateTeamDto CreateTeamRequest => new()
    {
        Name = "Manchester United",
        ShortName = "MUN",
        Stadium = "Old Trafford",
        FoundedYear = 1878,
        League = League.PremierLeague
    };

    /// <summary>
    /// Example response body for a single team.
    /// </summary>
    public static TeamResponseDto TeamResponse => new()
    {
        Id = 1,
        Name = "Manchester United",
        ShortName = "MUN",
        Stadium = "Old Trafford",
        FoundedYear = 1878,
        League = League.PremierLeague
    };

    /// <summary>
    /// Example response body for a list of teams.
    /// </summary>
    public static IEnumerable<TeamResponseDto> TeamList => new[]
    {
        TeamResponse,
        new TeamResponseDto
        {
            Id = 2,
            Name = "Arsenal",
            ShortName = "ARS",
            Stadium = "Emirates Stadium",
            FoundedYear = 1886,
            League = League.PremierLeague
        }
    };
}

