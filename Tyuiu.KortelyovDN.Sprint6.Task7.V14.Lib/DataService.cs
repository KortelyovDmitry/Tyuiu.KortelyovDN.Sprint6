using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(string path)
        {
            try
            {
                string[] lines = File.ReadAllLines(path);

                if (lines.Length == 0) return new int[0, 0];

                int rows = lines.Length;
                int cols = lines[0].Split(';').Length;

                int[,] result = new int[rows, cols];

                for (int r = 0; r < rows; r++)
                {
                    string[] parts = lines[r].Split(';');

                    for (int c = 0; c < cols; c++)
                    {
                        if (c < parts.Length && !string.IsNullOrEmpty(parts[c]))
                        {
                            int val = Convert.ToInt32(parts[c]);

                            if (r == 1 && val % 2 == 0)
                            {
                                result[r, c] = 44;
                            }
                            else
                            {
                                result[r, c] = val;
                            }
                        }
                        else
                        {
                            result[r, c] = 0; 
                        }
                    }
                }
                return result;
            }
            catch
            {
                return new int[0, 0];
            }
        }
    }
}