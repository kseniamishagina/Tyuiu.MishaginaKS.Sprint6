using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.MishaginaKS.Sprint6.Task6.V25.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task6.V25.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void ValidCollectTextFromFile()
    {
        DataService ds = new DataService();

        string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V25.txt");
        string content = "GzTsc rdRIbhX swrHvUjC NSRnHINXl\nElHLVt AuHtZjzIZ wQxl U nmHvHRQf\nEgRpG yHOKUv dSE jIuPMOjHsEorvIz\nJojh Aj ZujmucpYQt dOo QybRuIOetJ\nzivWYU odRNXi WNcOobIlAM USwVfcUp";
        File.WriteAllText(path, content);

        string res = ds.CollectTextFromFile(path);
        string wait = "ElHLVt EgRpG";

        Assert.AreEqual(wait, res);
    }
}

