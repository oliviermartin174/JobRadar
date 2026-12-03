namespace JobRadar.Api.Models;

public sealed record JobSearchRequest(string Query, string Location = "Paris, France", string Country = "fr", string Language = "fr");

public sealed record JobListing(
    string Title,
    string Company,
    string Location,
    string Description,
    IReadOnlyList<string> Skills,
    string? ApplyUrl = null);

public sealed record JobSearchResult(
    string Provider,
    bool IsDemo,
    DateTimeOffset RetrievedAt,
    IReadOnlyList<JobListing> Jobs);

public sealed record TrendReport(IReadOnlyList<SkillTrend> TopSkills, int JobsAnalysed);
public sealed record SkillTrend(string Skill, int Mentions);
