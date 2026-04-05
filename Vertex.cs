using System;

namespace Graph
{
    internal class Vertex
    {
        private int _number;

        public Vertex(int number = 0)
        {
            _number = number;
        }

        public int Number => _number;

        public override string ToString()
        {
            return _number.ToString();
        }
    }
}
