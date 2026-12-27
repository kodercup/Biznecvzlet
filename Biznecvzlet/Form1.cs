using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Biznecvzlet
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=LAPTOP-2VQTOTJJ\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Список продукции компании";
            this.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            this.Font = new Font("Candara", 12);
            LoadProducts();
        }

        // Метод загрузки данных в таблицу
        public void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Добавили p.ProductTypeId, чтобы знать тип при редактировании
                    string query = @"
                        SELECT p.Id, 
                               p.Article AS 'Артикул', 
                               p.Name AS 'Наименование', 
                               p.ProductTypeId AS 'TypeId',
                               pt.Name AS 'Тип', 
                               p.MinPrice AS 'Мин. стоимость', 
                               p.MainMaterial AS 'Основной материал'
                        FROM Products p
                        JOIN ProductTypes pt ON p.ProductTypeId = pt.Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewProducts.DataSource = dt;

                        // Скрываем технические колонки
                        if (dataGridViewProducts.Columns["Id"] != null)
                            dataGridViewProducts.Columns["Id"].Visible = false;
                        if (dataGridViewProducts.Columns["TypeId"] != null)
                            dataGridViewProducts.Columns["TypeId"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Показать цеха" (для Модуля 4)
        private void btnShowWorkshops_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выделите продукт в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dataGridViewProducts.CurrentRow.Cells["Id"].Value);
            string productName = dataGridViewProducts.CurrentRow.Cells["Наименование"].Value.ToString();

            WorkshopsForm form = new WorkshopsForm(productId, productName);
            form.ShowDialog();
        }

        // Кнопка "Добавить продукт" (для Модуля 3)
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            ProductForm form = new ProductForm();
            // Если форма вернула OK (сохранила), обновляем таблицу
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        // Двойной клик по строке (Редактирование, для Модуля 3)
        private void dataGridViewProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Достаем данные из выделенной строки
                int id = Convert.ToInt32(dataGridViewProducts.Rows[e.RowIndex].Cells["Id"].Value);
                string article = dataGridViewProducts.Rows[e.RowIndex].Cells["Артикул"].Value.ToString();
                int typeId = Convert.ToInt32(dataGridViewProducts.Rows[e.RowIndex].Cells["TypeId"].Value);
                string name = dataGridViewProducts.Rows[e.RowIndex].Cells["Наименование"].Value.ToString();
                decimal price = Convert.ToDecimal(dataGridViewProducts.Rows[e.RowIndex].Cells["Мин. стоимость"].Value);
                string material = dataGridViewProducts.Rows[e.RowIndex].Cells["Основной материал"].Value.ToString();

                // Открываем форму редактирования, передавая все данные
                ProductForm form = new ProductForm(id, article, typeId, name, price, material);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }
    }
}