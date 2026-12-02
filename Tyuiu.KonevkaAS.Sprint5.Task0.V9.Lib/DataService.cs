namespace Tyuiu.KonevkaAS.Sprint5.Task0.V9.Lib;

using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

public class DataService : ISprint5Task0V9
{
    public string SaveToFileTextData(int x)
    {
        string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");
        double y = Math.Pow(x, 3) / (Math.Pow(x, 2) - 1);
        y = Math.Round(y, 3);
        File.WriteAllText(path, Convert.ToString(y));
        return path;
    }
}
