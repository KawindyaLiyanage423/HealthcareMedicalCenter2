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
    /// Interaction logic for ViewPrescription.xaml
    /// </summary>
    public partial class ViewPrescription : UserControl
    {
        public ViewPrescription()
        {
            InitializeComponent();
        }

        public class PrescriptionCombined
        {
            public string Pres_ID { get; set; }
            public DateTime? Pres_Date { get; set; }
            public string Do_ID { get; set; }
            public string PatientID { get; set; }
            public string MedicationName { get; set; }
            public string Dosage { get; set; }
            public string Instructions { get; set; }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string patientID = txtPatientID.Text.Trim();

            if (string.IsNullOrEmpty(patientID))
            {
                MessageBox.Show("Please enter a valid Patient ID.");
                return;
            }

            LoadPrescriptionData(patientID);
        }

        private void LoadPrescriptionData(string patientID)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            string query = @"
                SELECT 
                    p.Pres_ID, 
                    p.Pres_Date, 
                    p.Do_ID, 
                    p.PatientID, 
                    pd.MedicationName, 
                    pd.Dosage, 
                    pd.Instructions
                FROM Prescription p
                INNER JOIN PrescriptionDetails pd ON p.Pres_ID = pd.PrescriptionID
                WHERE p.PatientID = @PatientID";

            List<PrescriptionCombined> prescriptionData = new List<PrescriptionCombined>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PatientID", patientID);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        prescriptionData.Add(new PrescriptionCombined
                        {
                            Pres_ID = reader["Pres_ID"].ToString(),
                            Pres_Date = reader["Pres_Date"] as DateTime?,
                            Do_ID = reader["Do_ID"].ToString(),
                            PatientID = reader["PatientID"].ToString(),
                            MedicationName = reader["MedicationName"].ToString(),
                            Dosage = reader["Dosage"].ToString(),
                            Instructions = reader["Instructions"].ToString()
                        });
                    }
                }
            }

            lvPrescriptions.ItemsSource = prescriptionData;

            if (prescriptionData.Count == 0)
            {
                MessageBox.Show("No prescriptions found for this Patient ID.");
            }
        }
    }
}
