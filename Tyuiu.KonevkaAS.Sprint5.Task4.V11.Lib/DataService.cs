using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.KonevkaAS.Sprint5.Task4.V11.Lib
{
    public class DataService : ISprint5Task4V11
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Replace('.', ',');
            double x = Convert.ToDouble(strX);
            double y = Math.Round(Math.Sin(x) + (Math.Pow(x, 2) / 2), 3);
            return y;

        }
    }
}
