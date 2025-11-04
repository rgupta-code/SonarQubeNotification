using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Logging;
using SonarQubeNotification.Models;

namespace SonarQubeNotification.Services;

public class NotificationService
{
    private readonly EmailConfig _config;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(EmailConfig config, ILogger<NotificationService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendEmailNotificationAsync(List<SonarQubeIssue> issues, CancellationToken cancellationToken = default)
    {
        if (issues.Count == 0)
        {
            _logger.LogInformation("No issues to notify about");
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_config.FromName, _config.FromEmail));
            
            foreach (var email in _config.ToEmails)
            {
                message.To.Add(MailboxAddress.Parse(email));
            }

            message.Subject = $"{_config.Subject} - {issues.Count} Issue(s) Found";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = GenerateHtmlEmailBody(issues);
            bodyBuilder.TextBody = GenerateTextEmailBody(issues);
            
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_config.SmtpServer, _config.SmtpPort, 
                _config.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None, cancellationToken);
            
            if (!string.IsNullOrEmpty(_config.Username))
            {
                await client.AuthenticateAsync(_config.Username, _config.Password, cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Email notification sent successfully to {Recipients}", 
                string.Join(", ", _config.ToEmails));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email notification");
            throw;
        }
    }

    public void PrintToConsole(List<SonarQubeIssue> issues)
    {
        if (issues.Count == 0)
        {
            Console.WriteLine("No issues found.");
            return;
        }

        Console.WriteLine("\n=== SonarQube Issues Notification ===");
        Console.WriteLine($"Total Issues: {issues.Count}\n");

        var groupedBySeverity = issues.GroupBy(i => i.Severity)
            .OrderByDescending(g => GetSeverityPriority(g.Key));

        foreach (var group in groupedBySeverity)
        {
            Console.WriteLine($"\n[{group.Key}] ({group.Count()} issues)");
            Console.WriteLine(new string('-', 80));

            foreach (var issue in group.OrderByDescending(i => GetSeverityPriority(i.Severity)))
            {
                Console.WriteLine($"  Component: {issue.Component}");
                Console.WriteLine($"  Line: {issue.Line}");
                Console.WriteLine($"  Type: {issue.Type}");
                Console.WriteLine($"  Message: {issue.Message}");
                Console.WriteLine($"  Status: {issue.Status}");
                Console.WriteLine();
            }
        }
    }

    private string GenerateHtmlEmailBody(List<SonarQubeIssue> issues)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        h1 {{ color: #333; }}
        table {{ border-collapse: collapse; width: 100%; margin-top: 20px; }}
        th, td {{ border: 1px solid #ddd; padding: 12px; text-align: left; }}
        th {{ background-color: #4CAF50; color: white; }}
        tr:nth-child(even) {{ background-color: #f2f2f2; }}
        .severity-BLOCKER {{ background-color: #ff6b6b; color: white; }}
        .severity-CRITICAL {{ background-color: #ff8787; }}
        .severity-MAJOR {{ background-color: #ffd43b; }}
        .severity-MINOR {{ background-color: #74c0fc; }}
        .severity-INFO {{ background-color: #e9ecef; }}
    </style>
</head>
<body>
    <h1>SonarQube Issues Notification</h1>
    <p><strong>Total Issues Found: {issues.Count}</strong></p>
    <table>
        <thead>
            <tr>
                <th>Severity</th>
                <th>Type</th>
                <th>Component</th>
                <th>Line</th>
                <th>Status</th>
                <th>Message</th>
            </tr>
        </thead>
        <tbody>";

        foreach (var issue in issues.OrderByDescending(i => GetSeverityPriority(i.Severity)))
        {
            html += $@"
            <tr>
                <td class=""severity-{issue.Severity}"">{issue.Severity}</td>
                <td>{issue.Type}</td>
                <td>{issue.Component}</td>
                <td>{issue.Line}</td>
                <td>{issue.Status}</td>
                <td>{System.Net.WebUtility.HtmlEncode(issue.Message)}</td>
            </tr>";
        }

        html += @"
        </tbody>
    </table>
</body>
</html>";

        return html;
    }

    private string GenerateTextEmailBody(List<SonarQubeIssue> issues)
    {
        var text = $"SonarQube Issues Notification\n\nTotal Issues Found: {issues.Count}\n\n";
        
        var groupedBySeverity = issues.GroupBy(i => i.Severity)
            .OrderByDescending(g => GetSeverityPriority(g.Key));

        foreach (var group in groupedBySeverity)
        {
            text += $"\n[{group.Key}] ({group.Count()} issues)\n";
            text += new string('-', 80) + "\n";

            foreach (var issue in group.OrderByDescending(i => GetSeverityPriority(i.Severity)))
            {
                text += $"  Component: {issue.Component}\n";
                text += $"  Line: {issue.Line}\n";
                text += $"  Type: {issue.Type}\n";
                text += $"  Message: {issue.Message}\n";
                text += $"  Status: {issue.Status}\n\n";
            }
        }

        return text;
    }

    private int GetSeverityPriority(string severity)
    {
        return severity switch
        {
            "BLOCKER" => 5,
            "CRITICAL" => 4,
            "MAJOR" => 3,
            "MINOR" => 2,
            "INFO" => 1,
            _ => 0
        };
    }
}

