var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.MapGet("/api/templates", () =>
{
    var folder = Path.Combine(app.Environment.ContentRootPath, "templates");

    if (!Directory.Exists(folder))
        return Results.Json(Array.Empty<object>());

    var files = Directory.GetFiles(folder)
        .Select(Path.GetFileName)
        .Select(fileName => new { FileName = fileName });

    return Results.Json(files);
});

app.Run();
