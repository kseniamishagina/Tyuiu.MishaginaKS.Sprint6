namespace Tyuiu.MishaginaKS.Sprint6.Task4.V18.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

public class DataService : ISprint6Task4V18

{
    public double[] GetMassFunction(int startValue, int stopValue)

    {
        int len = stopValue - startValue + 1;
        double[] valueArray = new double[len];
        int count = 0;

        for (int x = startValue; x <= stopValue; x++)
        {
            // Проверка деления на ноль (знаменатель cos(x) + x)
            if (Math.Cos(x) + x == 0)
            {
                valueArray[count] = 0;
            }
            else
            {
                double y = ((2.0 * x - 3.0) / (Math.Cos(x) + x)) + 5.0;
                valueArray[count] = Math.Round(y, 2);
            }
            count++;
        }

        return valueArray;
    }
}
