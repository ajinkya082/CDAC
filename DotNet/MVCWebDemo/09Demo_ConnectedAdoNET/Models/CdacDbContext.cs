using Microsoft.Data.SqlClient;

namespace _09Demo_ConnectedAdoNET.Models
{
    public class CdacDbContext
    {
        private readonly string? _connectionString;
        public CdacDbContext(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("myConStr");
        }
        public List<Emp> SelectEmpRecords()
        {
            List<Emp> employees = new List<Emp>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd=new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "select * from Emp";
                    cmd.CommandType = System.Data.CommandType.Text;

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        employees.Add(new Emp()
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString()
                        });
                    }
                }
            }
            return employees;
        }
    }
}
