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
using System.Windows.Shapes;

namespace HealthcareMedicalCenter2
{
    /// <summary>
    /// Interaction logic for PharamcistDashboard.xaml
    /// </summary>
    public partial class PharamcistDashboard : Window
    {

        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

        public PharamcistDashboard()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void btnManagePatients_Click(object sender, RoutedEventArgs e)
        {
            CC.Content = new ManagePaatients();
        }

        private void btnManageInventory_Click(object sender, RoutedEventArgs e)
        {
            CC.Content = new ManageInventory();
        }

        private void btnManageSuppliers_Click(object sender, RoutedEventArgs e)
        {
            CC.Content = new ManageSuppliers();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Hide();
        }

        private void btnBill_Click(object sender, RoutedEventArgs e)
        {
            CC.Content = new PatientBill();
        }

        private void btnViewPrescription_Click(object sender, RoutedEventArgs e)
        {
            CC.Content = new ViewPrescription();
        }


        private void LoadDashboardData()
        {
            try
            {
                // Fetching the data
                string mostSoldMedicine = GetMostSoldMedicine();
                string lowestSaleMedicine = GetLowestSaleMedicine();
                int totalPatients = GetTotalRegisteredPatients();

                // Setting the data into UI components
                MostSoldMedicationTextBlock.Text = mostSoldMedicine;
                TotalIncomeTextBlock.Text = lowestSaleMedicine;
                TotalRegisteredPatients.Text = totalPatients.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetMostSoldMedicine()
        {
            string query = @"
                SELECT TOP 1 
                    m.M_Name 
                FROM 
                    Medication m
                JOIN 
                    BillDetails bd ON m.M_ID = bd.ProductID
                GROUP BY 
                    m.M_Name
                ORDER BY 
                    SUM(bd.Quantity) DESC;";

            return ExecuteScalarQuery(query) ?? "No Data";
        }

        private string GetLowestSaleMedicine()
        {
            string query = @"
                SELECT TOP 1 
                    m.M_Name 
                FROM 
                    Medication m
                JOIN 
                    BillDetails bd ON m.M_ID = bd.ProductID
                GROUP BY 
                    m.M_Name
                ORDER BY 
                    SUM(bd.Quantity) ASC;";

            return ExecuteScalarQuery(query) ?? "No Data";
        }


        private int GetTotalRegisteredPatients()
        {
            string query = "SELECT COUNT(*) FROM Patient;";
            string result = ExecuteScalarQuery(query);
            return int.TryParse(result, out int count) ? count : 0;
        }

        private string ExecuteScalarQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    var result = command.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }
    }
}
