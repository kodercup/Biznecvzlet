namespace Biznecvzlet
{
    partial class ProductForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblArticle, lblType, lblName, lblPrice, lblMaterial;
        private System.Windows.Forms.TextBox txtArticle, txtName, txtPrice, txtMaterial;
        private System.Windows.Forms.ComboBox cmbProductType;
        private System.Windows.Forms.Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblArticle = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblMaterial = new System.Windows.Forms.Label();
            this.txtArticle = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.cmbProductType = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
          
            this.lblArticle.AutoSize = true;
            this.lblArticle.Location = new System.Drawing.Point(30, 30);
            this.lblArticle.Name = "lblArticle";
            this.lblArticle.Size = new System.Drawing.Size(106, 29);
            this.lblArticle.TabIndex = 0;
            this.lblArticle.Text = "Артикул:";
         
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(30, 70);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(159, 29);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Тип продукта:";
          
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(30, 110);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(174, 29);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Наименование:";
          
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(30, 150);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(185, 29);
            this.lblPrice.TabIndex = 6;
            this.lblPrice.Text = "Мин. стоимость:";
         
            this.lblMaterial.AutoSize = true;
            this.lblMaterial.Location = new System.Drawing.Point(30, 190);
            this.lblMaterial.Name = "lblMaterial";
            this.lblMaterial.Size = new System.Drawing.Size(228, 29);
            this.lblMaterial.TabIndex = 8;
            this.lblMaterial.Text = "Основной материал:";
          
            this.txtArticle.Location = new System.Drawing.Point(220, 27);
            this.txtArticle.Name = "txtArticle";
            this.txtArticle.Size = new System.Drawing.Size(200, 37);
            this.txtArticle.TabIndex = 1;
            
            this.txtName.Location = new System.Drawing.Point(220, 107);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 37);
            this.txtName.TabIndex = 5;
           
            this.txtPrice.Location = new System.Drawing.Point(220, 147);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(200, 37);
            this.txtPrice.TabIndex = 7;
           
            this.txtMaterial.Location = new System.Drawing.Point(220, 187);
            this.txtMaterial.Name = "txtMaterial";
            this.txtMaterial.Size = new System.Drawing.Size(200, 37);
            this.txtMaterial.TabIndex = 9;
           
            this.cmbProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductType.Location = new System.Drawing.Point(220, 67);
            this.cmbProductType.Name = "cmbProductType";
            this.cmbProductType.Size = new System.Drawing.Size(200, 37);
            this.cmbProductType.TabIndex = 3;
          
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(92)))), ((int)(((byte)(189)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(220, 240);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
           
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(350, 240);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(70, 40);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
          
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(480, 310);
            this.Controls.Add(this.lblArticle);
            this.Controls.Add(this.txtArticle);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbProductType);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblMaterial);
            this.Controls.Add(this.txtMaterial);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Candara", 12F);
            this.Name = "ProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление продукции";
            this.Load += new System.EventHandler(this.ProductForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}