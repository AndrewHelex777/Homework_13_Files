namespace Homework_13_Files
{
    internal class Task5
    {
        static void Main(string[] args)
        {
            int positiveCount = 0;
            int negativeCount = 0;
            int twoDigitCount = 0;
            int fiveDigitCount = 0;

            // 100000 int nums
            //Random r = new Random();
            //using (StreamWriter sw = new StreamWriter("input.txt", false))
            //{
            //    for (int i = 0; i < 100000; i++)
            //    {
            //        int num = r.Next(-100000, 100001);
            //        sw.WriteLine(num);
            //    }
            //}

            using (StreamReader sr = new StreamReader("input.txt"))
            using (StreamWriter swp = new StreamWriter("positive.txt"))
            using (StreamWriter swn = new StreamWriter("negative.txt"))
            using (StreamWriter swt = new StreamWriter("twoDigit.txt"))
            using (StreamWriter swf = new StreamWriter("fiveDigit.txt"))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    int n = int.Parse(line);
                    if (n > 0)
                    {
                        positiveCount++;
                        swp.WriteLine(n);
                    }
                    if (n < 0)
                    {
                        negativeCount++;
                        swn.WriteLine(n);
                    }
                    if (n >= 10 && n <= 99 || n <= -10 && n >= -99)
                    {
                        twoDigitCount++;
                        swt.WriteLine(n);
                    }
                    if (n >= 10000 && n <= 99999 || n <= -10000 && n >= -99999)
                    {
                        fiveDigitCount++;
                        swf.WriteLine(n);
                    }
                }
            }
            Console.WriteLine($"Positive numbers: {positiveCount}\nNegative numbers: {negativeCount}\nTwo digit numbers: {twoDigitCount}\nFive digit numbers: {fiveDigitCount}");
        }
    }
}
