using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class DijkstraService
{
    public RouteResult FindShortestPath(CityGraph graph, string origin, string destination)
    {
        var vertices = graph.GetVertices();

        // Se origem ou destino não existem no grafo, não há rota possível.
        if (!vertices.Contains(origin) || !vertices.Contains(destination))
            return RouteNotFound();

        // Menor custo conhecido para chegar a cada ponto a partir da origem.
        var distances = new Dictionary<string, int> { [origin] = 0 };

        // De qual ponto chegamos a cada outro (usado para reconstruir o caminho no final).
        var previous = new Dictionary<string, string>();

        // Pontos cujo menor custo já foi finalizado.
        var settled = new HashSet<string>();

        // Fila de prioridade (min-heap): sempre devolve o ponto com menor custo acumulado.
        // É o coração do Dijkstra — substitui a busca linear pelo próximo nó por uma operação O(log n).
        var queue = new PriorityQueue<string, int>();
        queue.Enqueue(origin, 0);

        while (queue.TryDequeue(out var current, out var currentCost))
        {
            // Pode haver entradas obsoletas na fila (custo antigo); ignoramos as já finalizadas.
            if (!settled.Add(current))
                continue;

            // Chegamos ao destino com o menor custo possível: podemos parar.
            if (current == destination)
                break;

            foreach (var edge in graph.GetNeighbors(current))
            {
                if (settled.Contains(edge.To))
                    continue;

                var newCost = currentCost + edge.Cost;

                // Se encontramos um caminho mais barato até o vizinho, atualizamos e reenfileiramos.
                if (!distances.TryGetValue(edge.To, out var knownCost) || newCost < knownCost)
                {
                    distances[edge.To] = newCost;
                    previous[edge.To] = current;
                    queue.Enqueue(edge.To, newCost);
                }
            }
        }

        // Destino nunca foi alcançado: rota inexistente.
        if (!distances.TryGetValue(destination, out var totalCost))
            return RouteNotFound();

        return new RouteResult(BuildPath(previous, origin, destination), totalCost);
    }

    private static IReadOnlyList<string> BuildPath(
        IReadOnlyDictionary<string, string> previous,
        string origin,
        string destination)
    {
        // Reconstrói o caminho de trás para frente: do destino até a origem, seguindo os predecessores.
        var path = new List<string>();
        var node = destination;

        while (true)
        {
            path.Add(node);
            if (node == origin)
                break;

            node = previous[node];
        }

        path.Reverse();
        return path;
    }

    private static RouteResult RouteNotFound()
        => new(Array.Empty<string>(), int.MaxValue);
}
