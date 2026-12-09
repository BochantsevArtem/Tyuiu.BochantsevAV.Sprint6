using System;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BochantsevAV.Sprint6.Task6.V19.Lib
{
    public class DataService : ISprint6Task6V19
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            var filteredWords = words.Where(w => w.Contains('l'));

            return string.Join(" ", filteredWords);
        }
    }
}
