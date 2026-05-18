namespace Lab3_2048
{
    internal class Program
    {
        static int[,] board = new int[4, 4];
        static int score = 0;
        static int bestScore = 0;
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            while (true)
            {
                score = 0;
                board = new int[4, 4];
                AddNewTile();
                AddNewTile();

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== 2048 ===");
                    Console.WriteLine("Рахунок: " + score + "   Кращий: " + bestScore);
                    Console.WriteLine();
                    PrintBoard();
                    Console.WriteLine("\nСтрілки - хід, ESC - вийти, N - нова гра");

                    if (IsGameOver())
                    {
                        Console.WriteLine("\nГРА ЗАКІНЧЕНА!");
                        if (score > bestScore) bestScore = score;
                        break;
                    }

                    if (HasWon())
                        Console.WriteLine("ВИ ВИГРАЛИ! Продовжуйте гру!");

                    ConsoleKey key = Console.ReadKey(true).Key;
                    int merged = 0;

                    if (key == ConsoleKey.Escape) return;
                    else if (key == ConsoleKey.N) break;
                    else if (key == ConsoleKey.LeftArrow) merged = MoveLeft();
                    else if (key == ConsoleKey.RightArrow) merged = MoveRight();
                    else if (key == ConsoleKey.UpArrow) merged = MoveUp();
                    else if (key == ConsoleKey.DownArrow) merged = MoveDown();
                    else continue;

                    score += merged;
                    if (score > bestScore) bestScore = score;
                    AddNewTile();
                }

                Console.WriteLine("Нова гра? (Y/N)");
                if (Console.ReadKey(true).Key != ConsoleKey.Y) break;
            }
        }

        static void PrintBoard()
        {
            Console.WriteLine("+------+------+------+------+");
            for (int i = 0; i < 4; i++)
            {
                Console.Write("|");
                for (int j = 0; j < 4; j++)
                {
                    if (board[i, j] == 0)
                        Console.Write("      |");
                    else
                        Console.Write("{0,6}|", board[i, j]);
                }
                Console.WriteLine();
                Console.WriteLine("+------+------+------+------+");
            }
        }

        static void AddNewTile()
        {
            List<(int, int)> empty = new List<(int, int)>();
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    if (board[i, j] == 0)
                        empty.Add((i, j));

            if (empty.Count == 0) return;

            var (r, c) = empty[rnd.Next(empty.Count)];
            board[r, c] = rnd.Next(10) == 0 ? 4 : 2;
        }

        static int MoveLeft()
        {
            int merged = 0;
            for (int i = 0; i < 4; i++)
            {
                int[] row = new int[4];
                for (int j = 0; j < 4; j++) row[j] = board[i, j];
                merged += SlideLeft(row);
                for (int j = 0; j < 4; j++) board[i, j] = row[j];
            }
            return merged;
        }

        static int MoveRight()
        {
            int merged = 0;
            for (int i = 0; i < 4; i++)
            {
                int[] row = new int[4];
                for (int j = 0; j < 4; j++) row[j] = board[i, 3 - j];
                merged += SlideLeft(row);
                for (int j = 0; j < 4; j++) board[i, 3 - j] = row[j];
            }
            return merged;
        }

        static int MoveUp()
        {
            int merged = 0;
            for (int j = 0; j < 4; j++)
            {
                int[] col = new int[4];
                for (int i = 0; i < 4; i++) col[i] = board[i, j];
                merged += SlideLeft(col);
                for (int i = 0; i < 4; i++) board[i, j] = col[i];
            }
            return merged;
        }

        static int MoveDown()
        {
            int merged = 0;
            for (int j = 0; j < 4; j++)
            {
                int[] col = new int[4];
                for (int i = 0; i < 4; i++) col[i] = board[3 - i, j];
                merged += SlideLeft(col);
                for (int i = 0; i < 4; i++) board[3 - i, j] = col[i];
            }
            return merged;
        }

        static int SlideLeft(int[] line)
        {
            int merged = 0;
            // Зсув всіх елементів вліво (прибираємо нулі)
            int[] temp = new int[4];
            int pos = 0;
            for (int i = 0; i < 4; i++)
                if (line[i] != 0) temp[pos++] = line[i];

            // Злиття однакових сусідніх елементів
            for (int i = 0; i < 3; i++)
            {
                if (temp[i] != 0 && temp[i] == temp[i + 1])
                {
                    temp[i] *= 2;
                    merged += temp[i];
                    temp[i + 1] = 0;
                }
            }

            // Знову зсув вліво після злиття
            pos = 0;
            int[] result = new int[4];
            for (int i = 0; i < 4; i++)
                if (temp[i] != 0) result[pos++] = temp[i];

            for (int i = 0; i < 4; i++) line[i] = result[i];
            return merged;
        }

        static bool IsGameOver()
        {
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                {
                    if (board[i, j] == 0) return false;
                    if (j < 3 && board[i, j] == board[i, j + 1]) return false;
                    if (i < 3 && board[i, j] == board[i + 1, j]) return false;
                }
            return true;
        }

        static bool HasWon()
        {
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    if (board[i, j] == 2048) return true;
            return false;
        }
    }
}