using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.MishaginaKS.Sprint6.Task7.V5.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task7.V5.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void ValidGetMatrix()
    {
        DataService ds = new DataService();

        string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V5.csv");
        string content = "15;3;-4;-17;-7;11;10;-4;-17;5\n" +
                         "11;-18;-5;-9;9;16;-2;4;15;1\n" +
                         "-4;-14;11;8;-3;-19;-13;12;-13;-11\n" +
                         "18;4;-5;16;-17;-2;-6;7;-17;17\n" +
                         "-18;-12;-18;20;12;15;-7;-9;18;14\n" +
                         "-6;-4;-11;3;-7;-19;1;1;20;-15\n" +
                         "-11;-19;-16;1;1;19;9;1;-18;-19\n" +
                         "-15;-2;-19;4;0;0;-20;-20;-1;-6\n" +
                         "0;-20;-16;16;1;-14;18;-3;5;12\n" +
                         "18;-14;8;6;-7;5;-14;-9;16;-8";
        File.WriteAllText(path, content);

        int[,] res = ds.GetMatrix(path);

        Assert.AreEqual(5, res[0, 9]);
        Assert.AreEqual(2, res[1, 9]);
        Assert.AreEqual(2, res[2, 9]);
        Assert.AreEqual(17, res[3, 9]);
        Assert.AreEqual(14, res[4, 9]);
        Assert.AreEqual(2, res[5, 9]);
        Assert.AreEqual(2, res[6, 9]);
        Assert.AreEqual(2, res[7, 9]);
        Assert.AreEqual(12, res[8, 9]);
        Assert.AreEqual(2, res[9, 9]);
    }
}
