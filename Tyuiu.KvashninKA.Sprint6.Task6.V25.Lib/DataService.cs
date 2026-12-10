using System;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KvashninKA.Sprint6.Task6.V25.Lib
{
    public class DataService : ISprint6Task6V25
    {
        public string CollectTextFromFile(string path)
        {
            if (!File.Exists(path))
            {
                return string.Empty;
            }

            string text = File.ReadAllText(path);

            char[] separators = new char[]
            {
                ' ', '\t', '\r', '\n', ',', '.', '!', '?', ';', ':', '"', '(', ')', '[', ']', '{', '}', '-', '—'
            };

            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            List<string> resultWords = new List<string>();

            foreach (string word in words)
            {
                if (word.IndexOf('E') >= 0 || word.IndexOf('e') >= 0 ||
                    word.IndexOf('Е') >= 0 || word.IndexOf('е') >= 0)
                {
                    resultWords.Add(word);
                }
            }

            return string.Join(" ", resultWords);
        }
    }
}