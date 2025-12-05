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
using TugasAkhir.View;

namespace TugasAkhir.View
{
    public partial class ListFilm : Form
    {
        private FilmController controller = new FilmController();

        public ListFilm()
        {
            InitializeComponent();
            this.Load += ListFilm_Load;

            ListFim.CellDoubleClick += ListFim_CellDoubleClick;
            ListFim.KeyDown += ListFim_KeyDown;
        }

        private void ListFilm_Load(object sender, EventArgs e)
        {
            LoadFilms();
        }

        private void LoadFilms()
        {
            var films = controller.AmbilSemua();
            var viewList = films.Select(f => new
            {
                FilmId = f.FilmId,
                Title = f.Title,
                Duration = f.Duration,
                Harga = f.Harga
            }).ToList();

            ListFim.AutoGenerateColumns = true;
            ListFim.DataSource = viewList;

            if (ListFim.Columns.Count >= 4)
            {
                ListFim.Columns[0].HeaderText = "ID";
                ListFim.Columns[1].HeaderText = "Judul";
                ListFim.Columns[2].HeaderText = "Durasi (menit)";
                ListFim.Columns[3].HeaderText = "Harga";
                ListFim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void ListFim_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            LoadFilms();

            try
            {
                var row = ListFim.Rows[e.RowIndex];
                var id = row.Cells[0].Value?.ToString();
                var judul = row.Cells[1].Value?.ToString();
                var durasi = row.Cells[2].Value?.ToString();
                var harga = row.Cells.Count > 3 ? row.Cells[3].Value?.ToString() : "0";
                MessageBox.Show($"Film dipilih:\nID: {id}\nJudul: {judul}\nDurasi: {durasi} menit\nHarga: {harga}", "Detail Film", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                // malazz
            }
        }

        private void ListFim_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            OpenJadwalForRow(e.RowIndex);
        }

        private void ListFim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && ListFim.CurrentRow != null)
            {
                int idx = ListFim.CurrentRow.Index;
                OpenJadwalForRow(idx);
                e.Handled = true;
            }
        }

        private void OpenJadwalForRow(int rowIndex)
        {
            try
            {
                var row = ListFim.Rows[rowIndex];
                var idObj = row.Cells[0].Value;
                var titleObj = row.Cells[1].Value;
                if (idObj == null) return;
                int filmId = Convert.ToInt32(idObj);
                string title = titleObj?.ToString() ?? string.Empty;

                var jadwalForm = new JadwalTayang();
                jadwalForm.Tag = new Tuple<int, string>(filmId, title);
                jadwalForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka jadwal: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListFilm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
