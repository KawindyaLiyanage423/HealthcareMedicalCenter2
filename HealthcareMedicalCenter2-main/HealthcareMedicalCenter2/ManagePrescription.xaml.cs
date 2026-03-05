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
    /// Interaction logic for ManagePrescription.xaml
    /// </summary>
    public partial class ManagePrescription : UserControl
    {
        public ManagePrescription()
        {
            InitializeComponent();
            LoadPatientsAndDoctors();
        }

        public class MedicineDetail
        {
            public string MedicationName { get; set; }
            public string Dosage { get; set; }
            public string Instructions { get; set; }
        }

        private List<MedicineDetail> prescriptionDetails = new List<MedicineDetail>();



        // Load Patients and Doctors into ComboBoxes
        private void LoadPatientsAndDoctors()
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

            // Load Patients
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string patientQuery = "SELECT P_ID, P_Name FROM Patient";

                    SqlCommand patientCommand = new SqlCommand(patientQuery, connection);
                    SqlDataReader patientReader = patientCommand.ExecuteReader();

                    List<string> patients = new List<string>();
                    while (patientReader.Read())
                    {
                        string patient = patientReader["P_ID"].ToString();
                        
                        patients.Add(patient);
                    }
                    patientReader.Close();

                    cboPatients.ItemsSource = patients; // Bind to ComboBox
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}");
            }
            //load Doctors
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string doctorQuery = "SELECT D_ID, D_Name FROM Doctor";

                    SqlCommand doctorCommand = new SqlCommand(doctorQuery, connection);
                    SqlDataReader doctorReader = doctorCommand.ExecuteReader();

                    List<string> doctors = new List<string>();
                    while (doctorReader.Read())
                    {
                        string doctor = doctorReader["D_ID"].ToString();
                        
                        doctors.Add(doctor);
                    }
                    doctorReader.Close();

                    cboDoctors.ItemsSource = doctors; // Bind to ComboBox
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}");
            }

        }

        private void btnAddMedicine_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtMedicineName.Text) || string.IsNullOrWhiteSpace(txtDosage.Text) || string.IsNullOrWhiteSpace(txtInstructions.Text))
            {
                MessageBox.Show("Please fill in all fields before adding the medicine.");
                return;
            }

            // Add medicine to the list
            var medicine = new MedicineDetail
            {
                MedicationName = txtMedicineName.Text,
                Dosage = txtDosage.Text,
                Instructions = txtInstructions.Text
            };
            prescriptionDetails.Add(medicine);

            // Refresh the ListView
            lvMedicines.ItemsSource = null;
            lvMedicines.ItemsSource = prescriptionDetails;

            // Clear input fields
            txtMedicineName.Clear();
            txtDosage.Clear();
            txtInstructions.Clear();

        }

        private void btnAddMedicine_Copy_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (cboPatients.SelectedItem == null || cboDoctors.SelectedItem == null || !dpPrescriptionDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Please fill in all prescription details before saving.");
                return;
            }

            if (!prescriptionDetails.Any())
            {
                MessageBox.Show("Please add at least one medicine before saving the prescription.");
                return;
            }

            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Generate a unique ID for the Prescription
                string prescriptionID = Guid.NewGuid().ToString();

                var doctorID = cboDoctors.SelectedItem.ToString().Split('-')[0].Trim();
                var patientID = cboPatients.SelectedItem.ToString().Split('-')[0].Trim();

                // Insert into Prescription table
                SqlCommand prescriptionCommand = new SqlCommand(
                    "INSERT INTO Prescription (Pres_ID, Pres_Date, Do_ID,PatientID) " +
                    "VALUES (@PrescriptionID, @PrescriptionDate, @DoctorID, @PatientID )", connection);
                prescriptionCommand.Parameters.AddWithValue("@PrescriptionID", prescriptionID);
                prescriptionCommand.Parameters.AddWithValue("@PrescriptionDate", dpPrescriptionDate.SelectedDate.Value);
                prescriptionCommand.Parameters.AddWithValue("@DoctorID", cboDoctors.SelectedItem.ToString());
                prescriptionCommand.Parameters.AddWithValue("@PatientID", cboPatients.SelectedItem.ToString());



                prescriptionCommand.ExecuteNonQuery();

                // Insert into PrescriptionDetails table
                foreach (var detail in prescriptionDetails)
                {
                    string detailID = Guid.NewGuid().ToString(); // Generate unique ID for each detail

                    SqlCommand detailCommand = new SqlCommand(
                        "INSERT INTO PrescriptionDetails (PrescriptionDetailID, PrescriptionID, MedicationName, Dosage, Instructions) " +
                        "VALUES (@PrescriptionDetailID, @PrescriptionID, @MedicationName, @Dosage, @Instructions)", connection);
                    detailCommand.Parameters.AddWithValue("@PrescriptionDetailID", detailID);
                    detailCommand.Parameters.AddWithValue("@PrescriptionID", prescriptionID);
                    detailCommand.Parameters.AddWithValue("@MedicationName", detail.MedicationName);
                    detailCommand.Parameters.AddWithValue("@Dosage", detail.Dosage);
                    detailCommand.Parameters.AddWithValue("@Instructions", detail.Instructions);

                    detailCommand.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Prescription saved successfully!");

            // Clear the UI
            prescriptionDetails.Clear();
            lvMedicines.ItemsSource = null;
            cboPatients.SelectedIndex = -1;
            cboDoctors.SelectedIndex = -1;
            dpPrescriptionDate.SelectedDate = null;

        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {

            txtMedicineName.Clear();
            txtDosage.Clear();
            txtInstructions.Clear();

        }
    }
   

}
