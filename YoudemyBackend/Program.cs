using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using YoudemyBackend.Extensions;
using YoudemyBackend.Agents;
using YoudemyBackend.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration
var configuration = builder.Configuration;

// DbContext
var conn = configuration.GetConnectionString("DefaultConnection") ?? configuration["ConnectionStrings:DefaultConnection"];
builder.Services.AddDbContext<YoudemyBackend.Data.ApplicationDbContext>(options =>
    options.UseSqlServer(conn));

// Services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<YoudemyBackend.Services.AuthService>();
builder.Services.AddScoped<YoudemyBackend.Services.YouTubeService>();
builder.Services.AddScoped<YoudemyBackend.Services.CourseQueryService>();
builder.Services.AddScoped<YoudemyBackend.Services.ProgressService>();
builder.Services.AddHttpClient<NvidiaNimClient>();
builder.Services.AddHttpClient<YoudemyBackend.Services.YouTubeService>();
builder.Services.AddScoped<TutorAgent>();
builder.Services.AddScoped<QuizAgent>();
builder.Services.AddScoped<SummaryAgent>();
builder.Services.AddScoped<RecommendationAgent>();
builder.Services.AddScoped<LearningPathAgent>();
builder.Services.AddScoped<ProgressCoachAgent>();

// JWT Auth
builder.Services.AddJwtAuth(configuration);

// CORS
builder.Services.AddCors(options =>
{
    var frontendUrl = configuration["FrontendUrl"] ?? "http://localhost:3000";
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(frontendUrl)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<YoudemyBackend.Middleware.ErrorHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<YoudemyBackend.Data.ApplicationDbContext>();
    if (db.Database.GetMigrations().Any())
    {
        db.Database.Migrate();
    }
    else
    {
        db.Database.EnsureCreated();
    }
    YoudemyBackend.Data.ApplicationDbContext.SeedSampleData(db);
}

app.Run();
