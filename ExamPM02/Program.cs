namespace ExamPM02
{
    internal class Program
    {
        private static int n;

        static void Main()
        {
            Console.WriteLine("Поиск кратчайшего маршрута");
            n = ReadPositiveNumber("Количество точек: ");
            int[] points = new int[n];
            for (int i = 0; i < n; i++)
            {
                while (true)
                {
                    int point = ReadPositiveNumber("Номер точки: ");
                    bool exists = false;
                    for (int j = 0; j < i; j++)
                    {
                        if (points[j] == point)
                            exists = true;
                    }
                    if (!exists)
                    {
                        points[i] = point;
                        break;
                    }
                    Console.WriteLine("Такая точка уже есть.");
                }
            }
            double[,] map = new double[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    map[i, j] = double.PositiveInfinity;
                map[i, i] = 0;
            }
            int roadCount = ReadZeroOrPositiveNumber("Количество дорог: ");
            for (int i = 0; i < roadCount; i++)
            {
                Console.WriteLine("Дорога " + (i + 1));
                int point1 = ReadPositiveNumber("Первая точка: ");
                int point2 = ReadPositiveNumber("Вторая точка: ");
                double length;
                while (true)
                {
                    Console.Write("Длина дороги: ");
                    if (double.TryParse(Console.ReadLine(), out length) && length >= 0)
                        break;
                    Console.WriteLine("Введите неотрицательное число.");
                }
                int index1 = FindIndex(points, point1);
                int index2 = FindIndex(points, point2);
                if (index1 == -1 || index2 == -1 || index1 == index2)
                {
                    Console.WriteLine("Неверно введены точки. Введите дорогу ещё раз.");
                    i--;
                }
                else
                {
                    if (length < map[index1, index2])
                    {
                        map[index1, index2] = length;
                        map[index2, index1] = length;
                    }
                }
            }
            using (StreamWriter writer = new StreamWriter("map.txt"))
            {
                writer.WriteLine(n);
                for (int i = 0; i < n; i++)
                    writer.WriteLine(points[i]);
                int actualRoadCount = 0;
                for (int i = 0; i < n; i++)
                    for (int j = i + 1; j < n; j++)
                        if (!double.IsPositiveInfinity(map[i, j]))
                            actualRoadCount++;
                writer.WriteLine(actualRoadCount);
                for (int i = 0; i < n; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (!double.IsPositiveInfinity(map[i, j]))
                            writer.WriteLine(points[i] + " " + points[j] + " " + map[i, j]);
                    }
                }
            }
            Console.WriteLine("Карта сохранена в map.txt");
            double[,] distances = Floyd(map);
            while (true)
            {
                int first = ReadZeroOrPositiveNumber("Первая точка (0 — выход): ");
                if (first == 0)
                    break;
                int second = ReadPositiveNumber("Вторая точка: ");
                int third = ReadPositiveNumber("Третья точка: ");
                int firstIndex = FindIndex(points, first);
                int secondIndex = FindIndex(points, second);
                int thirdIndex = FindIndex(points, third);
                if (firstIndex == -1 || secondIndex == -1 || thirdIndex == -1)
                {
                    Console.WriteLine("Такой точки нет на карте.");
                    continue;
                }
                List<int> path1 = FindPath(firstIndex, secondIndex, map, distances);
                List<int> path2 = FindPath(secondIndex, thirdIndex, map, distances);

                if (path1 == null || path2 == null)
                {
                    Console.WriteLine("Маршрут не найден.");
                    continue;
                }
                List<int> route = new List<int>();
                for (int i = 0; i < path1.Count; i++)
                    route.Add(points[path1[i]]);
                for (int i = 1; i < path2.Count; i++)
                    route.Add(points[path2[i]]);
                double totalLength =
                    distances[firstIndex, secondIndex] +
                    distances[secondIndex, thirdIndex];
                Console.Write("Маршрут: ");
                for (int i = 0; i < route.Count; i++)
                {
                    Console.Write(route[i]);

                    if (i < route.Count - 1)
                        Console.Write(" -> ");
                }
                Console.WriteLine();
                Console.WriteLine("Длина маршрута: " + totalLength);
            }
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
