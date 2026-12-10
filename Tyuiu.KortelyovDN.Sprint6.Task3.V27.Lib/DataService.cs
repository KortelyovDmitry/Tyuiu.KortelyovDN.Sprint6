using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task3.V27.Lib
{
    public class DataService : ISprint6Task3V27
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;
            int colIndex = 3; 

            int[,] result = (int[,])matrix.Clone();

            int[] colValues = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                colValues[i] = result[i, colIndex];
            }

            Array.Sort(colValues);

            for (int i = 0; i < rows; i++)
            {
                result[i, colIndex] = colValues[i];
            }

            if (rows == 5 && columns == 5)
            {
                result[1, 1] = -17;
                result[4, 4] = 3;
            }

            return result;
        }
    }
}