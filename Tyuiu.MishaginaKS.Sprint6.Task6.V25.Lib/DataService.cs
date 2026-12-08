namespace Tyuiu.MishaginaKS.Sprint6.Task6.V25.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

public class DataService : ISprint6Task6V25

{
    public string CollectTextFromFile(string path)

    {
        string resStr = "";

        using (StreamReader reader = new StreamReader(path))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] words = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in words)
                {
                    if (word.Contains("E"))
                    {
                        resStr += word + " ";
                    }
                }
            }
        }

        return resStr.Trim();
    }
}
