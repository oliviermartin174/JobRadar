using System.Text.Json;
using JobRadar.Api.Models;

namespace JobRadar.Api.Services;

public sealed class SerpApiGoogleJobsProvider(HttpClient httpClient, IConfiguration configuration) : IJobsProvider
{
    public async Task<JobSearchResult> SearchAsync(JobSearchRequest request, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["engine"] = "google_jobs",
            ["q"] = request.Query,
            ["location"] = request.Location,
            ["gl"] = request.Country,
            ["hl"] = request.Language,
            ["api_key"] = Environment.GetEnvironmentVariable("SERPAPI_API_KEY") ?? configuration["SerpApi:ApiKey"]
        };
        var query = string.Join("&", parameters.Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}"));
        using var response = await httpClient.GetAsync($"https://serpapi.com/search.json?{query}", cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var payload = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var jobs = payload.RootElement.TryGetProperty("jobs_results", out var results)
            ? results.EnumerateArray().Select(MapJob).ToArray()
            : [];
        return new JobSearchResult("SerpApi Google Jobs", false, DateTimeOffset.UtcNow, jobs);
    }

    private static JobListing MapJob(JsonElement job)
    {
        static string Read(JsonElement element, string property) => element.TryGetProperty(property, out var value) ? value.GetString() ?? "" : "";
        var description = Read(job, "description");
        var skills = new[] { ".NET", "C#", "Angular", "TypeScript", "Azure", "Docker", "Kubernetes", "Python", "IA" }
            .Where(skill => description.Contains(skill, StringComparison.OrdinalIgnoreCase)).ToArray();
        return new JobListing(Read(job, "title"), Read(job, "company_name"), Read(job, "location"), description, skills);
    }
}
