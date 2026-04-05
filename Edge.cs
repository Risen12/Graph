using System;

namespace Graph
{
    internal class Edge
    {
        private Vertex _from;
        private Vertex _to;
        private bool _oriented;
        private int _weight;

        public Edge(Vertex from, Vertex to, int weight = 1)
        { 
            _from = from;
            _to = to;
            _weight = weight;
        }

        public Vertex From => _from;
        public Vertex To => _to;
        public bool Oriented => _oriented;
        public int Weight => _weight;

        public void SetVertexFrom(Vertex vertex)
        {
            _from = vertex;
        }

        public void SetVertexTo(Vertex vertex) 
        {
            _to = vertex;
        }

        public override string ToString()
        {
            return $"{_from} {_to}";
        }
    }
}