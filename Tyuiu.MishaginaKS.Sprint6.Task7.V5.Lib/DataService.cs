namespace Tyuiu.MishaginaKS.Sprint6.Task7.V5.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

public class DataService : ISprint6Task7V5

{
    public int[,] GetMatrix(string path)

    {
        string fileData = File.ReadAllText(path);
        fileData = fileData.Replace('\n', '\r');
        string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

        int rows = lines.Length;
        int columns = lines[0].Split(';').Length;

        int[,] arrayValues = new int[rows, columns];

        for (int r = 0; r < rows; r++)
        {
            string[] lineValues = lines[r].Split(';');
            for (int c = 0; c < columns; c++)
            {
                arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
            }
        }

        int lastCol = columns - 1;
        for (int r = 0; r < rows; r++)
        {
            if (arrayValues[r, lastCol] < 2)
            {
                arrayValues[r, lastCol] = 2;
            }
        }

        return arrayValues;
    }
}
