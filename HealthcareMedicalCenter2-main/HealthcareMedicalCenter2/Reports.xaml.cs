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
    /// Interaction logic for Reports.xaml
    /// </summary>
    public partial class Reports : UserControl
    {
        public Reports()
        {
            InitializeComponent();
        }

        public class BillRecord
        {
            public DateTime BillDate { get; set; }
            public double TotalAmount { get; set; }
        }

        public List<BillRecord> GetIncomeByDateRange(DateTime startDate, DateTime endDate)
        {
            List<BillRecord> bills = new List<BillRecord>();

            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            string query = "SELECT Bill_Date, SUM(Bill_Amount) AS Total_Amount " +
                           "FROM dbo.Patient_Bill " +
                           "WHERE Bill_Date BETWEEN @StartDate AND @EndDate " +
                           "GROUP BY Bill_Date " +
                           "ORDER BY Bill_Date";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StartDate", startDate);
                command.Parameters.AddWithValue("@EndDate", endDate);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    bills.Add(new BillRecord
                    {
                        BillDate = Convert.ToDateTime(reader["Bill_Date"]),
                        TotalAmount = Convert.ToDouble(reader["Total_Amount"])
                    });
                }
                connection.Close();
            }

            return bills;

        }

        private void btnShowIncomeReport_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select both start and end dates.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime endDate = EndDatePicker.SelectedDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Start date cannot be after end date.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            List<BillRecord> incomeData = GetIncomeByDateRange(startDate, endDate);

            if (incomeData.Count == 0)
            {
                MessageBox.Show("No records found for the selected date range.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                IncomeListView.ItemsSource = null;
                TotalAmountText.Text = "Total: $0.00";
            }
            else
            {
                IncomeListView.ItemsSource = incomeData;

                // Calculate the total amount
                double totalAmount = incomeData.Sum(bill => bill.TotalAmount);
                TotalAmountText.Text = $"Total: Rs {totalAmount:F2}";
            }
        }
    }
}
