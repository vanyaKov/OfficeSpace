using System.Text.Json.Serialization;
using OfficeSpace.Api.Endpoints;
using OfficeSpace.Api.Swagger;
using OfficeSpace.Api.Middleware;
using OfficeSpace.Api.Services;
using OfficeSpace.Application;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Infrastructure;
using OfficeSpace.Infrastructure.Options;
using OfficeSpace.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOfficeSpaceSwagger();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
            .SetIsOriginAllowed(_ => true));
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthEndpoints();
app.MapOfficeEndpoints();

await DatabaseSeeder.SeedAsync(app.Services);

app.Run();
