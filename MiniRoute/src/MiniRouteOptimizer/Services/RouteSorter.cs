using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class RouteSorter
{
    public IEnumerable<RouteResult> SortByCostThenStops(IEnumerable<RouteResult> routes)
    {
        // Critério principal: menor custo total.
        // Critério de desempate: em caso de mesmo custo, prioriza a rota com menos paradas.
        return routes
            .OrderBy(route => route.TotalCost)
            .ThenBy(route => route.Stops)
            .ToList();
    }
}
