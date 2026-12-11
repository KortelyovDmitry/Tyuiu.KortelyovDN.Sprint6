    using tyuiu.cources.programming.interfaces.Sprint6;

    namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib
    {
        public class DataService : ISprint6Task7V14
        {
            public int[,] GetMatrix(int[,] matrix)
            {
                int rows = matrix.GetUpperBound(0) + 1;
                int columns = matrix.Length / rows;
                int Row = 1; 

                int[,] result = (int[,])matrix.Clone();

                if (rows > Row)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        if (result[Row, c] % 2 == 0)
                        {
                            result[Row, c] = 44;
                        }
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