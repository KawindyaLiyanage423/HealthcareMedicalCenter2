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
    /// Interaction logic for PatientDetails.xaml
    /// </summary>
    public partial class PatientDetails : UserControl
    {
        public PatientDetails()
        {
            InitializeComponent();
            loadData();
        }

        public class user
        {
            public string P_ID { get; set; }
            public string P_Name { get; set; }
            public int Contact {  get; set; }
            public DateTime DOB { get; set; } 
            public string Address {  get; set; }  
            public string Gender { get; set; }  


        }
        private void loadData()
        {
            String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            String Query = "SELECT * FROM Patient";

            List<user> users = new List<user>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(Query, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    user user = new user
                    {
                        P_ID = reader["P_ID"].ToString(),
                        P_Name = reader["P_Name"].ToString(),
                        Contact = Convert.ToInt32(reader["Contact"]),
                        DOB = Convert.ToDateTime(reader["DOB"].ToString()),
                        Address = reader["Address"].ToString(),
                        Gender = reader["Gender"].ToString()

                    };
                    users.Add(user);

                }
                connection.Close();
            }
            lvPatientDetails.ItemsSource = users;
        }

        public void searchById()
        {
            String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            String Query = "SELECT * FROM Patient WHERE P_ID=@v1";

            List<user> users = new List<user>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(Query, connection);
                command.Parameters.AddWithValue("@v1", txtPatientId.Text);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    user user = new user
                    {
                        P_ID = reader["P_ID"].ToString(),
                        P_Name = reader["P_Name"].ToString(),
                        Contact = Convert.ToInt32(reader["Contact"]),
                        DOB = Convert.ToDateTime(reader["DOB"].ToString()),
                        Address = reader["Address"].ToString(),
                        Gender = reader["Gender"].ToString()

                    };
                    users.Add(user);


                }
                connection.Close();
            }
            lvPatientDetails.ItemsSource = users;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            searchById();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            loadData();
        }
    }
}
