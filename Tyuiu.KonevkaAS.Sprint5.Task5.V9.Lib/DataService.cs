using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.KonevkaAS.Sprint5.Task5.V9.Lib
{
    public class DataService : ISprint5Task5V9
    {
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int maxInt = int.MinValue;
            bool found = false;

            foreach (string token in tokens)
            { 
                if (int.TryParse(token, out int number))
                {
                    if (number > maxInt)
                    {
                        maxInt = number;
                    }
                    found = true;
                }
            }

            if (!found)
            {
                throw new InvalidOperationException("В файле не найдено ни одного целого числа.");
            }

            return Math.Round((double)maxInt, 3);
        }
    }
}
