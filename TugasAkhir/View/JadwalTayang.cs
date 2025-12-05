using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasAkhir.Controller;
using System.IO;

namespace TugasAkhir.View
{
    public partial class JadwalTayang : Form
    {
        private FilmController controller = new FilmController();
        private int filmId = -1;
        private Button confirmBookingButton;

        public JadwalTayang()
        {
            InitializeComponent();

            confirmBookingButton = this.Konfirmasi;
            if (confirmBookingButton != null)
            {
                confirmBookingButton.Enabled = false; 
                confirmBookingButton.Click -= Konfirmasi_Click;
                confirmBookingButton.Click += ConfirmBookingButton_Click;
            }

            this.Load += JadwalTayang_Load;

            DataJadwalTayang.CellDoubleClick += DataJadwalTayang_CellDoubleClick;
            DataJadwalTayang.KeyDown += DataJadwalTayang_KeyDown;
            DataJadwalTayang.SelectionChanged += DataJadwalTayang_SelectionChanged;

        }

        private void DataJadwalTayang_SelectionChanged(object sender, EventArgs e)
        {
            if (confirmBookingButton == null) return;

            if (DataJadwalTayang.CurrentRow != null && DataJadwalTayang.CurrentRow.Index >= 0)
            {
                confirmBookingButton.Enabled = true;
            }
            else
            {
                confirmBookingButton.Enabled = false;
            }
        }

        private void ConfirmBookingButton_Click(object sender, EventArgs e)
        {
            if (DataJadwalTayang.CurrentRow == null) return;
            int idx = DataJadwalTayang.CurrentRow.Index;
            OpenBookingForRow(idx);
        }

        private void JadwalTayang_Load(object sender, EventArgs e)
        {
            var tup = this.Tag as Tuple<int, string>;
            if (tup != null)
            {
                filmId = tup.Item1;
                string title = tup.Item2;
                JudulFilm.Text = title;

                try
                {
                    // try to load poster from film record (blob or file path)
                    var film = controller.CariById(filmId);
                    if (film != null)
                    {
                        // prefer PosterBlob if available
                        if (film.PosterBlob != null && film.PosterBlob.Length > 0)
                        {
                            using (var ms = new MemoryStream(film.PosterBlob))
                            {
                                try
                                {
                                    var img = Image.FromStream(ms);
                                    FotoSampul.Image = new Bitmap(img); // clone so stream can be disposed
                                }
                                catch
                                {
                                    FotoSampul.Image = null;
                                }
                            }
                        }
                        else if (!string.IsNullOrEmpty(film.PosterPath))
                        {
                            try
                            {
                                if (File.Exists(film.PosterPath))
                                {
                                    FotoSampul.Image = Image.FromFile(film.PosterPath);
                                }
                                else
                                {
                                    FotoSampul.Image = null;
                                }
                            }
                            catch
                            {
                                FotoSampul.Image = null;
                            }
                        }
                        else
                        {
                            FotoSampul.Image = null; // no poster available
                        }
                    }
                    else
                    {
                        FotoSampul.Image = null;
                    }
                }
                catch { FotoSampul.Image = null; }

                LoadJadwal(filmId);
            }

            if (confirmBookingButton != null)
            {
                confirmBookingButton.Enabled = DataJadwalTayang.CurrentRow != null && DataJadwalTayang.CurrentRow.Index >= 0;
            }
        }

        private void JadwalTayang_Load_1(object sender, EventArgs e)
        {
            JadwalTayang_Load(sender, e);
        }

        private void LoadJadwal(int id)
        {
            var jadwals = controller.AmbilJadwal(id);

            var dt = new DataTable();
            dt.Columns.Add("showtime_id", typeof(int));
            dt.Columns.Add("show_date", typeof(DateTime));
            dt.Columns.Add("show_time", typeof(TimeSpan));
            dt.Columns.Add("studio", typeof(string));

            foreach (var j in jadwals)
            {
                dt.Rows.Add(j.ShowtimeId, j.ShowDate, j.ShowTime, j.Studio);
            }

            DataJadwalTayang.AutoGenerateColumns = true;
            DataJadwalTayang.DataSource = dt;

            if (DataJadwalTayang.Columns.Count >= 4)
            {
                DataJadwalTayang.Columns[0].Visible = false;
                DataJadwalTayang.Columns[1].HeaderText = "Tanggal";
                DataJadwalTayang.Columns[2].HeaderText = "Waktu";
                DataJadwalTayang.Columns[3].HeaderText = "Studio";
                DataJadwalTayang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

        }

        private void DataJadwalTayang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            OpenBookingForRow(e.RowIndex);
        }

        private void DataJadwalTayang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && DataJadwalTayang.CurrentRow != null)
            {
                int idx = DataJadwalTayang.CurrentRow.Index;
                OpenBookingForRow(idx);
                e.Handled = true;
            }
        }

        private void OpenBookingForRow(int rowIndex)
        {
            try
            {
                var row = DataJadwalTayang.Rows[rowIndex];
                var showtimeIdObj = row.Cells[0].Value;
                var studioObj = row.Cells[3].Value;
                if (showtimeIdObj == null) return;
                int showtimeId = Convert.ToInt32(showtimeIdObj);
                string studio = studioObj?.ToString() ?? string.Empty;

                var bookingForm = new BookingKursi();
                bookingForm.Tag = new Tuple<int, string>(showtimeId, studio);
                bookingForm.ShowDialog();

                LoadJadwal(filmId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka booking kursi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HeaderBookingKursi_Click(object sender, EventArgs e)
        {

        }

        private void JudulFilm_Click(object sender, EventArgs e)
        {

        }

        private void FotoSampul_Click(object sender, EventArgs e)
        {
            // show larger preview when clicked (if image exists)
            if (FotoSampul.Image == null) return;
            try
            {
                var preview = new Form();
                preview.StartPosition = FormStartPosition.CenterParent;
                preview.Size = new Size(600, 800);
                var pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = FotoSampul.Image };
                preview.Controls.Add(pb);
                preview.ShowDialog(this);
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Konfirmasi_Click(object sender, EventArgs e)
        {
            ConfirmBookingButton_Click(sender, e);
        }

        private void Batal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
