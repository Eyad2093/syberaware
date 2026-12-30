using IBT.Application.Features.Scenarios.DTOs;
using MediatR;

namespace IBT.Application.Features.Scenarios.Queries;

/// <summary>
/// Query that fetches a fresh, difficulty-balanced set of SyberAware scenarios.
/// Optional <see cref="Exclude"/> (previous session IDs) guarantees new questions on restart,
/// and <see cref="Recent"/> (earlier session IDs) helps cycle through all variants before repeating.
/// </summary>
public record GetScenariosQuery(string? Exclude = null, string? Recent = null) : IRequest<ScenariosDto>;

/// <summary>The Handler answers the Query. MediatR finds it automatically.</summary>
public class GetScenariosHandler : IRequestHandler<GetScenariosQuery, ScenariosDto>
{
    public Task<ScenariosDto> Handle(GetScenariosQuery request, CancellationToken cancellationToken)
    {
        var excludeIds = ParseIds(request.Exclude);
        var recentIds = ParseIds(request.Recent);
        return Task.FromResult(ScenarioCatalog.GetDynamicSession(excludeIds, recentIds));
    }

    private static HashSet<string> ParseIds(string? csv)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(csv)) return set;

        foreach (var raw in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            set.Add(raw);

        return set;
    }
}
