namespace TugasAkhir.View
{
    partial class DataDiri
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataDiri));
            this.HeaderDataDiri = new System.Windows.Forms.Label();
            this.labelNama = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelNoTelp = new System.Windows.Forms.Label();
            this.textBoxNama = new System.Windows.Forms.TextBox();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.textBoxNoTelp = new System.Windows.Forms.TextBox();
            this.Informasi = new System.Windows.Forms.Label();
            this.Batal = new System.Windows.Forms.Button();
            this.Konfirmasi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // HeaderDataDiri
            // 
            this.HeaderDataDiri.AutoSize = true;
            this.HeaderDataDiri.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HeaderDataDiri.Location = new System.Drawing.Point(200, 30);
            this.HeaderDataDiri.Name = "HeaderDataDiri";
            this.HeaderDataDiri.Size = new System.Drawing.Size(401, 42);
            this.HeaderDataDiri.TabIndex = 3;
            this.HeaderDataDiri.Text = "KONFIRMASI PESANAN";
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNama.Location = new System.Drawing.Point(123, 359);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(89, 29);
            this.labelNama.TabIndex = 4;
            this.labelNama.Text = "Nama :";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.Location = new System.Drawing.Point(126, 403);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(86, 29);
            this.labelEmail.TabIndex = 5;
            this.labelEmail.Text = "Email :";
            // 
            // labelNoTelp
            // 
            this.labelNoTelp.AutoSize = true;
            this.labelNoTelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNoTelp.Location = new System.Drawing.Point(99, 447);
            this.labelNoTelp.Name = "labelNoTelp";
            this.labelNoTelp.Size = new System.Drawing.Size(113, 29);
            this.labelNoTelp.TabIndex = 6;
            this.labelNoTelp.Text = "No Telp :";
            // 
            // textBoxNama
            // 
            this.textBoxNama.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNama.Location = new System.Drawing.Point(218, 359);
            this.textBoxNama.Name = "textBoxNama";
            this.textBoxNama.Size = new System.Drawing.Size(312, 35);
            this.textBoxNama.TabIndex = 7;
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEmail.Location = new System.Drawing.Point(218, 403);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(312, 35);
            this.textBoxEmail.TabIndex = 8;
            this.textBoxEmail.TextChanged += new System.EventHandler(this.textBoxEmail_TextChanged);
            // 
            // textBoxNoTelp
            // 
            this.textBoxNoTelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNoTelp.Location = new System.Drawing.Point(218, 447);
            this.textBoxNoTelp.Name = "textBoxNoTelp";
            this.textBoxNoTelp.Size = new System.Drawing.Size(312, 35);
            this.textBoxNoTelp.TabIndex = 9;
            // 
            // Informasi
            // 
            this.Informasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Informasi.AutoSize = true;
            this.Informasi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Informasi.Location = new System.Drawing.Point(54, 89);
            this.Informasi.Name = "Informasi";
            this.Informasi.Size = new System.Drawing.Size(692, 203);
            this.Informasi.TabIndex = 10;
            this.Informasi.Text = resources.GetString("Informasi.Text");
            this.Informasi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Informasi.Click += new System.EventHandler(this.Informasi_Click);
            // 
            // Batal
            // 
            this.Batal.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Batal.Location = new System.Drawing.Point(560, 427);
            this.Batal.Name = "Batal";
            this.Batal.Size = new System.Drawing.Size(189, 40);
            this.Batal.TabIndex = 11;
            this.Batal.Text = "Batal";
            this.Batal.UseVisualStyleBackColor = true;
            this.Batal.Click += new System.EventHandler(this.Batal_Click);
            // 
            // Konfirmasi
            // 
            this.Konfirmasi.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Konfirmasi.Location = new System.Drawing.Point(560, 377);
            this.Konfirmasi.Name = "Konfirmasi";
            this.Konfirmasi.Size = new System.Drawing.Size(189, 40);
            this.Konfirmasi.TabIndex = 12;
            this.Konfirmasi.Text = "Konfirmasi";
            this.Konfirmasi.UseVisualStyleBackColor = true;
            // 
            // DataDiri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 514);
            this.Controls.Add(this.Konfirmasi);
            this.Controls.Add(this.Batal);
            this.Controls.Add(this.Informasi);
            this.Controls.Add(this.textBoxNoTelp);
            this.Controls.Add(this.textBoxEmail);
            this.Controls.Add(this.textBoxNama);
            this.Controls.Add(this.labelNoTelp);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.labelNama);
            this.Controls.Add(this.HeaderDataDiri);
            this.Name = "DataDiri";
            this.Text = "DataDiri";
            this.Load += new System.EventHandler(this.DataDiri_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label HeaderDataDiri;
        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelNoTelp;
        private System.Windows.Forms.TextBox textBoxNama;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.TextBox textBoxNoTelp;
        private System.Windows.Forms.Label Informasi;
        private System.Windows.Forms.Button Batal;
        private System.Windows.Forms.Button Konfirmasi;
    }
}