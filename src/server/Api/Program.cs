using EsportsTrainingAnalysis.Application.Leaderboards;
using EsportsTrainingAnalysis.Application.Sessions;
using EsportsTrainingAnalysis.Application.Standards;
using EsportsTrainingAnalysis.Domain.Repositories;
using EsportsTrainingAnalysis.Infrastructure.Persistence;
using EsportsTrainingAnalysis.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 仓储注册：当前使用内存实现；接入 PostgreSQL 时替换为 EF Core 实现，接口不变。
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<ISessionRepository, InMemorySessionRepository>();
builder.Services.AddSingleton<IStandardConfigRepository, InMemoryStandardConfigRepository>();
builder.Services.AddSingleton<ILeaderboardRepository, InMemoryLeaderboardRepository>();

// 用例处理器注册。
builder.Services.AddTransient<SubmitSessionHandler>();
builder.Services.AddTransient<GetHistoryHandler>();
builder.Services.AddTransient<UploadLocalSessionHandler>();
builder.Services.AddTransient<GetStandardConfigsHandler>();
builder.Services.AddTransient<GetLeaderboardHandler>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors();
app.MapControllers();

app.Run();
