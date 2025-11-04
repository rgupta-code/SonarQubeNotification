namespace SonarQubeNotification.Models;

public class SonarQubeConfig
{
    public string BaseUrl { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string ProjectKey { get; set; } = string.Empty;
    public int PageSize { get; set; } = 100;
}

public class EmailConfig
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public List<string> ToEmails { get; set; } = new();
    public string Subject { get; set; } = "SonarQube Issues Notification";
}

public class AppConfig
{
    public SonarQubeConfig SonarQube { get; set; } = new();
    public EmailConfig Email { get; set; } = new();
    public List<string> Severities { get; set; } = new() { "BLOCKER", "CRITICAL", "MAJOR" };
    public List<string> Types { get; set; } = new() { "BUG", "VULNERABILITY", "CODE_SMELL" };
}

