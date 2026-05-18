namespace lab3task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 10;
            int[] arr = new int[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
                arr[i] = rnd.Next(-50, 51);

            Console.Write("Масив: ");
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine();

            int pos = 0, neg = 0;
            double sum = 0;

            foreach (int x in arr)
            {
                if (x > 0) pos++;
                else if (x < 0) neg++;
                sum += x;
            }

            Console.WriteLine("Додатніх: " + pos);
            Console.WriteLine("Від'ємних: " + neg);
            Console.WriteLine("Середнє: " + sum / n);

            int k = 6;
            Array.Sort(arr, n - k, k);

            Console.Write("Після сортування: ");
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine();
        }
    }
}