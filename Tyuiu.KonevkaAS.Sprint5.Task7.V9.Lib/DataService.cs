using System.Reflection.Metadata;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.KonevkaAS.Sprint5.Task7.V9.Lib
{
    public class DataService : ISprint5Task7V9
    {
        public string LoadDataAndSave(string path)
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V9.txt");

                FileInfo fileInfo = new FileInfo(pathSaveFile);
                if (fileInfo.Exists)
                {
                    File.Delete(pathSaveFile);
                }

                string result = "";

                string content = File.ReadAllText(path);

                foreach (char symbol in content)
                {
                    if (!(symbol >= 'A' && symbol <= 'Z'))
                    {
                        result += symbol;
                    }
                }

                File.WriteAllText(pathSaveFile, result);
                return pathSaveFile;
            }
            }
    }
}
