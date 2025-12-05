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

namespace TugasAkhir.View
{
    public partial class BookingKursi : Form
    {
        private BookingController controller = new BookingController();
        private int showtimeId = -1;
        private string studio = null;
        private Dictionary<string, Button> seatButtons;
        private HashSet<string> selectedSeats = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public BookingKursi()
        {
            InitializeComponent();
            this.Load += BookingKursi_Load;
            this.KeyPreview = true;
            this.KeyDown += BookingKursi_KeyDown;
        }

        private void BookingKursi_Load(object sender, EventArgs e)
        {
            var tup = this.Tag as Tuple<int, string>;
            if (tup != null)
            {
                showtimeId = tup.Item1;
                studio = tup.Item2;
            }

            seatButtons = new Dictionary<string, Button>(StringComparer.OrdinalIgnoreCase);
            foreach (Control c in this.Controls)
            {
                if (c is Button b && b.Text.Length > 0)
                {
                    if (string.Equals(b.Name, "Konfirmasi", StringComparison.OrdinalIgnoreCase) || string.Equals(b.Name, "Batal", StringComparison.OrdinalIgnoreCase))
                        continue;

                    seatButtons[b.Text] = b;
                    b.Click += SeatButton_Click;
                }
            }

            RefreshSeatStatus();
        }

        private void RefreshSeatStatus()
        {
            if (string.IsNullOrEmpty(studio)) return;
            var seats = controller.GetSeatsByStudio(studio);
            var booked = controller.GetBookedSeatCodes(showtimeId);

            foreach (var kv in seatButtons)
            {
                kv.Value.Visible = false;
                kv.Value.Enabled = false;
                kv.Value.FlatStyle = FlatStyle.Popup;
            }

            foreach (var seatCode in seats)
            {
                if (seatButtons.TryGetValue(seatCode, out Button btn))
                {
                    btn.Visible = true;
                    if (booked.Contains(seatCode))
                    {
                        btn.BackColor = Color.Red; // already booked
                        btn.Enabled = false;
                        btn.FlatStyle = FlatStyle.Popup;
                    }
                    else
                    {
                        if (selectedSeats.Contains(seatCode))
                        {
                            btn.BackColor = Color.Orange; 
                            btn.Enabled = true;
                            btn.FlatStyle = FlatStyle.Flat;
                        }
                        else
                        {
                            btn.BackColor = Color.LimeGreen; // available
                            btn.Enabled = true;
                            btn.FlatStyle = FlatStyle.Popup;
                        }
                    }
                }
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null) return;
            var seatCode = b.Text;

            if (b.BackColor == Color.Red) return;

            if (selectedSeats.Contains(seatCode))
            {
                selectedSeats.Remove(seatCode);
                b.FlatStyle = FlatStyle.Popup;
                b.BackColor = Color.LimeGreen;
            }
            else
            {
                selectedSeats.Add(seatCode);
                b.FlatStyle = FlatStyle.Flat;
                b.BackColor = Color.Orange;
            }
        }

        private void BookingKursi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Konfirmasi_Click(this, EventArgs.Empty);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Batal_Click(this, EventArgs.Empty);
                e.Handled = true;
            }
        }

        private void Konfirmasi_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 kursi terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var list = selectedSeats.ToList();
            var dataDiriForm = new DataDiri();
            dataDiriForm.Tag = new Tuple<int, string, List<string>>(showtimeId, studio, list);
            var dr = dataDiriForm.ShowDialog();

            if (dr == DialogResult.OK)
            {
                selectedSeats.Clear();
                RefreshSeatStatus();
            }
            else
            {
                RefreshSeatStatus();
            }
        }

        private void Batal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BookingKursi_Load_1(object sender, EventArgs e)
        {

        }
    }
}
