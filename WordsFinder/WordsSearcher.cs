using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace WordsFinder
{
    public class WordsSearcher
    {
        private readonly ConcurrentDictionary<string, int> wordsPerFile;

        public WordsSearcher()
        {
            wordsPerFile = new ConcurrentDictionary<string, int>();
        }

        /// <summary>
        /// Поиск нужного слова в директории
        /// </summary>
        /// <param name="word">Искомое слово</param>
        /// <param name="directoryPath">Путь до папки с нужными текстовыми файлами</param>
        public void SearchWordInDirectory(string word, string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"Папка по пути {directoryPath} не найдена!");
            }
            string pattern = $"{Regex.Escape(word)}"; //Составляем шаблон Regex для нужного слова + экранируем спецсимволы (с помощью Regex.Escape)
            string[] files = Directory.GetFiles(directoryPath, "*.txt", SearchOption.AllDirectories); //Ищем все текстовые файлы в данной папке + во вложенных в нее

            List<Task> tasks = new List<Task>();

            foreach (string file in files)
            {
                tasks.Add(Task.Run(() => SearchWordsInFile(pattern, file)));
            }

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine($"Итоги поиска слова {word}:");
            foreach(var e in wordsPerFile)
            {
                Console.WriteLine($"{e.Key} - {e.Value} совпадений");
            }
        }


        /// <summary>
        /// Поиск нужного слова в текстовом файле
        /// </summary>
        /// <param name="pattern">Шаблон Regex для поиска нужного слова</param>
        /// <param name="filePath">Путь до файла</param>
        private void SearchWordsInFile(string pattern, string filePath)
        {
            try
            {
                string text = File.ReadAllText(filePath);
                var matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);
                wordsPerFile.AddOrUpdate(filePath, matches.Count, (key, val) => val + matches.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске слова: {ex.Message}");
            }
        }
    }
}
