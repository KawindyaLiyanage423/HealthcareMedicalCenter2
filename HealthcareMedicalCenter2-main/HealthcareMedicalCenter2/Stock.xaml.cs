using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HealthcareMedicalCenter2
{
    /// <summary>
    /// Interaction logic for Stock.xaml
    /// </summary>
    public partial class Stock : UserControl
    {
        public Stock()
        {
            InitializeComponent();
            loadData();
        }

        public class User
        {
            public string M_ID { get; set; }
            public string M_Name { get; set; }
            public int Qty_in_Stock { get; set; }
            public DateTime Manufacture_Date { get; set; }
            public DateTime Expire_Date { get; set; }
            public float Price_Per_Unit { get; set; }
        }

        private void loadData()
        {
            String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            String Query = "SELECT * FROM Medication";

            List<User> users = new List<User>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(Query, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    User user = new User
                    {
                        M_ID = reader["M_ID"].ToString(),
                        M_Name = reader["M_Name"].ToString(),
                        Qty_in_Stock = Convert.ToInt32(reader["Qty_in_Stock"]),
                        Manufacture_Date = Convert.ToDateTime(reader["Manufacture_Date"]),
                        Expire_Date = Convert.ToDateTime(reader["Expire_Date"]),
                        Price_Per_Unit = Convert.ToSingle(reader["Price_Per_Unit"])

                    };
                    users.Add(user);


                }
                connection.Close();
            }
            medication.ItemsSource = users;
        }

        private void searchByName()
        {
            String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            String Query = "SELECT * FROM Medication WHERE M_Name=@v2";

            List<User> users = new List<User>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(Query, connection);
                command.Parameters.AddWithValue("@v2", txtMedicationName.Text);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    User user = new User
                    {
                        M_ID = reader["M_ID"].ToString(),
                        M_Name = reader["M_Name"].ToString(),
                        Qty_in_Stock = Convert.ToInt32(reader["Qty_in_Stock"]),
                        Manufacture_Date = Convert.ToDateTime(reader["Manufacture_Date"]),
                        Expire_Date = Convert.ToDateTime(reader["Expire_Date"]),
                        Price_Per_Unit = Convert.ToSingle(reader["Price_Per_Unit"])

                    };
                    users.Add(user);


                }
                connection.Close();
            }
            medication.ItemsSource = users;
        }

        

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            
            searchByName();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            loadData();
        }
    }
}
