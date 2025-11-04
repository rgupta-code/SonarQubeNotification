using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SonarQubeNotification.Models;
using SonarQubeNotification.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();

// Configure logging
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Information);
});

// Bind configuration
var appConfig = new AppConfig();
configuration.Bind(appConfig);
services.AddSingleton(appConfig);
services.AddSingleton(appConfig.SonarQube);
services.AddSingleton(appConfig.Email);

// Register services
services.AddHttpClient<SonarQubeService>();
services.AddSingleton<SonarQubeService>();
services.AddSingleton<NotificationService>();

var serviceProvider = services.BuildServiceProvider();

var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
var sonarQubeService = serviceProvider.GetRequiredService<SonarQubeService>();
var notificationService = serviceProvider.GetRequiredService<NotificationService>();

try
{
    logger.LogInformation("Starting SonarQube notification process...");

    // Fetch issues from SonarQube
    var issues = await sonarQubeService.GetIssuesAsync(
        appConfig.Severities, 
        appConfig.Types);

    // Print to console
    notificationService.PrintToConsole(issues);

    // Send email notification
    if (issues.Count > 0 && appConfig.Email.ToEmails.Count > 0)
    {
        await notificationService.SendEmailNotificationAsync(issues);
    }

    logger.LogInformation("Notification process completed successfully.");
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred during the notification process");
    Environment.ExitCode = 1;
}

