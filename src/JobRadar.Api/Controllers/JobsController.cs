using JobRadar.Api.Models;
using JobRadar.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace JobRadar.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobsController(IJobsProvider jobsProvider) : ControllerBase
{
    [HttpPost("search")]
    public Task<JobSearchResult> Search([FromBody] JobSearchRequest request, CancellationToken cancellationToken) =>
        jobsProvider.SearchAsync(request, cancellationToken);

    [HttpPost("trends")]
    public async Task<TrendReport> Trends([FromBody] JobSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await jobsProvider.SearchAsync(request, cancellationToken);
        var trends = result.Jobs.SelectMany(job => job.Skills)
            .GroupBy(skill => skill, StringComparer.OrdinalIgnoreCase)
            .Select(group => new SkillTrend(group.Key, group.Count()))
            .OrderByDescending(trend => trend.Mentions)
            .ThenBy(trend => trend.Skill)
            .ToArray();
        return new TrendReport(trends, result.Jobs.Count);
    }
}
