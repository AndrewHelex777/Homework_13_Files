namespace Homework_13_Files
{
    internal class Task1
    {
        static bool IsPrime(int n)
        {
            if (n < 2)
            {
                return false;
            }
            for (int i = 2; i <= n / i; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static bool IsFibonacci(int n)
        {
            if (n < 0)
            {
                return false;
            }
            int a = 0;
            int b = 1;
            if (n == 0 || n == 1)
            {
                return true;
            }
            while (b < n)
            {
                int t = a + b;
                a = b;
                b = t;
            }
            return b == n;
        }
        static void Main(string[] args)
        {
            Random r = new Random();
            int[] arr = new int[100];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = r.Next(1, 101);
            }
            bool run = true;
            while (run)
            {
                Console.Write("1 - Print all nums\n2 - Save prime numbers to prime.txt\n3 - Save fibonacci numbers to fibonacci.txt\n4 - Exit\n: ");
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        for (int i = 0; i < arr.Length; i++)
                        {
                            Console.Write($"{arr[i]} ");
                        }
                        Console.WriteLine();
                        break;
                    case 2:
                        int countP = 0;
                        using (StreamWriter sw = new StreamWriter("prime.txt"))
                        {
                            for (int i = 0; i < arr.Length; i++)
                            {
                                if (IsPrime(arr[i]))
                                {
                                    countP++;
                                    sw.WriteLine(arr[i]);
                                }
                            }
                        }
                        Console.WriteLine($"Found and saved {countP} prime numbers to prime.txt.");
                        break;
                    case 3:
                        int countF = 0;
                        using (StreamWriter sw = new StreamWriter("fibonacci.txt"))
                        {
                            for (int i = 0; i < arr.Length; i++)
                            {
                                if (IsFibonacci(arr[i]))
                                {
                                    countF++;
                                    sw.WriteLine(arr[i]);
                                }
                            }
                        }
                        Console.WriteLine($"Found and saved {countF} fibonacci numbers to fibonacci.txt.");
                        break;
                    case 4:
                        run = false;
                        break;
                    default:
                        Console.WriteLine("Wrong choice.");
                        break;
                }
            }
        }
    }
}
