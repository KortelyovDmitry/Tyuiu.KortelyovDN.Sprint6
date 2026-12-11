using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        // Реализация интерфейса — читает из файла
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            string[] lines = fileData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            int[,] inputMatrix = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < cols; c++)
                {
                    inputMatrix[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            return ProcessMatrix(inputMatrix);
        }

        public int[,] GetMatrix(int[,] inputMatrix)
        {
            return ProcessMatrix(inputMatrix);
        }

        private int[,] ProcessMatrix(int[,] inputMatrix)
        {
            int rows = inputMatrix.GetLength(0);
            int cols = inputMatrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int value = inputMatrix[r, c];
                    result[r, c] = (c == 1 && value % 2 == 0) ? 44 : value;
                }
            }

            return result;
        }
    }
}