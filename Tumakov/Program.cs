namespace Tumakov
{
    class Program
    {
        //Метод для упр.6.1

        /// <summary> Считает гласные и согласные буквы в массиве </summary>
        /// <param name="letters">массив букв</param>
        /// <param name="vowelCnt">количество гласных</param>
        /// <param name="consonantCnt"></param>
        static void CountVowelsAndConsonants(char[] letters, out int vowelCnt, out int consonantCnt)
        {
            vowelCnt = 0;
            consonantCnt = 0;
            string vowels = "аеёиоуыэюя";
            string consonants = "бвгджзйклмнпрстфхцчшщ";
            foreach (char letter in letters)
            {
                char l = char.ToLower(letter);
                if (vowels.Contains(l))
                {
                    vowelCnt++;
                }
                else if (consonants.Contains(l))
                {
                    consonantCnt++;
                }
            }
        }

        //Методы для упр.6.2

        /// <summary> Выводит матрицу на экран </summary>
        /// <param name="matrix">матрица</param>
        static void DisplayMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j]}\t");
                }
                Console.WriteLine();
            }
        }

        /// <summary> Перемножает две матрицы </summary>
        /// <param name="matrixA">матрица А</param>
        /// <param name="matrixB">матрица В</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        static int[,] MultiplyMatrices(int[,] matrixA, int[,] matrixB)
        {
            int rowsA = matrixA.GetLength(0);
            int colsA = matrixA.GetLength(1);
            int rowsB = matrixB.GetLength(0);
            int colsB = matrixB.GetLength(1);
            if (colsA != rowsB)
            {
                throw new InvalidOperationException("Невозможно перемножить матрицы: количество столбцов матрицы А не равно количеству строк матрицы В!");
            }
            int[,] matrixC = new int[rowsA, colsB];
            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    for (int k = 0; k < colsA; k++)
                    {
                        matrixC[i, j] += matrixA[i, k] * matrixB[k, j];
                    }
                }
            }
            return matrixC;
        }

        //Методы для упр.6.3

        /// <summary> Генерирует массив случайных температур от -25 до 30 градуса </summary>
        /// <returns></returns>
        static int[,] GenerateTemperatures()
        {
            Random random = new Random();
            int[,] temperature = new int[12, 30];

            for (int month = 0; month < temperature.GetLength(0); month++)
            {
                for (int day = 0; day < temperature.GetLength(1); day++)
                {
                    temperature[month, day] = random.Next(-25, 31);
                }
            }
            return temperature;
        }

        /// <summary> Вычисляет среднее значение температуры в месяце </summary>
        /// <param name="temperature">массив температур</param>
        /// <returns></returns>
        static double[] MonthlyAverages(int[,] temperature)
        {
            double[] averages = new double[temperature.GetLength(0)];
            for (int month = 0; month < temperature.GetLength(0); month++)
            {
                int monthSum = 0;
                for (int day = 0; day < temperature.GetLength(1); day++)
                {
                    monthSum += temperature[month, day];
                }
                averages[month] = Math.Round(monthSum / 30.0, 2);
            }
            return averages;
        }

        /// <summary> Выводит среднее значение температур по месяцам </summary>
        /// <param name="averages">массив средних температур</param>
        static void DisplayMonthlyAverages(double[] averages)
        {
            Console.WriteLine("Средние температуры по месяцам:");
            for (int i = 0; i < averages.Length; i++)
            {
                Console.WriteLine($"Месяц {i + 1}: {averages[i]}°C");
            }
        }

        /// <summary> Выводит отсортированное среднее значение температур </summary>
        /// <param name="averages">массив средних температур</param>
        static void DisplaySortedAverages(double[] averages)
        {
            Array.Sort(averages);
            Console.WriteLine("\nСредние температуры по месяцам, отсортированные по возрастанию:");
            foreach (var avg in averages)
            {
                Console.WriteLine($"{avg}°C");
            }
        }

        //Метод для дз 6.1

        /// <summary> Считает гласные и согласные буквы в коллекции </summary>
        /// <param name="letters">коллекция букв</param>
        /// <param name="vowelCnt">количество гласных</param>
        /// <param name="consonantCnt">количество согласных</param>
        static void CountVowelsAndConsonantsInList(List<char> letters, out int vowelCnt, out int consonantCnt)
        {
            vowelCnt = 0;
            consonantCnt = 0;
            string vowels = "аеёиоуыэюя";
            string consonants = "бвгджзйклмнпрстфхцчшщ";
            foreach (char letter in letters)
            {
                char l = char.ToLower(letter);
                if (vowels.Contains(l))
                {
                    vowelCnt++;
                }
                else if (consonants.Contains(l))
                {
                    consonantCnt++;
                }
            }
        }

        //Методы для дз 6.2

        /// <summary> Выводит матрицу LinkedList на экран </summary>
        /// <param name="matrix">матрица</param>
        static void DisplayMatrixList(LinkedList<LinkedList<int>> matrix)
        {
            foreach (var row in matrix)
            {
                foreach (var value in row)
                {
                    Console.Write($"{value}\t");
                }
                Console.WriteLine();
            }
        }

        /// <summary> Перемножает матрицы LinkedList </summary>
        /// <param name="matrixF">первая матрица</param>
        /// <param name="matrixS">вторая матрица</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        static LinkedList<LinkedList<int>> MultiplyMatricesList(LinkedList<LinkedList<int>> matrixF, LinkedList<LinkedList<int>> matrixS)
        {
            int rowsF = matrixF.Count;
            int colsF = matrixF.First.Value.Count;
            int rowsS = matrixS.Count;
            int colsS = matrixS.First.Value.Count;
            if (colsF != rowsS)
            {
                throw new ArgumentException("Невозможно перемножить матрицы: количество столбцов первой матрицы не равно количеству строк второй матрицы!");
            }
            LinkedList<LinkedList<int>> matrixT = new LinkedList<LinkedList<int>>();
            var rowF = matrixF.First;
            for (int i = 0; i < rowsF; i++)
            {
                LinkedList<int> newRow = new LinkedList<int>();
                var rowFVal = new List<int>(rowF.Value);
                for (int j = 0; j < colsS; j++)
                {
                    int sum = 0;
                    var rowSNode = matrixS.First;
                    for (int k = 0; k < rowsS; k++)
                    {
                        var rowSVal = new List<int>(rowSNode.Value);
                        sum += rowFVal[k] * rowSVal[j];
                        rowSNode = rowSNode.Next;
                    }
                    newRow.AddLast(sum);
                }
                matrixT.AddLast(newRow);
                rowF = rowF.Next;
            }
            return matrixT;

        }

        //Методы для дз 6.3

        /// <summary> Генерирует словарь со случайными температурами за год </summary>
        /// <returns></returns>
        static Dictionary<string, int[]> GenerateTemperaturesDict()
        {
            Random random = new Random();
            var temperatures = new Dictionary<string, int[]>();
            string[] months = {
                "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
                    };
            for (int i = 0; i < months.Length; i++)
            {
                int[] temperature = new int[30];
                for (int day = 0; day < temperature.Length; day++)
                {

                    temperature[day] = random.Next(-25, 31);
                }
                temperatures[months[i]] = temperature;
            }
            return temperatures;
        }

        // Вычисляет средние температуры по месяцам из словаря
        /// <summary> Вычисляет среднюю температуру по месяцам в словаре </summary>
        /// <param name="temperatures">словарь</param>
        /// <returns></returns>
        static Dictionary<string, double> MonthlyAveragesDict(Dictionary<string, int[]> temperatures)
        {
            var averages = new Dictionary<string, double>();
            foreach (var monthKey in temperatures)
            {
                averages[monthKey.Key] = Math.Round(monthKey.Value.Average(), 2);
            }
            return averages;
        }

        /// <summary> Выводит словарь средних значений температур </summary>
        /// <param name="temperatures">словарь</param>
        /// <param name="text">соообщение перед выводом словаря</param>
        static void PrintTemperatureDictionary(Dictionary<string, double> temperatures, string text)
        {
            Console.WriteLine(text);
            foreach (var month in temperatures)
            {
                Console.WriteLine($"{month.Key}: {month.Value}°C");
            }
            Console.WriteLine();
        }


        static void Main(string[] args)
        {
            //Упр. 6.1
            Console.WriteLine("Упражнение 6.1");
            string fileName = "Exercise6.1.txt";
            string content = File.ReadAllText(fileName);
            char[] chars = content.ToCharArray();
            CountVowelsAndConsonants(chars, out int vowels, out int consonants);
            Console.WriteLine($"Гласных букв в файле: {vowels} \nСогласных букв в файле: {consonants}");

            //Упр. 6.2
            Console.WriteLine("\nУпражнение 6.2");
            int[,] matrixA = {
            {1, 2, 3},
            {4, 5, 6}
            };
            int[,] matrixB = {
            {7, 8},
            {9, 10},
            {11, 12}
            };
            Console.WriteLine("Матрица А 2х3:");
            DisplayMatrix(matrixA);
            Console.WriteLine($"\nМатрица В 3х2:");
            DisplayMatrix(matrixB);
            int[,] matrixC = MultiplyMatrices(matrixA, matrixB);
            Console.WriteLine($"\nРезультат перемножения матриц: ");
            DisplayMatrix(matrixC);

            //Упр. 6.3
            Console.WriteLine("\nУпражнение 6.3");
            int[,] temperature = GenerateTemperatures();
            double[] monthlyAver = MonthlyAverages(temperature);
            DisplayMonthlyAverages(monthlyAver);
            DisplaySortedAverages(monthlyAver);

            //Дз 6.1
            Console.WriteLine("\nДомашнее задание 6.1");
            string filesName = "Exercise6.1.txt";
            string contents = File.ReadAllText(filesName);
            List<char> let = new List<char>(content);
            CountVowelsAndConsonantsInList(let, out int vow, out int cons);
            Console.WriteLine($"Гласных букв в файле: {vow} \nСогласных букв в файле: {cons}");

            //Дз 6.2
            Console.WriteLine("\nДомашнее задание 6.2");
            LinkedList<LinkedList<int>> matrixF = new LinkedList<LinkedList<int>>();
            matrixF.AddLast(new LinkedList<int>(new int[] { 1, 2, 3 }));
            matrixF.AddLast(new LinkedList<int>(new int[] { 4, 5, 6 }));
            LinkedList<LinkedList<int>> matrixS = new LinkedList<LinkedList<int>>();
            matrixS.AddLast(new LinkedList<int>(new int[] { 7, 8 }));
            matrixS.AddLast(new LinkedList<int>(new int[] { 9, 10 }));
            matrixS.AddLast(new LinkedList<int>(new int[] { 11, 12 }));
            Console.WriteLine("Первая матрица LinkedList 2х3:");
            DisplayMatrixList(matrixF);
            Console.WriteLine("\nВторая матрица LinkedList 3х2:");
            DisplayMatrixList(matrixS);
            var matrixT = MultiplyMatricesList(matrixF, matrixS);
            Console.WriteLine("\nРезультат умножения матриц LinkedList:");
            DisplayMatrixList(matrixT);

            //Дз 6.3
            Console.WriteLine("\nДомашнее задание 6.3");
            Dictionary<string, int[]> yearTemperatures = GenerateTemperaturesDict();
            Dictionary<string, double> monthlyAverages = MonthlyAveragesDict(yearTemperatures);
            PrintTemperatureDictionary(monthlyAverages, "Средние температуры по порядку месяцев:");
            var monthAverSort = monthlyAverages.OrderBy(kvp => kvp.Value).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            PrintTemperatureDictionary(monthAverSort, "Средние температуры по возрастанию:");
        }
    }
}