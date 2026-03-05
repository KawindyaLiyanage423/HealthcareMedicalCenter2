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
using System.Net;
using System.Net.Mail;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace HealthcareMedicalCenter2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtUsername.Text == "doctor" && txtPassword.Password == "doctor")
                {
                    DoctorDashboard menu = new DoctorDashboard();
                   
                    menu.Show();
                    this.Hide();
                    NotifyLowStock();
                }
                else if (txtUsername.Text == "pharmacist" && txtPassword.Password == "pharmacist")
                {
                    PharamcistDashboard menu = new PharamcistDashboard();
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    txtError.Text = "Check you username and password";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public class Medication
        {
            public string M_Name { get; set; }
            public int QuantitQty_in_Stocky { get; set; }
        }

        public List<Medication> GetLowStockMedications()
        {
            List<Medication> medications = new List<Medication>();
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            string query = "SELECT M_Name, Qty_in_Stock FROM Medication WHERE Qty_in_Stock < 10";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    medications.Add(new Medication
                    {
                        M_Name = reader["M_Name"].ToString(),
                        QuantitQty_in_Stocky = Convert.ToInt32(reader["Qty_in_Stock"])
                    });
                }
                connection.Close();
            }
            return medications;
        }

        private void NotifyLowStock()
        {
            var medications = GetLowStockMedications();

            if (medications.Count == 0)
            {
                
                return;
            }

            
            string phoneNumber = "+94779290030"; //This is user number
            SmsService smsService = new SmsService();

            foreach (var medication in medications)
            {
                string message = $"Medication '{medication.M_Name}' is running low with only {medication.QuantitQty_in_Stocky} units left.";
                smsService.SendSms(phoneNumber, message);
            }

            MessageBox.Show("Notifications sent for low-stock medications.");
        }

        public class SmsService
        {
            private const string accountSid = "ACac7c83e9245d40d4d387e5154f110424"; // Replace with your Twilio Account SID
            private const string authToken = "cc1e63832aeadb48810f7541a12c363a";   // Replace with your Twilio Auth Token
            private const string fromPhoneNumber = "+17756289593"; // Replace with your Twilio phone number

            public SmsService()
            {
                TwilioClient.Init(accountSid, authToken);
            }

            public void SendSms(string toPhoneNumber, string message)
            {
                var messageResource = MessageResource.Create(
                    body: message,
                    from: new Twilio.Types.PhoneNumber(fromPhoneNumber),
                    to: new Twilio.Types.PhoneNumber(toPhoneNumber)
                );

                Console.WriteLine($"Message sent: {messageResource.Sid}");
            }
        }

    }
}
