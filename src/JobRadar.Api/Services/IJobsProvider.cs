using JobRadar.Api.Models;

namespace JobRadar.Api.Services;

public interface IJobsProvider
{
    Task<JobSearchResult> SearchAsync(JobSearchRequest request, CancellationToken cancellationToken);
}
