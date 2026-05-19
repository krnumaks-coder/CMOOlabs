namespace lab3task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть кількість рядків: ");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введіть кількість стовпців: ");
            int g = Convert.ToInt32(Console.ReadLine());

            int[,] A = CreateMatrix(m, g);
            int[,] B = CreateMatrix(m, g);
            int[,] C = SubtractMatrices(A, B, m, g);

            Console.WriteLine("Матриця A:");
            PrintMatrix(A, m, g);
            Console.WriteLine("Матриця B:");
            PrintMatrix(B, m, g);
            Console.WriteLine("Матриця C = A - B:");
            PrintMatrix(C, m, g);

            int row = -1;
            while (row < 0 || row >= m)
            {
                Console.Write("Який рядок відсортувати (0-" + (m - 1) + ")? ");
                row = Convert.ToInt32(Console.ReadLine());
                if (row < 0 || row >= m)
                    Console.WriteLine("Невірний номер рядка! Введіть від 0 до " + (m - 1));
            }
            SortRow(B, row, g);

            Console.WriteLine("Матриця B після сортування рядка " + row + ":");
            PrintMatrix(B, m, g);
        }

        static int[,] CreateMatrix(int m, int g)
        {
            Console.WriteLine("Оберіть спосіб введення матриці:");
            Console.WriteLine("1 - З клавіатури");
            Console.WriteLine("2 - Випадкові числа");
            int choice = Convert.ToInt32(Console.ReadLine());

            int[,] matrix = new int[m, g];

            switch (choice)
            {
                case 1:
                    for (int i = 0; i < m; i++)
                        for (int j = 0; j < g; j++)
                        {
                            Console.Write("[" + i + "][" + j + "] = ");
                            matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                        }
                    break;
                case 2:
                    Random rnd = new Random();
                    for (int i = 0; i < m; i++)
                        for (int j = 0; j < g; j++)
                            matrix[i, j] = rnd.Next(-10, 11);
                    break;
                default:
                    Console.WriteLine("Невірний вибір, використовую рандом");
                    Random rnd2 = new Random();
                    for (int i = 0; i < m; i++)
                        for (int j = 0; j < g; j++)
                            matrix[i, j] = rnd2.Next(-10, 11);
                    break;
            }
            return matrix;
        }

        static int[,] SubtractMatrices(int[,] A, int[,] B, int m, int g)
        {
            int[,] C = new int[m, g];
            for (int i = 0; i < m; i++)
                for (int j = 0; j < g; j++)
                    C[i, j] = A[i, j] - B[i, j];
            return C;
        }

        static void PrintMatrix(int[,] matrix, int m, int g)
        {
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < g; j++)
                    Console.Write("{0,5}", matrix[i, j]);
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static void SortRow(int[,] matrix, int row, int g)
        {
            int[] temp = new int[g];
            for (int j = 0; j < g; j++)
                temp[j] = matrix[row, j];
            Array.Sort(temp);
            for (int j = 0; j < g; j++)
                matrix[row, j] = temp[j];
        }
    }
}