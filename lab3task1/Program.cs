namespace lab3task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Оберіть спосіб введення:");
            Console.WriteLine("1 - З клавіатури");
            Console.WriteLine("2 - Випадкові числа");
            int choice = Convert.ToInt32(Console.ReadLine());

            int[] arr;

            switch (choice)
            {
                case 1:
                    arr = InputFromKeyboard();
                    break;
                case 2:
                    arr = InputFromRandom();
                    break;
                default:
                    Console.WriteLine("Невірний вибір, використовую рандом");
                    arr = InputFromRandom();
                    break;
            }

            PrintArray("Масив:", arr);

            Console.WriteLine("Додатніх: " + CountPositive(arr));
            Console.WriteLine("Від'ємних: " + CountNegative(arr));
            Console.WriteLine("Середнє: " + Average(arr));

            Console.Write("Скільки останніх елементів відсортувати (k)? ");
            int k = Convert.ToInt32(Console.ReadLine());
            SortLastK(arr, k);

            PrintArray("Після сортування:", arr);
        }

        static int[] InputFromKeyboard()
        {
            Console.Write("Введіть розмір масиву: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("arr[" + i + "] = ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            return arr;
        }

        static int[] InputFromRandom()
        {
            Console.Write("Введіть розмір масиву: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
                arr[i] = rnd.Next(-50, 51);
            return arr;
        }

        static void PrintArray(string label, int[] arr)
        {
            Console.Write(label + " ");
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine();
        }

        static int CountPositive(int[] arr)
        {
            int count = 0;
            foreach (int x in arr)
                if (x > 0) count++;
            return count;
        }

        static int CountNegative(int[] arr)
        {
            int count = 0;
            foreach (int x in arr)
                if (x < 0) count++;
            return count;
        }

        static double Average(int[] arr)
        {
            double sum = 0;
            foreach (int x in arr)
                sum += x;
            return sum / arr.Length;
        }

        static void SortLastK(int[] arr, int k)
        {
            Array.Sort(arr, arr.Length - k, k);
        }
    }
}