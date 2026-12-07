namespace Tyuiu.MishaginaKS.Sprint6.Task5.V25.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

public class DataService : ISprint6Task5V25

{
    public double[] LoadFromDataFile(string path)
    
     
    {
        string[] lines = File.ReadAllLines(path);

        double[] numsArray = new double[lines.Length];
        int index = 0;

        foreach (string line in lines)
        {
            string cleanLine = line.Trim().Replace('.', ',');
            if (!string.IsNullOrEmpty(cleanLine))
            {
                double val = Math.Round(Convert.ToDouble(cleanLine), 3);
                numsArray[index] = val;
                index++;
            }
        }

        numsArray = numsArray.Take(index).Where(val => val != 0).ToArray();

        return numsArray;
    }
}

