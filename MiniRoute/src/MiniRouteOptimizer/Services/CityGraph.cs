using MiniRouteOptimizer.Models;

namespace MiniRouteOptimizer.Services;

public sealed class CityGraph
{
    // Lista de adjacência: para cada ponto guardamos as conexões (arestas) que saem dele.
    // É a estrutura clássica para grafos esparsos e dá acesso O(1) aos vizinhos de um ponto,
    // que é exatamente o que o Dijkstra precisa ao expandir cada nó.
    private readonly Dictionary<string, List<Edge>> _adjacency = new();

    public void AddConnection(string from, string to, int cost)
    {
        if (string.IsNullOrWhiteSpace(from))
            throw new ArgumentException("A origem da conexão é obrigatória.", nameof(from));

        if (string.IsNullOrWhiteSpace(to))
            throw new ArgumentException("O destino da conexão é obrigatório.", nameof(to));

        // Dijkstra pressupõe custos não negativos; rejeitamos custos negativos por segurança.
        if (cost < 0)
            throw new ArgumentOutOfRangeException(nameof(cost), "O custo de uma conexão não pode ser negativo.");

        // Garante que ambos os pontos existam no grafo, mesmo que o destino ainda não tenha saídas.
        EnsureVertex(from);
        EnsureVertex(to);

        // Conexão direcionada: vai de "from" para "to".
        _adjacency[from].Add(new Edge(from, to, cost));
    }

    public IReadOnlyCollection<string> GetVertices()
    {
        // Todos os pontos cadastrados (origens e destinos).
        return _adjacency.Keys.ToList();
    }

    public IReadOnlyCollection<Edge> GetEdges()
    {
        // Todas as conexões cadastradas, de todos os pontos.
        return _adjacency.Values.SelectMany(edges => edges).ToList();
    }

    public IReadOnlyCollection<Edge> GetNeighbors(string vertex)
    {
        // Conexões que saem do ponto informado. Se o ponto não existe, devolve coleção vazia.
        return _adjacency.TryGetValue(vertex, out var edges)
            ? edges.ToList()
            : Array.Empty<Edge>();
    }

    private void EnsureVertex(string vertex)
    {
        if (!_adjacency.ContainsKey(vertex))
            _adjacency[vertex] = new List<Edge>();
    }
}
