namespace File
{
    class Program
    {
        static List<string> shortestPath = null;
        static void DFS(Dictionary<string, List<string>> graph, string step, string target,
                HashSet<string> visited, List<string> currentPath)
        {
            if (step == target)
            {
                if (shortestPath == null || currentPath.Count < shortestPath.Count)
                {
                    shortestPath = new List<string>(currentPath);
                }
                return;
            }
            foreach (var neighbor in graph[step])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    currentPath.Add(neighbor);
                    DFS(graph, neighbor, target, visited, currentPath);
                    currentPath.RemoveAt(currentPath.Count - 1);
                    visited.Remove(neighbor);
                }
            }
        }

        static void Main()
        {
            //№2
            Console.WriteLine("№2");
            string fileName = "Students.txt";

            //№4
            Console.WriteLine("\n№4");
            var graph = new Dictionary<string, List<string>>();
            graph["A"] = new List<string> { "B", "C" };
            graph["B"] = new List<string> { "A", "D", "F" };
            graph["C"] = new List<string> { "A", "D" };
            graph["D"] = new List<string> { "B", "C", "E" };
            graph["E"] = new List<string> { "D", "F" };
            graph["F"] = new List<string> { "B", "E" };
            string start = "A";
            string finish = "F";
            var visited = new HashSet<string>();
            var currentPath = new List<string>();
            visited.Add(start);
            currentPath.Add(start);
            DFS(graph, start, finish, visited, currentPath);
            if (shortestPath != null)
            {
                Console.WriteLine("Кратчайший путь:");
                Console.WriteLine(string.Join(" -> ", shortestPath));
                Console.WriteLine($"Длина пути: {shortestPath.Count - 1} шага");
            }
            else
            {
                Console.WriteLine("Путь не найден");
            }
        }
    }
}