using Asp.Versioning;

namespace TeamService.Extensions;

/// <summary>
/// Static class containing extension methods for configuring API versioning and OpenAPI documentation.
/// </summary>
public static class OpenApiExtensions
{
  /// <summary>
  /// Adds API versioning with URL segment reader and OpenAPI document-per-version support,
  /// along with OpenAPI documentation generation for Scalar.
  /// </summary>
  /// <param name="services">The service collection</param>
  /// <returns>The updated service collection</returns>
  public static IServiceCollection AddApiVersioningAndOpenApi(this IServiceCollection services)
  {
    services.AddApiVersioning(options =>
      {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
      })
      .AddApiExplorer(options =>
      {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
      })
      .AddMvc()
      .AddOpenApi(options =>
      {
        //options.Document.AddSchemaTransformer<TeamSchemaTransformer>();
        //options.Document.AddOperationTransformer<TeamOperationTransformer>();
      });


    return services;
  }
}
