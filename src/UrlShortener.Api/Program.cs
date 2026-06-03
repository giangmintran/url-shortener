using UrlShortener.Api.Endpoints;
using UrlShortener.Application;
using UrlShortener.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exceptionFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();

        if (exceptionFeature?.Error is ArgumentException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
        }
        else if (exceptionFeature?.Error is InvalidOperationException)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }

        await Results.Problem(
            title: "Request failed",
            detail: exceptionFeature?.Error.Message,
            statusCode: context.Response.StatusCode)
            .ExecuteAsync(context);
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var applyMigrations = builder.Configuration.GetValue("Database:ApplyMigrationsOnStartup", true);

if (applyMigrations)
{
    await app.Services.ApplyDatabaseMigrationsAsync(app.Lifetime.ApplicationStopping);
}

app.UseHttpsRedirection();

app.MapGroup("/api/urls")
    .WithTags("Urls")
    .MapCreateShortUrlEndpoint();

app.MapRedirectShortUrlEndpoints();
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.Run();
