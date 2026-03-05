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
    /// Interaction logic for ManageSuppliers.xaml
    /// </summary>
    public partial class ManageSuppliers : UserControl
    {
        public ManageSuppliers()
        {
            InitializeComponent();
            loadData();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtSupplierId.Text == "" || txtSupplierName.Text == "" || txtContactNo.Text == "" || txtAddress.Text == "")
                {
                    MessageBox.Show("Fill All The TextBoxes");
                }
                else
                {
                    String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                    SqlConnection connection = new SqlConnection(ConnectionString);
                    connection.Open();

                    SqlCommand command = new SqlCommand("INSERT INTO Supplier values(@v1,@v2,@v3,@v4)", connection);

                    command.Parameters.AddWithValue("@v1", txtSupplierId.Text);
                    command.Parameters.AddWithValue("@v2", txtSupplierName.Text);
                    command.Parameters.AddWithValue("@v3", Int64.Parse(txtContactNo.Text));
                    command.Parameters.AddWithValue("@v4", txtAddress.Text);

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

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtSupplierId.Text == "")
                {
                    MessageBox.Show("Please enter Supplier id");
                }
                else
                {
                    String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                    SqlConnection connection = new SqlConnection(ConnectionString);
                    connection.Open();

                    SqlCommand command = new SqlCommand("UPDATE Supplier SET S_Name=@v2,S_Contact=@v3,S_Address=@v4 WHERE S_ID=@v1", connection);

                    command.Parameters.AddWithValue("@v1", txtSupplierId.Text);
                    command.Parameters.AddWithValue("@v2", txtSupplierName.Text);
                    command.Parameters.AddWithValue("@v3", Int64.Parse(txtContactNo.Text));
                    command.Parameters.AddWithValue("@v4", txtAddress.Text);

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

                SqlCommand command = new SqlCommand("DELETE FROM Supplier WHERE S_ID=@v1", connection);
                SqlCommand comman = new SqlCommand("DELETE FROM Supplier WHERE S_Name=@v2", connection);

                command.Parameters.AddWithValue("@v1", txtSupplierId.Text);
                comman.Parameters.AddWithValue("@v2", txtSupplierName.Text);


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
            suppliersList.ItemsSource = users;
        }
    }
}
