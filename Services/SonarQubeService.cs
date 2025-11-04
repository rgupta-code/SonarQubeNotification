using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using SonarQubeNotification.Models;

namespace SonarQubeNotification.Services;

public class SonarQubeService
{
    private readonly HttpClient _httpClient;
    private readonly SonarQubeConfig _config;
    private readonly ILogger<SonarQubeService> _logger;

    public SonarQubeService(HttpClient httpClient, SonarQubeConfig config, ILogger<SonarQubeService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_config.BaseUrl);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", _config.Token);
    }

    public async Task<List<SonarQubeIssue>> GetIssuesAsync(List<string> severities, List<string> types, CancellationToken cancellationToken = default)
    {
        var allIssues = new List<SonarQubeIssue>();
        int page = 1;

        try
        {
            while (true)
            {
                var severityParam = string.Join(",", severities);
                var typesParam = string.Join(",", types);
                
                var url = $"/api/issues/search?projectKeys={_config.ProjectKey}&severities={severityParam}&types={typesParam}&statuses=OPEN,CONFIRMED,REOPENED&ps={_config.PageSize}&p={page}";
                
                _logger.LogInformation("Fetching issues from SonarQube: page {Page}", page);
                
                var response = await _httpClient.GetAsync(url, cancellationToken);
                response.EnsureSuccessStatusCode();

                var issuesResponse = await response.Content.ReadFromJsonAsync<SonarQubeIssuesResponse>(cancellationToken: cancellationToken);
                
                if (issuesResponse == null || issuesResponse.Issues.Count == 0)
                {
                    break;
                }

                allIssues.AddRange(issuesResponse.Issues);
                _logger.LogInformation("Retrieved {Count} issues from page {Page}", issuesResponse.Issues.Count, page);

                if (allIssues.Count >= issuesResponse.Total || issuesResponse.Issues.Count < _config.PageSize)
                {
                    break;
                }

                page++;
            }

            _logger.LogInformation("Total issues retrieved: {Count}", allIssues.Count);
            return allIssues;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching issues from SonarQube");
            throw;
        }
    }
}

