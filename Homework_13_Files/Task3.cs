namespace Homework_13_Files
{
    internal class Task3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Moderator");
            Console.Write("\nEnter text path\n: ");
            string textPath = Console.ReadLine();
            Console.Write("\nEnter words path\n: ");
            string wordsPath = Console.ReadLine();
            Console.Write("\nEnter result path\n: ");
            string resPath = Console.ReadLine();

            string text;
            string word;
            using (StreamReader sr = new StreamReader(textPath))
            {
                text = sr.ReadToEnd();
            }
            using (StreamReader sr = new StreamReader(wordsPath))
            {
                while ((word = sr.ReadLine()) != null)
                {
                    string[] words = word.Split(' ', '\t', '\n', '.', ',', '!', '?');
                    foreach (string badWord in words)
                    {
                        string replacement = new string('*', badWord.Length);
                        text = text.Replace(badWord, replacement);
                    }
                }
            }
            using (StreamWriter sw = new StreamWriter(resPath))
            {
                sw.Write(text);
            }
        }
    }
}
