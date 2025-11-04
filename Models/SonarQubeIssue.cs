namespace SonarQubeNotification.Models;

public class SonarQubeIssue
{
    public string Key { get; set; } = string.Empty;
    public string Rule { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Component { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public int Line { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime? CreationDate { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class SonarQubeIssuesResponse
{
    public List<SonarQubeIssue> Issues { get; set; } = new();
    public int Total { get; set; }
    public int P { get; set; }
    public int Ps { get; set; }
}

