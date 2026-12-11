using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _27Demo_XMLSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\27Demo_XMLSerialization\Data\Emp1.txt";
            string filePath1 = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\27Demo_XMLSerialization\Data\JSON1.json";

            Emp emp1 = new Emp();
            emp1.Id = 23;
            emp1.Name = "Kiran";
            emp1.Address = "Konhane";

            #region XML Write
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}
            //Type empType = emp1.GetType();
            //XmlSerializer xs = new XmlSerializer(empType);
            //xs.Serialize(fs, emp1);
            //fs.Close();
            //Console.WriteLine("Done");
            #endregion

            #region XML Read
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File doesn't found!");
            //}
            ////Type empType = emp1.GetType();
            //XmlSerializer xs = new XmlSerializer(typeof(Emp));
            //Emp emp = xs.Deserialize(fs) as Emp;
            //fs.Close();
            //emp.GetEmpDetails();
            #endregion

            #region JSPN Write
            //FileStream fs = null;

            //if (File.Exists(filePath1))
            //{
            //    fs = new FileStream(filePath1, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath1, FileMode.Create, FileAccess.Write);
            //}

            //JsonSerializer.Serialize(fs, emp1);
            //fs.Close();

            //Console.WriteLine("Done");
            #endregion

            #region JSON Read
            FileStream fs = null;
            if (File.Exists(filePath1))
            {
                fs = new FileStream(filePath1, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File do not found!");
            }
            Emp emp = JsonSerializer.Deserialize<Emp>(fs);
            fs.Close();
            emp.GetEmpDetails();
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

        [XmlIgnore]
        [JsonIgnore]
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
            Console.WriteLine($"ID: {Id} , Name: {Name} , Address: {Address}");
        }
    }
}
