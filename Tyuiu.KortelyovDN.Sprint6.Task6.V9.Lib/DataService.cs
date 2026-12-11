using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task6.V9.Lib
{
    public class DataService : ISprint6Task6V9
    {
        public string CollectTextFromFile(string path)
        {
            StringBuilder result_KDN = new StringBuilder();

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Trim().Split(
                        new[] { ' ', '\t' },
                        StringSplitOptions.RemoveEmptyEntries);

                    if (words.Length > 0)
                    {
                        string lastWord = words[words.Length - 1];
                        if (result_KDN.Length > 0)
                        {
                            result_KDN.Append(' ');
                        }
                        result_KDN.Append(lastWord);
                    }
                }
            }

            return result_KDN.ToString();
        }
    }
}