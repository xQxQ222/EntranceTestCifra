namespace WordsFinder;

public class Program
{
    public static void Main(string[] args)
    {
        var searcher = new WordsSearcher();
        var word = "Город";
        string projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
        string examplesDirectory = Path.Combine(projectDir, "WordsExample");
        searcher.SearchWordInDirectory(word, examplesDirectory);
        Console.ReadKey();
    }
}
