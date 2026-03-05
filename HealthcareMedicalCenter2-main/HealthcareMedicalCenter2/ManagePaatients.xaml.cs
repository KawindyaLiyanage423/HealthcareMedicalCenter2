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
    /// Interaction logic for ManagePaatients.xaml
    /// </summary>
    public partial class ManagePaatients : UserControl
    {
        string g;
        public ManagePaatients()
        {
            InitializeComponent();
            loadData();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string selectedoption = Getradiovalue();
            if ((bool)(rdbMale.IsChecked = true))
            {
                g = "Male";
            }
            else
            {
                g = "Female";
            }
            try
            {
                if (txtPatientId.Text == "" || txtPatientName.Text == "" || txtContactNo.Text == "" || datePicker.SelectedDate == null || txtAddress.Text == "")
                {
                    MessageBox.Show("Please fill all the the details");
                }
                else
                {
                    String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                    SqlConnection connection = new SqlConnection(ConnectionString);
                    connection.Open();

                    SqlCommand command = new SqlCommand("INSERT INTO Patient values (@v1,@v2,@v3,@v4,@v5,@v6)", connection);

                    command.Parameters.AddWithValue("@v1", txtPatientId.Text);
                    command.Parameters.AddWithValue("@v2", txtPatientName.Text);
                    command.Parameters.AddWithValue("@v3", Int64.Parse(txtContactNo.Text));
                    command.Parameters.AddWithValue("@v4", datePicker.SelectedDate.Value);
                    command.Parameters.AddWithValue("@v5", txtAddress.Text);
                    command.Parameters.AddWithValue("@v6", g);

                    if (command.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Data Sent!!!!");
                        loadData();
                    }
                    else
                    {
                        MessageBox.Show("Something went wrong!!");
                    }

                    connection.Close();
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private String Getradiovalue()
        {
            if (rdbMale.IsChecked == true) return rdbMale.Content.ToString();
            else if (rdbFemale.IsChecked == true) return rdbFemale.Content.ToString();
            else return null;
        }



        private void btnUpdate_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtPatientId.Text == "")
                {
                    MessageBox.Show("Please Enter PatientID");
                }
                else
                {
                    String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                    SqlConnection connection = new SqlConnection(ConnectionString);
                    connection.Open();

                    SqlCommand command = new SqlCommand("UPDATE Patient SET P_Name=@V2,Contact=@v3,DOB=@v4,Address=@v5,Gender=@v6 WHERE P_ID=@v1", connection);

                    command.Parameters.AddWithValue("@v1", txtPatientId.Text);
                    command.Parameters.AddWithValue("@v2", txtPatientName.Text);
                    command.Parameters.AddWithValue("@v3", Int32.Parse(txtContactNo.Text));
                    command.Parameters.AddWithValue("@v4", datePicker.Text);
                    command.Parameters.AddWithValue("@v5", txtAddress.Text);
                    command.Parameters.AddWithValue("@v6", Getradiovalue());

                    if (command.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Data Updated!!!!");
                        loadData();
                    }
                    else
                    {
                        MessageBox.Show("Something went wrong!!");
                    }


                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                SqlConnection connection = new SqlConnection(ConnectionString);
                connection.Open();

                SqlCommand command = new SqlCommand("DELETE FROM Patient WHERE P_ID=@v1", connection);
               // SqlCommand comman = new SqlCommand("DELETE FROM Patient WHERE P_Name=@v2", connection);

                command.Parameters.AddWithValue("@v1", txtPatientId.Text);
               // comman.Parameters.AddWithValue("@v2", txtPatientName.Text);


                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Data Deleted!!!!");
                    loadData();

                }
                else
                {
                    MessageBox.Show("Something went wrong!!");
                }

                connection.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public class User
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
                        P_ID = reader["P_ID"].ToString(),
                        P_Name = reader["P_Name"].ToString(),
                        Contact = Convert.ToInt32(reader["Contact"]),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Address = reader["Address"].ToString(),
                        Gender = reader["Gender"].ToString()
                    };
                    users.Add(user);


                }
                connection.Close();
            }
            listViewPatients.ItemsSource = users;
        }
    }
}
