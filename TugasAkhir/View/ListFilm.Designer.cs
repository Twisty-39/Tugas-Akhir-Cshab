namespace TugasAkhir.View
{
    partial class ListFilm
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
            this.HeaderListFilm = new System.Windows.Forms.Label();
            this.ListFim = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.ListFim)).BeginInit();
            this.SuspendLayout();
            // 
            // HeaderListFilm
            // 
            this.HeaderListFilm.AutoSize = true;
            this.HeaderListFilm.Font = new System.Drawing.Font("Microsoft YaHei UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HeaderListFilm.Location = new System.Drawing.Point(326, 22);
            this.HeaderListFilm.Name = "HeaderListFilm";
            this.HeaderListFilm.Size = new System.Drawing.Size(176, 42);
            this.HeaderListFilm.TabIndex = 0;
            this.HeaderListFilm.Text = "LIST FILM";
            // 
            // ListFim
            // 
            this.ListFim.AllowUserToAddRows = false;
            this.ListFim.AllowUserToDeleteRows = false;
            this.ListFim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ListFim.Location = new System.Drawing.Point(12, 87);
            this.ListFim.Name = "ListFim";
            this.ListFim.ReadOnly = true;
            this.ListFim.RowHeadersWidth = 62;
            this.ListFim.RowTemplate.Height = 28;
            this.ListFim.Size = new System.Drawing.Size(804, 345);
            this.ListFim.TabIndex = 1;
            this.ListFim.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ListFim_CellContentClick);
            // 
            // ListFilm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 444);
            this.Controls.Add(this.ListFim);
            this.Controls.Add(this.HeaderListFilm);
            this.Name = "ListFilm";
            this.Text = "ListFilm";
            this.Load += new System.EventHandler(this.ListFilm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.ListFim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label HeaderListFilm;
        private System.Windows.Forms.DataGridView ListFim;
    }
}