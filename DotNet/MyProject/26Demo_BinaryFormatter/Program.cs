using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
namespace _26Demo_BinaryFormatter
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\26Demo_BinaryFormatter\Data\bindata.txt";
            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Roman Reigns";
            emp.Address = "San Jose California";

            #region WriteFile
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}
            //BinaryFormatter bf = new BinaryFormatter();
            //bf.Serialize(fs, emp);
            //fs.Close();
            //Console.WriteLine("Done");
            #endregion

            #region ReadFile
            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File Doesn't Exists");
            }
            BinaryFormatter bf = new BinaryFormatter();
            Emp emp1=bf.Deserialize(fs) as Emp;
            fs.Close();
            emp1.GetEmpDetails();
            #endregion
        }
    }
    [Serializable]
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
        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }
}
