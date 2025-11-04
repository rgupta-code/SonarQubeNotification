# SonarQube Notification Service

A .NET console application that fetches issues from SonarQube and sends email notifications.

## Features

- Fetches issues from SonarQube API
- Filters issues by severity (BLOCKER, CRITICAL, MAJOR, etc.) and type (BUG, VULNERABILITY, CODE_SMELL)
- Sends email notifications with formatted issue details
- Displays issues in the console
- Configurable via `appsettings.json`

## Prerequisites

- .NET 8.0 SDK or later
- SonarQube instance with API access
- SMTP server for email notifications (e.g., Gmail, Outlook)

## Configuration

1. Edit `appsettings.json` with your settings:

### SonarQube Configuration

- **BaseUrl**: Your SonarQube instance URL (e.g., `https://sonarqube.example.com`)
- **Token**: Your SonarQube authentication token
  - Generate in SonarQube: User > My Account > Security > Generate Tokens
- **ProjectKey**: The key of your SonarQube project
- **PageSize**: Number of issues to fetch per page (default: 100)

### Email Configuration

- **SmtpServer**: SMTP server address (e.g., `smtp.gmail.com`)
- **SmtpPort**: SMTP port (587 for TLS, 465 for SSL)
- **Username**: Your email username
- **Password**: Your email password or app-specific password
- **UseSsl**: Set to `true` for TLS/SSL
- **FromEmail**: Sender email address
- **FromName**: Sender display name
- **ToEmails**: List of recipient email addresses
- **Subject**: Email subject line

### Filter Configuration

- **Severities**: List of severities to include (BLOCKER, CRITICAL, MAJOR, MINOR, INFO)
- **Types**: List of issue types to include (BUG, VULNERABILITY, CODE_SMELL)

## Environment Variables

You can override configuration values using environment variables:

- `SonarQube__BaseUrl`
- `SonarQube__Token`
- `SonarQube__ProjectKey`
- `Email__SmtpServer`
- `Email__Username`
- `Email__Password`
- etc.

## Building and Running

### Build the project

```bash
dotnet build
```

### Run the application

```bash
dotnet run
```

### Publish for distribution

```bash
dotnet publish -c Release -o ./publish
```

## Gmail Setup

If using Gmail, you'll need to:

1. Enable 2-Step Verification
2. Generate an App Password:
   - Go to Google Account > Security > 2-Step Verification > App passwords
   - Generate a password for "Mail"
   - Use this app password in the configuration

## Example Usage

```bash
# Set environment variables
$env:SonarQube__Token="your-token"
$env:Email__Username="your-email@gmail.com"
$env:Email__Password="your-app-password"

# Run the application
dotnet run
```

## Output

The application will:

1. Fetch issues from SonarQube
2. Display them in the console grouped by severity
3. Send an email notification (if email is configured) with a formatted HTML table

## License

This project is provided as-is for use in your projects.

