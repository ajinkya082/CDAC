using Microsoft.Data.SqlClient;
using System.Data;

namespace _45Demo_Disconnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=CdacDB;Integrated Security=True";

            #region SELECT Query using Disconnected
            //SqlConnection con = new SqlConnection(conStr);
            //SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Emp", con);
            //da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            //SqlCommandBuilder builder = new SqlCommandBuilder(da);

            //DataTable dt = new DataTable("Emp");

            //da.Fill(dt);

            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row[0]}, Name: {row[1]}, Address: {row[2]}");
            //}

            #endregion

            #region Select
            //DataSet ds = new DataSet();

            //DataTable dt = new DataTable();

            //DataColumn col1 = new DataColumn("Id", typeof(int));
            //DataColumn col2 = new DataColumn("Name", typeof(string));
            //DataColumn col3 = new DataColumn("Address", typeof(string));

            //dt.Columns.Add(col1);
            //dt.Columns.Add(col2);
            //dt.Columns.Add(col3);
            //dt.PrimaryKey = new DataColumn[] { col1 };

            //SqlConnection con = new SqlConnection(conStr);
            //SqlCommand cmd = new SqlCommand("SELECT * FROM Emp", con);
            //con.Open();
            //SqlDataReader reader=cmd.ExecuteReader();
            //while (reader.Read())
            //{
            //    DataRow row = dt.NewRow();
            //    row[0] = Convert.ToInt32(reader["Id"]);
            //    row[1] = reader["Name"].ToString();
            //    row[2] = reader["Address"].ToString();
            //    dt.Rows.Add(row);
            //}
            //con.Close();
            //ds.Tables.Add(dt);
            //foreach (DataRow row in ds.Tables[0].Rows)
            //{
            //    Console.WriteLine($"Id: {row[0]}, Name: {row[1]}, Address: {row[2]}");
            //}
            #endregion

            #region Insert 

            //DataRow newRow = dt.NewRow();

            //Console.WriteLine("Enter Id : ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter Name : ");
            //string nm = Console.ReadLine();
            //Console.WriteLine("Enter Address : ");
            //string add = Console.ReadLine();

            //newRow[0] = id;
            //newRow[1] = nm;
            //newRow[2] = add;

            //dt.Rows.Add(newRow);

            //da.Update(dt);

            #endregion

            #region Update
            //Console.WriteLine("Enter Id to be Updated : ");
            //int id = Convert.ToInt32(Console.ReadLine());

            //DataRow rowToBeUpdated = dt.Rows.Find(id);

            //Console.WriteLine("Enter Name : ");
            //string nm = Console.ReadLine();
            //rowToBeUpdated[1] = nm;

            //Console.WriteLine("Enter Address : ");
            //string add = Console.ReadLine();
            //rowToBeUpdated[2] = add;

            //da.Update(dt);
            #endregion

            #region Deleted
            // Console.WriteLine("Enter Id to be Deleted : ");
            //int id = Convert.ToInt32(Console.ReadLine());

            //DataRow rowToBeDeleted = dt.Rows.Find(id);
            //rowToBeDeleted.Delete();


            //da.Update(dt);
            #endregion
        }
    }

}
