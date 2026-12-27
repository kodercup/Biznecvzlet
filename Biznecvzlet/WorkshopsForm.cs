using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Biznecvzlet 
{
    public partial class WorkshopsForm : Form
    {
        private int currentProductId;
        private string productName;

        public WorkshopsForm(int productId, string prodName)
        {
            InitializeComponent();
            currentProductId = productId;
            productName = prodName;
        }

        private void WorkshopsForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Цеха для продукции: {productName}";
            this.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            this.Font = new Font("Candara", 12);

            dataGridViewWorkshops.BackgroundColor = Color.White;
            dataGridViewWorkshops.DefaultCellStyle.Font = new Font("Candara", 12);
            dataGridViewWorkshops.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewWorkshops.ReadOnly = true;
            dataGridViewWorkshops.AllowUserToAddRows = false;
            dataGridViewWorkshops.RowHeadersVisible = false;

            LoadWorkshops();
        }

        private void LoadWorkshops()
        {
            //  СТРОКА ПОДКЛЮЧЕНИЯ
            string connectionString = @"Data Source=LAPTOP-2VQTOTJJ\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT w.Name AS 'Название цеха', 
                               w.WorkersCount AS 'Кол-во человек', 
                               pw.TimeSpent AS 'Время (мин)'
                        FROM Workshops w
                        JOIN ProductWorkshops pw ON w.Id = pw.WorkshopId
                        WHERE pw.ProductId = @ProductId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", currentProductId);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewWorkshops.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}