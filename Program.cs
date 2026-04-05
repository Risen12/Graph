using System.ComponentModel.DataAnnotations;

namespace Graph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Graph graph = new Graph();


            var v1 = new Vertex(1);
            var v2 = new Vertex(2);
            var v3 = new Vertex(3);
            var v4 = new Vertex(4);
            var v5 = new Vertex(5);
            var v6 = new Vertex(6);
            var v7 = new Vertex(7);

            graph.AddVertex(v1);
            graph.AddVertex(v2);
            graph.AddVertex(v3);
            graph.AddVertex(v4);
            graph.AddVertex(v5);
            graph.AddVertex(v6);
            graph.AddVertex(v7);

            graph.AddEdge(v1, v2);
            graph.AddEdge(v2, v1);
            graph.AddEdge(v1, v3);
            graph.AddEdge(v3, v1);
            graph.AddEdge(v3, v4);
            graph.AddEdge(v4, v3);
            graph.AddEdge(v2, v5);
            graph.AddEdge(v5, v2);
            graph.AddEdge(v2, v6);
            graph.AddEdge(v6, v2);
            graph.AddEdge(v5, v6);
            graph.AddEdge(v6, v5);

            var matrix = graph.GetMatrix();

            Console.Write("    ");

            for (int i = 0; i < graph.VertexesCount; i++)
            {
                int vertexNumber = graph.GetVertexNumberByIndex(i);
                Console.Write(vertexNumber + " | ");
            }

            Console.WriteLine();

            for (int i = 0; i < graph.VertexesCount; i++)
            {
                Console.Write(graph.GetVertexNumberByIndex(i) + " | ");

                for (int j = 0; j < graph.VertexesCount; j++)
                {
                    Console.Write(matrix[i,j] + " | ");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            //var result = graph.WaveSearch(v6, v3);
            var result = graph.DepthSearch(v4, v1);

            Console.WriteLine("Путь:");

            foreach (var vertex in result)
            {
                Console.Write($"{vertex} ");
            }

            Console.ReadLine();
        }
    }
}
