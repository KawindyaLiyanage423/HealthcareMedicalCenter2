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
    /// Interaction logic for Suppliers.xaml
    /// </summary>
    public partial class Suppliers : UserControl
    {
        public Suppliers()
        {
            InitializeComponent();
            loadData();
        }

        public class User
        {
            public string S_ID { get; set; }
            public string S_Name { get; set; }
            public int S_Contact { get; set; }
            public string S_Address { get; set; }

        }

        private void loadData()
        {
            String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            String Query = "SELECT * FROM Supplier";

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
                        S_ID = reader["S_ID"].ToString(),
                        S_Name = reader["S_Name"].ToString(),
                        S_Contact = Convert.ToInt32(reader["S_Contact"]),
                        S_Address = reader["S_Address"].ToString()

                    };
                    users.Add(user);

                }
                connection.Close();
            }
            SupplierList.ItemsSource = users;
        }

        private void searchByName()
        {
            String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            String Query = "SELECT * FROM Supplier WHERE S_Name=@v2";

            List<User> users = new List<User>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(Query, connection);
                command.Parameters.AddWithValue("@v2", txtSupplierName.Text);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    User user = new User
                    {
                        S_ID = reader["S_ID"].ToString(),
                        S_Name = reader["S_Name"].ToString(),
                        S_Contact = Convert.ToInt32(reader["S_Contact"]),
                        S_Address = reader["S_Address"].ToString()

                    };
                    users.Add(user);


                }
                connection.Close();
            }
            SupplierList.ItemsSource = users;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            searchByName();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            loadData();
        }
    }
}
