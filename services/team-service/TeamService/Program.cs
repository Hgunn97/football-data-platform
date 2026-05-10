using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using TeamService.Data;
using TeamService.Extensions;
using TeamService.Service;
using TeamService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=teams.db"));

builder.Services.AddApiVersioningAndOpenApi();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    });

builder.Services.AddValidatorsFromAssemblyContaining<CreateTeamValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateTeamValidator>();
builder.Services.AddFluentValidationClientsideAdapters();

builder.Services.AddScoped<ITeamService, TeamService.Service.TeamService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();

    app.MapScalarApiReference(options =>
    {
        var descriptions = app.DescribeApiVersions();
        for (var i = 0; i < descriptions.Count; i++)
        {
            var description = descriptions[i];
            options.AddDocument(description.GroupName, description.GroupName,
                isDefault: i == descriptions.Count - 1);
        }
    });
}

app.UseRouting();
app.MapControllers();

await app.RunAsync();



