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
using iTextSharp.text;
using iTextSharp.text.pdf;
using Rectangle = iTextSharp.text.Rectangle;

namespace TugasAkhir.View
{
    public partial class DataDiri : Form
    {
        private BookingController bookingController = new BookingController();
        private ValidasiController validasi = new ValidasiController();
        private int showtimeId;
        private string studio;
        private List<string> seats;

        public DataDiri()
        {
            InitializeComponent();
            this.Load += DataDiri_Load;
            this.KeyPreview = true;
            this.KeyDown += DataDiri_KeyDown;

            this.Konfirmasi.Click += Konfirmasi_Click;
            this.Batal.Click += Batal_Click;
        }

        private void DataDiri_Load(object sender, EventArgs e)
        {
            var tup = this.Tag as Tuple<int, string, List<string>>;
            if (tup != null)
            {
                showtimeId = tup.Item1;
                studio = tup.Item2;
                seats = tup.Item3;

                var info = bookingController.GetShowtimeInfo(showtimeId);
                var filmId = info.FilmId;
                var tanggal = info.ShowDate.ToString("yyyy-MM-dd");
                var waktu = info.ShowTime.ToString();

                var film = new FilmController().CariById(filmId);
                var title = film?.Title ?? "(unknown)";

                int harga = film?.Harga ?? 0;
                int total = harga * seats.Count;

                Informasi.Text = $"Anda akan Mengonfirmasi Booking Film:\n" +
                    $"Judul Film             : {title}\n" +
                    $"Tanggal                : {tanggal}\n" +
                    $"Jam                       : {waktu}\n" +
                    $"Studio                   : {studio}\n" +
                    $"Nomor Kursi         : {string.Join(", ", seats)}\n" +
                    $"Harga per tiket    : Rp{harga}\n" +
                    $"Total                      : Rp{total}";
            }
        }

        private void DataDiri_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Konfirmasi_Click(this, EventArgs.Empty);
                e.Handled = true;
            }
        }

        private void Konfirmasi_Click(object sender, EventArgs e)
        {
            var nama = textBoxNama.Text?.Trim();
            var email = textBoxEmail.Text?.Trim();
            var notelp = textBoxNoTelp.Text?.Trim();

            if (!validasi.ValidateCustomer(nama, email, notelp, out string error))
            {
                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show("Apakah Anda yakin ingin melanjutkan booking?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            foreach (var seat in seats)
            {
                if (!bookingController.BookSeatWithCustomer(showtimeId, seat, nama, email, notelp, out string err))
                {
                    MessageBox.Show("Gagal booking kursi " + seat + ": " + err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            var dlg = MessageBox.Show("Booking berhasil, Terimakasih telah memilih TwistyPolis.\n" +
                "Apakah anda ingin menyimpan tiket sebagai PDF?", "Simpan Tiket", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg == DialogResult.Yes)
            {
                try
                {
                    var info = bookingController.GetShowtimeInfo(showtimeId);
                    var film = new FilmController().CariById(info.FilmId);
                    string title = film?.Title ?? "(unknown)";
                    int harga = film?.Harga ?? 0;
                    string seatsText = string.Join(", ", seats);

                    string safeTitle = SanitizeFileName(title);
                    string defaultFile = $"Ticket_{safeTitle}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                    using (var sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "PDF File|*.pdf";
                        sfd.FileName = defaultFile;
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            GenerateTicketPdfMultiplePages(sfd.FileName, title, nama, info.ShowDate, info.ShowTime, info.Studio, seats, harga);
                            MessageBox.Show("Tiket berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menyimpan tiket: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private static string SanitizeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();
            foreach (var c in name)
            {
                if (invalid.Contains(c)) sb.Append('_'); else sb.Append(c);
            }
            return sb.ToString().Trim().Replace(" ", "_");
        }

        private void GenerateTicketPdfMultiplePages(string path, string title, string customerName, DateTime date, TimeSpan time, string studio, List<string> seatList, int hargaPerTiket)
        {
            var doc = new Document(PageSize.A5.Rotate(), 36, 36, 36, 36);
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var writer = PdfWriter.GetInstance(doc, fs);
                doc.Open();

                var bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                var fontTitle = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.BOLD);
                var fontNormal = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);
                var fontSmall = new iTextSharp.text.Font(bf, 8, iTextSharp.text.Font.NORMAL);

                for (int i = 0; i < seatList.Count; i++)
                {
                    var seat = seatList[i];

                    var table = new PdfPTable(2) { WidthPercentage = 100 };
                    table.SetWidths(new float[] { 2.5f, 1f });

                    var tCell = new PdfPCell(new Phrase(title, fontTitle)) { Colspan = 1, Border = Rectangle.NO_BORDER, PaddingBottom = 8 };
                    table.AddCell(tCell);
                    table.AddCell(new PdfPCell(new Phrase(" ", fontNormal)) { Border = Rectangle.NO_BORDER });

                    var leftTable = new PdfPTable(1) { WidthPercentage = 100 };
                    leftTable.AddCell(new PdfPCell(new Phrase("General Admission", fontNormal)) { Border = Rectangle.NO_BORDER });
                    leftTable.AddCell(new PdfPCell(new Phrase("Pemesan: " + customerName, fontNormal)) { Border = Rectangle.NO_BORDER });
                    leftTable.AddCell(new PdfPCell(new Phrase("Seat: " + seat, fontNormal)) { Border = Rectangle.NO_BORDER });
                    leftTable.AddCell(new PdfPCell(new Phrase(date.ToString("dd-MM-yyyy") + " " + time.ToString(), fontNormal)) { Border = Rectangle.NO_BORDER, PaddingTop = 6 });
                    leftTable.AddCell(new PdfPCell(new Phrase("Studio: " + studio, fontNormal)) { Border = Rectangle.NO_BORDER, PaddingTop = 6 });

                    var leftCell = new PdfPCell(leftTable) { Border = Rectangle.BOX, Padding = 6 };
                    table.AddCell(leftCell);

                    string token = Guid.NewGuid().ToString("N");
                    string qrContent = $"film:{title};showtime:{showtimeId};seat:{seat};name:{customerName};token:{token}";
                    var qr = new BarcodeQRCode(qrContent, 200, 200, null);
                    var qrImage = qr.GetImage();
                    qrImage.Alignment = Element.ALIGN_CENTER;

                    var qrCell = new PdfPCell();
                    qrCell.AddElement(qrImage);
                    qrCell.Border = Rectangle.BOX;
                    qrCell.Padding = 6;
                    table.AddCell(qrCell);

                    doc.Add(table);

                    var bottomTable = new PdfPTable(3) { WidthPercentage = 100 };
                    bottomTable.SetWidths(new float[] { 1f, 1f, 2f });
                    bottomTable.AddCell(new PdfPCell(new Phrase(token.Substring(0, 6).ToUpper(), fontNormal)) { HorizontalAlignment = Element.ALIGN_CENTER });
                    bottomTable.AddCell(new PdfPCell(new Phrase($"Rp{hargaPerTiket:N0}", fontNormal)) { HorizontalAlignment = Element.ALIGN_CENTER });
                    bottomTable.AddCell(new PdfPCell(new Phrase(token, fontSmall)) { HorizontalAlignment = Element.ALIGN_LEFT });
                    doc.Add(new Paragraph(" "));
                    doc.Add(bottomTable);

                    if (i < seatList.Count - 1) doc.NewPage();
                }

                doc.Close();
                writer.Close();
            }
        }

        private void Batal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Informasi_Click(object sender, EventArgs e)
        {

        }

        private void DataDiri_Load_1(object sender, EventArgs e)
        {

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
