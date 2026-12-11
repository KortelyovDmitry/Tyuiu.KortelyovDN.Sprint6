using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(int[,] matrix)
        {
            if (matrix == null)
            {
                return new int[0, 0];
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int value = matrix[r, c];
                    result[r, c] = (r == 1 && value % 2 == 0) ? 44 : value;
                }
            }

            return result;
        }

        public int[,] GetMatrix(string path)
        {
            throw new NotImplementedException();
        }
    }
}