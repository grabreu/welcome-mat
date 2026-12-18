using Serilog;
using WelcomeMat.Api;
using WelcomeMat.Api.Behaviors;
using WelcomeMat.Email;
using WelcomeMat.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddProblemDetails();
builder.Services.AddJwtBearerAuthentication();
builder.Services.AddHealthChecks();
builder.Services.AddApiDocumentation();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
});

builder.Services.AddEmailModule();
builder.Services.AddUsersModule();

var app = builder.Build();

app.UseRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapApiDocumentation();
app.MapHealthEndpoints();

app.MapUsersEndpoints();

await app.RunAsync();
