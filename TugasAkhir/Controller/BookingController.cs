using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasAkhir.Model;

namespace TugasAkhir.Controller
{
    internal class BookingController : Connection
    {
        public List<string> GetBookedSeatCodes(int showtimeId)
        {
            var list = new List<string>();
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) return list;
                    string sql = "SELECT s.seat_code FROM bookings b JOIN seats s ON b.seat_id = s.seat_id WHERE b.showtime_id = @sid";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = showtimeId;
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                list.Add(rdr["seat_code"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil booked seats: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }

        public List<string> GetSeatsByStudio(string studio)
        {
            var list = new List<string>();
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) return list;
                    string sql = "SELECT seat_code FROM seats WHERE studio = @studio";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@studio", MySqlDbType.VarChar).Value = studio;
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                list.Add(rdr["seat_code"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil seats: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }

        // Book a seat: insert into bookings (showtime_id, seat_id)
        public bool BookSeat(int showtimeId, string seatCode, out string error)
        {
            error = null;
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) { error = "Koneksi tidak tersedia."; return false; }
                    // find seat_id
                    int seatId = -1;
                    using (var cmd = new MySqlCommand("SELECT seat_id FROM seats WHERE seat_code = @code", conn))
                    {
                        cmd.Parameters.Add("@code", MySqlDbType.VarChar).Value = seatCode;
                        var obj = cmd.ExecuteScalar();
                        if (obj == null) { error = "Seat tidak ditemukan."; return false; }
                        seatId = Convert.ToInt32(obj);
                    }

                    // insert booking
                    using (var cmd = new MySqlCommand("INSERT INTO bookings (showtime_id, seat_id) VALUES (@sid, @seat)", conn))
                    {
                        cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = showtimeId;
                        cmd.Parameters.Add("@seat", MySqlDbType.Int32).Value = seatId;
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = "Gagal booking: " + ex.Message;
                return false;
            }
        }

        // Unbook a seat: delete from bookings
        public bool UnbookSeat(int showtimeId, string seatCode, out string error)
        {
            error = null;
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) { error = "Koneksi tidak tersedia."; return false; }
                    // find seat_id
                    int seatId = -1;
                    using (var cmd = new MySqlCommand("SELECT seat_id FROM seats WHERE seat_code = @code", conn))
                    {
                        cmd.Parameters.Add("@code", MySqlDbType.VarChar).Value = seatCode;
                        var obj = cmd.ExecuteScalar();
                        if (obj == null) { error = "Seat tidak ditemukan."; return false; }
                        seatId = Convert.ToInt32(obj);
                    }

                    using (var cmd = new MySqlCommand("DELETE FROM bookings WHERE showtime_id = @sid AND seat_id = @seat", conn))
                    {
                        cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = showtimeId;
                        cmd.Parameters.Add("@seat", MySqlDbType.Int32).Value = seatId;
                        var affected = cmd.ExecuteNonQuery();
                        if (affected == 0) { error = "Booking tidak ditemukan."; return false; }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = "Gagal unbook: " + ex.Message;
                return false;
            }
        }

        // Ambil informasi showtime (termasuk film_id, tanggal dan waktu)
        public (int FilmId, DateTime ShowDate, TimeSpan ShowTime, string Studio) GetShowtimeInfo(int showtimeId)
        {
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) return (-1, DateTime.MinValue, TimeSpan.Zero, null);
                    string sql = "SELECT film_id, show_date, show_time, studio FROM showtimes WHERE showtime_id = @sid";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = showtimeId;
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                int fid = Convert.ToInt32(rdr["film_id"]);
                                DateTime d = rdr.GetDateTime(rdr.GetOrdinal("show_date"));
                                TimeSpan t = rdr.GetTimeSpan(rdr.GetOrdinal("show_time"));
                                string studio = rdr["studio"].ToString();
                                return (fid, d, t, studio);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil info showtime: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return (-1, DateTime.MinValue, TimeSpan.Zero, null);
        }

        // Book seat with customer details (insert nama,email,no_telp)
        public bool BookSeatWithCustomer(int showtimeId, string seatCode, string nama, string email, string noTelp, out string error)
        {
            error = null;
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) { error = "Koneksi tidak tersedia."; return false; }
                    int seatId = -1;
                    using (var cmd = new MySqlCommand("SELECT seat_id FROM seats WHERE seat_code = @code", conn))
                    {
                        cmd.Parameters.Add("@code", MySqlDbType.VarChar).Value = seatCode;
                        var obj = cmd.ExecuteScalar();
                        if (obj == null) { error = "Seat tidak ditemukan."; return false; }
                        seatId = Convert.ToInt32(obj);
                    }

                    using (var cmd = new MySqlCommand("INSERT INTO bookings (showtime_id, seat_id, nama, email, no_telp) VALUES (@sid, @seat, @nama, @email, @notelp)", conn))
                    {
                        cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = showtimeId;
                        cmd.Parameters.Add("@seat", MySqlDbType.Int32).Value = seatId;
                        cmd.Parameters.Add("@nama", MySqlDbType.VarChar).Value = nama ?? string.Empty;
                        cmd.Parameters.Add("@email", MySqlDbType.VarChar).Value = email ?? string.Empty;
                        cmd.Parameters.Add("@notelp", MySqlDbType.VarChar).Value = noTelp ?? string.Empty;
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = "Gagal booking with customer: " + ex.Message;
                return false;
            }
        }
    }
}
