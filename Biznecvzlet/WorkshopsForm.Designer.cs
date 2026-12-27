namespace Biznecvzlet
{
    partial class WorkshopsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewWorkshops;
        private System.Windows.Forms.Button btnBack;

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
            this.dataGridViewWorkshops = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWorkshops)).BeginInit();
            this.SuspendLayout();

          
            this.dataGridViewWorkshops.AllowUserToAddRows = false;
            this.dataGridViewWorkshops.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewWorkshops.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewWorkshops.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewWorkshops.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewWorkshops.Location = new System.Drawing.Point(30, 30);
            this.dataGridViewWorkshops.Name = "dataGridViewWorkshops";
            this.dataGridViewWorkshops.ReadOnly = true;
            this.dataGridViewWorkshops.RowHeadersVisible = false;
            this.dataGridViewWorkshops.Size = new System.Drawing.Size(500, 300);
            this.dataGridViewWorkshops.TabIndex = 0;

            // btnBack
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.ColorTranslator.FromHtml("#355CBD");
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(380, 350);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 40);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

           
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            this.ClientSize = new System.Drawing.Size(560, 420);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dataGridViewWorkshops);
            this.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "WorkshopsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Список цехов";
            this.Load += new System.EventHandler(this.WorkshopsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWorkshops)).EndInit();
            this.ResumeLayout(false);
        }
    }
}