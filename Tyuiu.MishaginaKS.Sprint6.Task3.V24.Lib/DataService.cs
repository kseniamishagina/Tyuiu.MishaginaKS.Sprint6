namespace Tyuiu.MishaginaKS.Sprint6.Task3.V24.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

public class DataService : ISprint6Task3V24

{
    public int[,] Calculate(int[,] matrix)

    {
        int columns = matrix.GetUpperBound(1) + 1;

        // Вторая строка имеет индекс 1
        for (int j = 0; j < columns; j++)
        {
            if (matrix[1, j] % 2 == 0)
            {
                matrix[1, j] = 0;
            }
        }

        return matrix;
    }
}
