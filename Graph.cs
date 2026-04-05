using System;
using System.ComponentModel.DataAnnotations;

namespace Graph
{
    internal class Graph
    {
        private List<Vertex> _vertexes = new List<Vertex>();
        private List<Edge> _edges = new List<Edge>();

        public int EdgesCount => _edges.Count;
        public int VertexesCount => _vertexes.Count;

        public int[,] GetMatrix()
        {
            var matrix = new int[_vertexes.Count, _vertexes.Count];

            foreach (var edge in _edges)
            {
                var row = edge.From.Number - 1;
                var column = edge.To.Number - 1;

                matrix[row, column] = edge.Weight;
            }

            return matrix;
        }

        public void AddEdge(Vertex from, Vertex to, int weight = 1)
        {
            Edge edge = new Edge(from, to, weight);
            _edges.Add(edge);
        }

        public void AddVertex(Vertex vertex)
        {
            _vertexes.Add(vertex);
        }

        public int GetVertexNumberByIndex(int index) => _vertexes[index].Number;

        public List<Vertex> GetConnectedVertities(Vertex vertex)
        {
            var result = new List<Vertex>();

            foreach (var edge in _edges)
            {
                if (edge.From == vertex)
                {
                    result.Add(edge.To);
                }
            }

            return result;
        }

        public List<Vertex> WaveSearch(Vertex start, Vertex finish)
        {
            var boolResult = false;
            Queue<Vertex> vertities = new Queue<Vertex>();
            Dictionary<Vertex, Vertex> path = new Dictionary<Vertex, Vertex>();
            HashSet<Vertex> visistedVertitites = new HashSet<Vertex>();

            vertities.Enqueue(start);

            while (vertities.Count > 0)
            {
                var vertex = vertities.Dequeue();

                if (vertex == finish)
                {
                    boolResult = true;
                    break;
                }

                var connectedVertities = GetConnectedVertities(vertex);

                if (connectedVertities.Count > 0)
                {
                    foreach (var nextVertex in connectedVertities)
                    {
                        if (!visistedVertitites.Contains(nextVertex))
                        {
                            vertities.Enqueue(nextVertex);
                            path.Add(nextVertex, vertex);
                            visistedVertitites.Add(nextVertex);
                        }
                    }
                }
            }

            List<Vertex> pathList = new List<Vertex>();

            if (boolResult == false)
            {
                return pathList;
            }

            var current = finish;

            while(current != start)
            {
                pathList.Add(current);

                current = path[current];
            }

            pathList.Add(start);

            pathList.Reverse();

            return pathList;
        }

        public List<Vertex> DepthSearch(Vertex start, Vertex finish)
        {
            Stack<Vertex> vertities = new Stack<Vertex>();
            HashSet<Vertex> visitedVertities = new HashSet<Vertex>();
            Dictionary<Vertex, Vertex> path = new Dictionary<Vertex, Vertex>();
            bool isPathFound = false;

            vertities.Push(start);
            visitedVertities.Add(start);

            while (vertities.Count > 0) 
            {
                var vertex = vertities.Pop();

                if (vertex == finish)
                {
                    isPathFound = true;
                    break;
                }

                var connectedVertities = GetConnectedVertities(vertex);

                if (connectedVertities.Count > 0)
                {
                    foreach (var nextVertex in connectedVertities)
                    {
                        if (!visitedVertities.Contains(nextVertex))
                        {
                            visitedVertities.Add(nextVertex);
                            vertities.Push(nextVertex);
                            path.Add(nextVertex, vertex);
                        }
                    }
                }
            }

            List<Vertex> pathList = new List<Vertex>();

            if (isPathFound == false)
            {
                return pathList;
            }

            var current = finish;

            while (current != start)
            {
                pathList.Add(current);
                current = path[current];
            }

            pathList.Add(start);

            pathList.Reverse();

            return pathList;
        }
    }
}
