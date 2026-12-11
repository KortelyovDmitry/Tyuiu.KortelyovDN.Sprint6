using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            fileData = fileData.Replace("\n", "\r");
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            int[,] result = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < cols; c++)
                {
                    int value = Convert.ToInt32(lineValues[c]);
                    result[r, c] = (r == 1 && value % 2 == 0) ? 44 : value;
                }
            }

            return result;
        }
    }
}