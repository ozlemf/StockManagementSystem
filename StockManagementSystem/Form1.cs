using System;
using System.Data;
using System.Data.SqlClient; // SQL Kütüphanesi
using System.Windows.Forms;

namespace StockManagementSystem
{
    public partial class Form1 : Form
    {
        // Connection String: Veritabanına bağlanacak anahtar
        string connectionString = @"Server=localhost\SQLEXPRESS01;Database=StockERPDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStockReport();

            // TABLO GÖRÜNÜM AYARI
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbType.Items.Count > 0) cmbType.SelectedIndex = 0;
        }

        // SP kullanarak verileri çeken fonksiyon
        private void LoadStockReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // SQL'de yazdığımız Stored Procedure'ü çağırıyoruz
                    SqlCommand cmd = new SqlCommand("sp_GetProductStockReport", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvStock.DataSource = dt; // Veriyi ızgaraya bağla
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Butona basınca çalışacak fonksiyon
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Basit Validasyon (Boş mu diye kontrol)
            if (string.IsNullOrEmpty(txtProductId.Text) || string.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("Please fill all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Doğrudan Tabloya INSERT atıyouz
                    // Geri kalan her şeyi SQL Trigger (trg_UpdateStock) halledecek
                    string query = @"INSERT INTO StockMovements (ProductID, MovementType, Quantity, Description) 
                                     VALUES (@pId, @pType, @pQty, @pDesc)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pId", int.Parse(txtProductId.Text));
                    cmd.Parameters.AddWithValue("@pType", cmbType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@pQty", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@pDesc", txtDescription.Text);

                    cmd.ExecuteNonQuery(); // Sorguyu çalıştır

                    MessageBox.Show("Transaction Successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Listeyi yenile ki güncel stoğu görelim
                    LoadStockReport();
                    ClearInputs();
                }
            }
            catch (SqlException ex)
            {
                // SQL Trigger'dan gelen hatayı yakalar (Örn: Yetersiz Stok)
                // Hata kodunu (Class 16) mesaj kutusu olarak gösterir
                MessageBox.Show("SQL Error: " + ex.Message, "Database Logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("General Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtProductId.Clear();
            txtQuantity.Clear();
            txtDescription.Clear();
        }
    }
}