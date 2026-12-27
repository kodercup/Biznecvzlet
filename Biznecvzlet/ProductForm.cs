using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Biznecvzlet
{
    public partial class ProductForm : Form
    {
        private string connectionString = @"Data Source=LAPTOP-2VQTOTJJ\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;";
        private int? productId = null; 

       
        public ProductForm()
        {
            InitializeComponent();
        }

       
        public ProductForm(int id, string article, int typeId, string name, decimal price, string material)
        {
            InitializeComponent();
            productId = id;
            txtArticle.Text = article;
            cmbProductType.SelectedValue = typeId;
            txtName.Text = name;
            txtPrice.Text = price.ToString();
            txtMaterial.Text = material;
            this.Text = "Редактирование продукции";
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProductTypes();
        }

        private void LoadProductTypes()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Name FROM ProductTypes", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbProductType.DataSource = dt;
                cmbProductType.DisplayMember = "Name";
                cmbProductType.ValueMember = "Id";
            }
          }

        private void btnSave_Click(object sender, EventArgs e)
        {
         
            if (string.IsNullOrWhiteSpace(txtArticle.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                cmbProductType.SelectedValue == null || string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtMaterial.Text))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

         
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Стоимость должна быть положительным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;
                    if (productId == null) 
                    {
                        query = "INSERT INTO Products (Article, Name, ProductTypeId, MinPrice, MainMaterial) VALUES (@Art, @Name, @TypeId, @Price, @Mat)";
                    }
                    else 
                    {
                        query = "UPDATE Products SET Article=@Art, Name=@Name, ProductTypeId=@TypeId, MinPrice=@Price, MainMaterial=@Mat WHERE Id=@Id";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Art", txtArticle.Text);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text);
                        cmd.Parameters.AddWithValue("@TypeId", cmbProductType.SelectedValue);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Mat", txtMaterial.Text);

                        if (productId != null)
                            cmd.Parameters.AddWithValue("@Id", productId);

                        cmd.ExecuteNonQuery();
                    }
                }
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}