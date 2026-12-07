using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.MishaginaKS.Sprint6.Task5.V25.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task5.V25.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void ValidLoadFromDataFile()
    {
        DataService ds = new DataService();

        string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V25.txt");
        string content = "-17\n0\n12\n-14,32\n5\n7,84\n12,89\n-1,57\n3,64\n-13,26\n-8,91\n-17,77\n35\n-9\n13,83\n12,76\n8,86\n0\n-1,49\n-7";
        File.WriteAllText(path, content);

        double[] res = ds.LoadFromDataFile(path);
        double[] wait = { -17, 12, -14.32, 5, 7.84, 12.89, -1.57, 3.64, -13.26, -8.91, -17.77, 35, -9, 13.83, 12.76, 8.86, -1.49, -7 };

        CollectionAssert.AreEqual(wait, res);
    }
}

