namespace Homework_13_Files
{
    internal class Task4
    {
        static void Main(string[] args)
        {
            Console.Write("Enter file path\n: ");
            string filePath = Console.ReadLine();

            string text;
            using (StreamReader sr = new StreamReader(filePath))
            {
                text = sr.ReadToEnd();
            }
            char[] c = text.ToCharArray();
            Array.Reverse(c);
            string revText = new string(c);
            using (StreamWriter sw = new StreamWriter("rev.txt"))
            {
                sw.Write(revText);
            }
        }
    }
}
