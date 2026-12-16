using Microsoft.Data.SqlClient;

namespace _43Demo_Ado.Net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=CdacDB;Integrated Security=True";

            #region Select Records
            //SqlConnection con = new SqlConnection(connectionstring);

            //string selectQuery = "select * from emp";

            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = selectQuery;
            //cmd.CommandType = System.Data.CommandType.Text;
            //con.Open();
            //SqlDataReader reader = cmd.ExecuteReader();
            //while (reader.Read())
            //{
            //    int id = Convert.ToInt32(reader["Id"]);
            //    string? name = Convert.ToString(reader["Name"]);
            //    string? address = reader["Address"].ToString();

            //    Console.WriteLine($"Id: {id}, Name: {name}, Address: {address} ");
            //}
            //con.Close(); 
            #endregion

            #region Insert Records
            //SqlConnection con = new SqlConnection(connectionstring);

            //SqlCommand cmd = new SqlCommand("insert into emp values(5,'Seth','Dublin')",con);

            //con.Open();
            //int countOfRecordsAffected = cmd.ExecuteNonQuery();
            //con.Close();
            //if (countOfRecordsAffected > 0)
            //{
            //    Console.WriteLine("Insert Data successfully!");
            //}
            #endregion

            #region Update Record
            // SqlConnection con = new SqlConnection(connectionstring);

            //string updateQuery= "update emp set Name='Ambrose',Address='San Antinio' where id=1";
            // SqlCommand cmd = new SqlCommand(updateQuery, con);
            // con.Open();
            // int countOfRecordsAffected = cmd.ExecuteNonQuery();
            // con.Close();
            // if (countOfRecordsAffected > 0)
            // {
            //     Console.WriteLine("Updated Data successfully!");
            // }
            #endregion

            
            #region Delete Record
            SqlConnection con = new SqlConnection(connectionstring);

            string updateQuery = "delete from emp where id=1";
            SqlCommand cmd = new SqlCommand(updateQuery, con);
            con.Open();
            int countOfRecordsAffected = cmd.ExecuteNonQuery();
            con.Close();
            if (countOfRecordsAffected > 0)
            {
                Console.WriteLine("Deleted Data successfully!");
            }
            #endregion
            

        }
    }
}
