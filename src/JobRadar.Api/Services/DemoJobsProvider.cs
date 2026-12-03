using JobRadar.Api.Models;

namespace JobRadar.Api.Services;

public sealed class DemoJobsProvider : IJobsProvider
{
    private static readonly IReadOnlyList<JobListing> DemoJobs =
    [
        new("Développeur .NET / Angular", "Northstar Systems", "Paris, France", "Conception d'applications métier cloud et APIs.", [".NET", "C#", "Angular", "Azure", "SQL"]),
        new("Ingénieur logiciel full stack", "Atelier Digital", "Lyon, France", "Équipe produit, CI/CD et architecture distribuée.", ["TypeScript", "Angular", ".NET", "Docker", "Kubernetes"]),
        new("Backend .NET", "Signal Labs", "Remote, France", "Services performants orientés données et IA.", ["C#", ".NET", "PostgreSQL", "Azure", "IA"])
    ];

    public Task<JobSearchResult> SearchAsync(JobSearchRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(new JobSearchResult("Demo", true, DateTimeOffset.UtcNow, DemoJobs));
}
