namespace TugasAkhir.View
{
    partial class JadwalTayang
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
            this.HeaderJadwalTayang = new System.Windows.Forms.Label();
            this.FotoSampul = new System.Windows.Forms.PictureBox();
            this.DataJadwalTayang = new System.Windows.Forms.DataGridView();
            this.JudulFilm = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Konfirmasi = new System.Windows.Forms.Button();
            this.Batal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.FotoSampul)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataJadwalTayang)).BeginInit();
            this.SuspendLayout();
            // 
            // HeaderJadwalTayang
            // 
            this.HeaderJadwalTayang.AutoSize = true;
            this.HeaderJadwalTayang.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HeaderJadwalTayang.Location = new System.Drawing.Point(246, 26);
            this.HeaderJadwalTayang.Name = "HeaderJadwalTayang";
            this.HeaderJadwalTayang.Size = new System.Drawing.Size(308, 42);
            this.HeaderJadwalTayang.TabIndex = 3;
            this.HeaderJadwalTayang.Text = "JADWAL TAYANG";
            this.HeaderJadwalTayang.Click += new System.EventHandler(this.HeaderBookingKursi_Click);
            // 
            // FotoSampul
            // 
            this.FotoSampul.Location = new System.Drawing.Point(63, 124);
            this.FotoSampul.Name = "FotoSampul";
            this.FotoSampul.Size = new System.Drawing.Size(210, 280);
            this.FotoSampul.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.FotoSampul.TabIndex = 4;
            this.FotoSampul.TabStop = false;
            this.FotoSampul.Click += new System.EventHandler(this.FotoSampul_Click);
            // 
            // DataJadwalTayang
            // 
            this.DataJadwalTayang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataJadwalTayang.Location = new System.Drawing.Point(306, 218);
            this.DataJadwalTayang.Name = "DataJadwalTayang";
            this.DataJadwalTayang.RowHeadersWidth = 62;
            this.DataJadwalTayang.RowTemplate.Height = 28;
            this.DataJadwalTayang.Size = new System.Drawing.Size(439, 186);
            this.DataJadwalTayang.TabIndex = 5;
            this.DataJadwalTayang.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // JudulFilm
            // 
            this.JudulFilm.AutoSize = true;
            this.JudulFilm.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.JudulFilm.Location = new System.Drawing.Point(299, 124);
            this.JudulFilm.Name = "JudulFilm";
            this.JudulFilm.Size = new System.Drawing.Size(151, 37);
            this.JudulFilm.TabIndex = 6;
            this.JudulFilm.Text = "judul film";
            this.JudulFilm.Click += new System.EventHandler(this.JudulFilm_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(301, 184);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 30);
            this.label1.TabIndex = 7;
            this.label1.Text = "Jadwal Tayang :";
            // 
            // Konfirmasi
            // 
            this.Konfirmasi.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Konfirmasi.Location = new System.Drawing.Point(197, 430);
            this.Konfirmasi.Name = "Konfirmasi";
            this.Konfirmasi.Size = new System.Drawing.Size(189, 40);
            this.Konfirmasi.TabIndex = 64;
            this.Konfirmasi.Text = "Konfirmasi";
            this.Konfirmasi.UseVisualStyleBackColor = true;
            this.Konfirmasi.Click += new System.EventHandler(this.Konfirmasi_Click);
            // 
            // Batal
            // 
            this.Batal.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Batal.Location = new System.Drawing.Point(415, 430);
            this.Batal.Name = "Batal";
            this.Batal.Size = new System.Drawing.Size(189, 40);
            this.Batal.TabIndex = 63;
            this.Batal.Text = "Batal";
            this.Batal.UseVisualStyleBackColor = true;
            this.Batal.Click += new System.EventHandler(this.Batal_Click);
            // 
            // JadwalTayang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 495);
            this.Controls.Add(this.Konfirmasi);
            this.Controls.Add(this.Batal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.JudulFilm);
            this.Controls.Add(this.DataJadwalTayang);
            this.Controls.Add(this.FotoSampul);
            this.Controls.Add(this.HeaderJadwalTayang);
            this.Name = "JadwalTayang";
            this.Text = "JadwalTayang";
            this.Load += new System.EventHandler(this.JadwalTayang_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.FotoSampul)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataJadwalTayang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label HeaderJadwalTayang;
        private System.Windows.Forms.PictureBox FotoSampul;
        private System.Windows.Forms.DataGridView DataJadwalTayang;
        private System.Windows.Forms.Label JudulFilm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Konfirmasi;
        private System.Windows.Forms.Button Batal;
    }
}