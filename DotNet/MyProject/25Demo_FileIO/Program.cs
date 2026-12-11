namespace _25Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\25Demo_FileIO\Data\mydataEmp1.txt";

            Emp emp = new Emp();
            emp.Id = 22;
            emp.Name = "Ajinkya";
            emp.Address = "Ahilyanagar";

            #region FileStream Write Method
            FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);


            StreamWriter sw = new StreamWriter(fs);
            //sw.Write("Hi this is stephen hawkins");
            sw.Write(emp);

            sw.Flush();
            sw.Close();
            fs.Close();

            //Console.WriteLine("Done"); 
            #endregion

            #region Reader
            //Paper
            //FileStream fs = new FileStream(filePath,FileMode.Open,FileAccess.Read);

            ////Pen
            //StreamReader reader = new StreamReader(fs);
            //string data = reader.ReadToEnd();

            //reader.Close();
            //fs.Close();

            //Console.WriteLine(data);

            #endregion

        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

    }
}
