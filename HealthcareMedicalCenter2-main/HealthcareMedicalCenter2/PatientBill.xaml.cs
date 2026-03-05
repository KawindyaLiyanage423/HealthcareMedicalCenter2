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
    /// Interaction logic for PatientBill.xaml
    /// </summary>
    public partial class PatientBill : UserControl
    {

        private List<BillDetail> billDetails = new List<BillDetail>();
        private float totalAmount = 0;

        public PatientBill()
        {
            InitializeComponent();
            LoadProducts();

        }

        public class Medication
        {
            public string M_ID { get; set; }
            public string M_Name { get; set; }
            public float Price_Per_Unit { get; set; }
            public int Qty_in_Stock { get; set; }

        }

        public class BillDetail
        {
            public string ProductID { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public float SubTotal { get; set; }
        }

        private void LoadProducts()
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
            string query = "SELECT * FROM Medication";

            List<Medication> products = new List<Medication>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Medication
                    {
                        M_ID = reader["M_ID"].ToString(),
                        M_Name = reader["M_Name"].ToString(),
                        Price_Per_Unit = Convert.ToSingle(reader["Price_Per_Unit"]),
                        Qty_in_Stock = Convert.ToInt32(reader["Qty_in_Stock"])
                    });
                }
            }

            dgMedication.ItemsSource = products;
        }

        private void btnAddToBill_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = (Medication)dgMedication.SelectedItem;

            if (selectedProduct != null)
            {
                int quantity = int.Parse(txtQuantity.Text);
                if (quantity > selectedProduct.Qty_in_Stock)
                {
                    MessageBox.Show("Not enough stock!");
                    return;
                }

                float subTotal = quantity * selectedProduct.Price_Per_Unit;
                totalAmount += subTotal;



                billDetails.Add(new BillDetail
                {
                    ProductID = selectedProduct.M_ID,
                    ProductName = selectedProduct.M_Name,
                    Quantity = quantity,
                    SubTotal = subTotal
                });

                lvBillSummary.ItemsSource = null;
                lvBillSummary.ItemsSource = billDetails;

                lblTotalAmount.Text = "Total Amount: " + totalAmount.ToString("F2");


            }
            else
            {
                MessageBox.Show("Please select a product.");
            }

        }

        private void btnGenarateBill_Click(object sender, RoutedEventArgs e)
        {
            string customerName = txtPatientName.Text;

            if (string.IsNullOrWhiteSpace(customerName) || billDetails.Count == 0)
            {
                MessageBox.Show("Enter Patient details and add products to the bill.");
                return;
            }

            SaveBillToDatabase(customerName);
            LoadProducts();
            MessageBox.Show("Bill generated successfully!");
        }

        private void SaveBillToDatabase(string customerName)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\OMANTHA\\Documents\\Medicine.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Insert into Bills table
                SqlCommand billCommand = new SqlCommand("INSERT INTO Patient_Bill (Patient_Name, Bill_Amount, Bill_Date) OUTPUT INSERTED.Bill_ID VALUES (@CustomerName, @TotalAmount, @BillDate)", connection);
                billCommand.Parameters.AddWithValue("@CustomerName", customerName);
                billCommand.Parameters.AddWithValue("@TotalAmount", totalAmount);
                billCommand.Parameters.AddWithValue("@BillDate", DateTime.Now);
                int Bill_ID = (int)billCommand.ExecuteScalar();

                

                // Insert into BillDetails table
                foreach (var detail in billDetails)
                {
                    SqlCommand detailCommand = new SqlCommand("INSERT INTO BillDetails (BillID, ProductID, Quantity, SubTotal) VALUES (@BillID, @ProductID, @Quantity, @SubTotal)", connection);
                    detailCommand.Parameters.AddWithValue("@BillID", Bill_ID);
                    detailCommand.Parameters.AddWithValue("@ProductID", detail.ProductID);
                    detailCommand.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    detailCommand.Parameters.AddWithValue("@SubTotal", detail.SubTotal);
                    detailCommand.ExecuteNonQuery();

                    // Update stock
                    SqlCommand updateStockCommand = new SqlCommand("UPDATE Medication SET Qty_in_Stock = Qty_in_Stock - @Quantity WHERE M_ID = @ProductID", connection);
                    updateStockCommand.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    updateStockCommand.Parameters.AddWithValue("@ProductID", detail.ProductID);
                    updateStockCommand.ExecuteNonQuery();
                }
            }
        }

        private void btnPrintBill_Click(object sender, RoutedEventArgs e)
        {
            
                FlowDocument flowDoc = new FlowDocument();
                flowDoc.PagePadding = new Thickness(20);

                // Add Title
                Paragraph title = new Paragraph(new Run("Customer Bill"));
                title.FontSize = 18;
                title.FontWeight = FontWeights.Bold;
                title.TextAlignment = TextAlignment.Center;
                flowDoc.Blocks.Add(title);

                // Add Customer Details
                Paragraph customerInfo = new Paragraph(new Run($"Customer Name: {txtPatientName.Text}\nDate: {DateTime.Now}\n"));
                customerInfo.Margin = new Thickness(0, 10, 0, 10);
                flowDoc.Blocks.Add(customerInfo);

                // Add Bill Details
                Table billTable = new Table();
                billTable.CellSpacing = 5;
                billTable.Columns.Add(new TableColumn { Width = new GridLength(200) });
                billTable.Columns.Add(new TableColumn { Width = new GridLength(100) });
                billTable.Columns.Add(new TableColumn { Width = new GridLength(100) });

                TableRowGroup tableRows = new TableRowGroup();

                // Add table header
                TableRow headerRow = new TableRow();
                headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Product Name"))) { FontWeight = FontWeights.Bold });
                headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Quantity"))) { FontWeight = FontWeights.Bold });
                headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Subtotal"))) { FontWeight = FontWeights.Bold });
                tableRows.Rows.Add(headerRow);

                // Add product rows
                foreach (var detail in billDetails)
                {
                    TableRow row = new TableRow();
                    row.Cells.Add(new TableCell(new Paragraph(new Run(detail.ProductName))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(detail.Quantity.ToString()))));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(detail.SubTotal.ToString("C")))));
                    tableRows.Rows.Add(row);
                }

                // Add total amount row
                TableRow totalRow = new TableRow();
                totalRow.Cells.Add(new TableCell(new Paragraph(new Run("Total"))) { FontWeight = FontWeights.Bold });
                totalRow.Cells.Add(new TableCell(new Paragraph(new Run(""))));
                totalRow.Cells.Add(new TableCell(new Paragraph(new Run(totalAmount.ToString("C")))) { FontWeight = FontWeights.Bold });
                tableRows.Rows.Add(totalRow);

                billTable.RowGroups.Add(tableRows);
                flowDoc.Blocks.Add(billTable);

                // Print the document
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintDocument(((IDocumentPaginatorSource)flowDoc).DocumentPaginator, "Customer Bill");
                }
            

        }
    }
}
