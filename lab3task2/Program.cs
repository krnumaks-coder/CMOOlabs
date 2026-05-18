namespace lab3task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m = 3, g = 3;
            int[,] A = new int[m, g];
            int[,] B = new int[m, g];
            int[,] C = new int[m, g];
            Random rnd = new Random();

            for (int i = 0; i < m; i++)
                for (int j = 0; j < g; j++)
                {
                    A[i, j] = rnd.Next(-10, 11);
                    B[i, j] = rnd.Next(-10, 11);
                    C[i, j] = A[i, j] - B[i, j];
                }

            Console.WriteLine("Матриця A:");
            PrintMatrix(A, m, g);
            Console.WriteLine("Матриця B:");
            PrintMatrix(B, m, g);
            Console.WriteLine("Матриця C = A - B:");
            PrintMatrix(C, m, g);

            Console.Write("Який рядок відсортувати (0-" + (m - 1) + ")? ");
            int row = Convert.ToInt32(Console.ReadLine());

            int[] temp = new int[g];
            for (int j = 0; j < g; j++)
                temp[j] = B[row, j];
            Array.Sort(temp);
            for (int j = 0; j < g; j++)
                B[row, j] = temp[j];

            Console.WriteLine("Матриця B після сортування рядка " + row + ":");
            PrintMatrix(B, m, g);
        }

        static void PrintMatrix(int[,] matrix, int rows, int cols)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write("{0,5}", matrix[i, j]);
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}