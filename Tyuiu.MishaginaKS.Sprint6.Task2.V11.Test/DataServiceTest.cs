using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MishaginaKS.Sprint6.Task2.V11.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task2.V11.Test;

[TestClass]
public class DataServiceTest

{
    [TestMethod]
    public void ValidGetMassFunction()

    {
        DataService ds = new DataService();

        int startValue = -5;
        int stopValue = 5;

        int len = stopValue - startValue + 1;
        double[] wait = new double[len];

        wait[0] = -15.44;
        wait[1] = -10.93;
        wait[2] = -7.22;
        wait[3] = -5.04;
        wait[4] = 0.0;
        wait[5] = -0.3;
        wait[6] = 2.57;
        wait[7] = 6.4;
        wait[8] = 10.04;
        wait[9] = 12.72;
        wait[10] = 14.68;

        double[] res = ds.GetMassFunction(startValue, stopValue);

        CollectionAssert.AreEqual(wait, res);
    }
}

