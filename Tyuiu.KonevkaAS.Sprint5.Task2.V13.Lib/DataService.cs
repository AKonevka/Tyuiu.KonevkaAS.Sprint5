using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.KonevkaAS.Sprint5.Task2.V13.Lib
{
    public class DataService : ISprint5Task2V13
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;

            if (fileExists)
            {
                File.Delete(path);
            }

            int row = matrix.GetUpperBound(0) + 1;
            int colum = matrix.Length / row;

            for (int i  = 0; i < row; i++)
            {
                for (int j = 0; j < colum; j++) {
                if (!(matrix[i, j] % 2 == 0))
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            string str = "";
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < colum; j++)
                {
                    if (j != colum - 1)
                    {
                        str = str + matrix[i, j] + ";"; 
                    }
                    else
                    {
                        str = str + matrix[i, j];
                    }
                }
                if (i !=  row - 1)
                {
                    File.AppendAllText(path, str + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(path, str);
                }
                str = "";
            }
            
            return path;
        }
    }
}
