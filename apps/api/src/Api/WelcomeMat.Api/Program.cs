using Serilog;
using WelcomeMat.Api;
using WelcomeMat.Api.Behaviors;
using WelcomeMat.Modules.Identity;
using WelcomeMat.Modules.Notifications;
using WelcomeMat.Modules.Profiles;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddProblemDetails();
builder.Services.AddJsonDefaults();
builder.Services.AddRateLimiting();
builder.Services.AddJwtBearerAuthentication();
builder.Services.AddHealthChecks();
builder.Services.AddApiDocumentation();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
});

builder.AddIdentityModule();
builder.AddProfilesModule();
builder.AddNotificationsModule();

var app = builder.Build();

app.UseRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapApiDocumentation();
app.MapHealthEndpoints();

app.MapIdentityModule();
app.MapProfilesModule();
app.MapNotificationsModule();

await app.RunAsync();
