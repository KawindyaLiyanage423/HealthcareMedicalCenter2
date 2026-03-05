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
    /// Interaction logic for ManageInventory.xaml
    /// </summary>
    public partial class ManageInventory : UserControl
    {
        public ManageInventory()
        {
            InitializeComponent();
            loadData();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtMedicationId.Text == "" || txtMedicationName.Text == "" || txtQuantity.Text == "" || datePickerMfd.SelectedDate == null || datePickerExp.SelectedDate == null || txtPricePerUnit.Text == "")
                {
                    MessageBox.Show("Please enter values");
                }
                else
                {
                    String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                    SqlConnection connection = new SqlConnection(ConnectionString);
                    connection.Open();

                    SqlCommand command = new SqlCommand("INSERT INTO Medication values (@v1,@v2,@v3,@v4,@v5,@v6)", connection);

                    command.Parameters.AddWithValue("@v1", txtMedicationId.Text);
                    command.Parameters.AddWithValue("@v2", txtMedicationName.Text);
                    command.Parameters.AddWithValue("@v3", Int32.Parse(txtQuantity.Text));
                    command.Parameters.AddWithValue("@v4", datePickerMfd.SelectedDate.Value);
                    command.Parameters.AddWithValue("@v5", datePickerExp.SelectedDate.Value);
                    command.Parameters.AddWithValue("@v6", float.Parse(txtPricePerUnit.Text));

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
                if (txtMedicationId.Text == "")
                {
                    MessageBox.Show("Please enter MedicationID");
                }
                else
                {
                    String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
                    SqlConnection connection = new SqlConnection(ConnectionString);
                    connection.Open();

                    SqlCommand command = new SqlCommand("UPDATE Medication SET M_Name=@v2,Qty_in_Stock=@v3,Manufacture_Date=@v4,Expire_Date=@v5,Price_Per_Unit=@v6 WHERE M_ID=@v1", connection);

                    command.Parameters.AddWithValue("@v1", txtMedicationId.Text);
                    command.Parameters.AddWithValue("@v2", txtMedicationName.Text);
                    command.Parameters.AddWithValue("@v3", Int32.Parse(txtQuantity.Text));
                    command.Parameters.AddWithValue("@v4", datePickerMfd.SelectedDate.Value);
                    command.Parameters.AddWithValue("@v5", datePickerExp.SelectedDate.Value);
                    command.Parameters.AddWithValue("@v6", float.Parse(txtPricePerUnit.Text));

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

                SqlCommand command = new SqlCommand("DELETE FROM Medication WHERE M_ID=@v1", connection);
                SqlCommand comman = new SqlCommand("DELETE FROM Medication WHERE M_Name=@v2", connection);

                command.Parameters.AddWithValue("@v1", txtMedicationId.Text);
                comman.Parameters.AddWithValue("@v2", txtMedicationName.Text);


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
            public string M_ID { get; set; }
            public string M_Name { get; set; }
            public int Qty_in_Stock { get; set; }
            public DateTime Manufacture_Date { get; set; }
            public DateTime Expire_Date { get; set; }
            public float Price_Per_Unit {  get; set; } 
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
            MedicationList.ItemsSource = users;
        }
    }
}
