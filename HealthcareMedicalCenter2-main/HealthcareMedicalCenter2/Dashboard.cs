using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthcareMedicalCenter2
{
    public class Dashboard
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

        public string GetMostSoldMedicine()
        {
            string query = @"
                SELECT TOP 1 
                    m.M_Name, 
                    SUM(bd.Quantity) AS TotalSold
                FROM 
                    Medication m
                JOIN 
                    BillDetails bd ON m.M_ID = bd.ProductID
                GROUP BY 
                    m.M_Name
                ORDER BY 
                    TotalSold DESC;";

            return ExecuteScalarQuery(query);
        }

        public string GetLowestSaleMedicine()
        {
            string query = @"
                SELECT TOP 1 
                    m.M_Name, 
                    SUM(bd.Quantity) AS TotalSold
                FROM 
                    Medication m
                JOIN 
                    BillDetails bd ON m.M_ID = bd.ProductID
                GROUP BY 
                    m.M_Name
                ORDER BY 
                    TotalSold ASC;";

            return ExecuteScalarQuery(query);
        }

        public int GetTotalRegisteredPatients()
        {
            string query = "SELECT COUNT(*) FROM Patient;";
            return int.Parse(ExecuteScalarQuery(query));
        }

        private string ExecuteScalarQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    var result = command.ExecuteScalar();
                    return result != null ? result.ToString() : "No Data";
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return "Error";
                }
            }
        }
    
    }
}
