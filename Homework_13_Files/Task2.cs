namespace Homework_13_Files
{
    internal class Task2
    {
        static void Main(string[] args)
        {
            Console.Write("Enter word for search: ");
            string searchWord = Console.ReadLine();
            Console.Write("Enter word for replace: ");
            string replaceWord = Console.ReadLine();

            int count = 0;
            string text;
            using (StreamReader sr = new StreamReader("replaceWords.txt"))
            {
                text = sr.ReadToEnd();
            }

            count = (text.Length - text.Replace(searchWord, "").Length) / searchWord.Length;
            text = text.Replace(searchWord, replaceWord);
            using (StreamWriter sw = new StreamWriter("replaceWords.txt"))
            {
                sw.Write(text);
            }
            Console.WriteLine($"\nSearch word: {searchWord}\nReplace word: {replaceWord}\nNumber of replacements: {count}");
        }
    }
}
