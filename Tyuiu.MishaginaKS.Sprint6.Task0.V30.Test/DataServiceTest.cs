using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MishaginaKS.Sprint6.Task0.V30.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task0.V30.Test;

[TestClass]
public class DataServiceTest

{
    [TestMethod]
    public void ValidCalculate()

    {
        DataService ds = new DataService();
        int x = 3;
        double res = ds.Calculate(x);
        double wait = 7.348;

        Assert.AreEqual(wait, res);
    }
}

