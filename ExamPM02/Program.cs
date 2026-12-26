namespace ExamPM02
{
    internal class Program
    {
        private static int n;

        static void Main()
        {

        }
        private static double[,] Floyd(double[,] a)
        {
            double[,] d = (double[,])a.Clone();
            for (int k = 0; k < n; k++)
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (d[i, k] + d[k, j] < d[i, j])
                            d[i, j] = d[i, k] + d[k, j];
            return d;
        }

        private static List<int> FindPath(int start, int end, double[,] map, double[,] distances)
        {
            if (double.IsPositiveInfinity(distances[start, end]))
                return null;
            List<int> path = new List<int>();
            bool[] visited = new bool[n];
            int current = start;
            path.Add(current);
            visited[current] = true;
            while (current != end)
            {
                int next = -1;
                for (int i = 0; i < n; i++)
                {
                    if (!visited[i] &&
                        !double.IsPositiveInfinity(map[current, i]) &&
                        !double.IsPositiveInfinity(distances[i, end]) &&
                        NearlyEqual(map[current, i] + distances[i, end], distances[current, end]))
                    {
                        next = i;
                        break;
                    }
                }
                if (next == -1)
                    return null;
                current = next;
                path.Add(current);
                visited[current] = true;
            }
            return path;
        }

        private static bool NearlyEqual(double a, double b)
        {
            return Math.Abs(a - b) <= 1e-9 * Math.Max(1, Math.Max(Math.Abs(a), Math.Abs(b)));
        }

        private static int FindIndex(int[] points, int point)
        {
            for (int i = 0; i < points.Length; i++)
            {
                if (points[i] == point)
                    return i;
            }
            return -1;
        }

        private static int ReadPositiveNumber(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out number) && number > 0)
                    return number;
                Console.WriteLine("Введите положительное целое число.");
            }
        }

        private static int ReadZeroOrPositiveNumber(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out number) && number >= 0)
                    return number;
                Console.WriteLine("Введите целое число не меньше нуля.");
            }
        }
    }
}
