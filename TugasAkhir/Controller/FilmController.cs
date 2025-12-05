using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasAkhir.Model;

namespace TugasAkhir.Controller
{
    internal class FilmController : Connection
    {
        internal class Film
        {
            public int FilmId { get; set; }
            public string Title { get; set; }
            public int Duration { get; set; }
            // Tambahkan properti Harga sesuai perubahan skema
            public int Harga { get; set; }

            // Poster info
            public string PosterPath { get; set; }
            public byte[] PosterBlob { get; set; }
        }

        internal class Showtime
        {
            public int ShowtimeId { get; set; }
            public DateTime ShowDate { get; set; }
            public TimeSpan ShowTime { get; set; }
            public string Studio { get; set; }
        }

        public List<Film> AmbilSemua()
        {
            var list = new List<Film>();
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) return list;
                    string sql = "SELECT film_id, title, duration, harga FROM films";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            list.Add(new Film
                            {
                                FilmId = Convert.ToInt32(rdr["film_id"]),
                                Title = rdr["title"].ToString(),
                                Duration = rdr["duration"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["duration"]),
                                Harga = rdr["harga"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["harga"]) 
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil data film: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }

        public Film CariById(int id)
        {
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) return null;
                    using (var cmd = new MySqlCommand("SELECT * FROM films WHERE film_id = @id", conn))
                    {
                        cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                var columnNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                for (int i = 0; i < rdr.FieldCount; i++) columnNames.Add(rdr.GetName(i));

                                var film = new Film
                                {
                                    FilmId = Convert.ToInt32(rdr["film_id"]),
                                    Title = rdr["title"].ToString(),
                                    Duration = columnNames.Contains("duration") && rdr["duration"] != DBNull.Value ? Convert.ToInt32(rdr["duration"]) : 0,
                                    Harga = columnNames.Contains("harga") && rdr["harga"] != DBNull.Value ? Convert.ToInt32(rdr["harga"]) : 0
                                };

                                string[] pathCandidates = new[] { "poster_path", "cover_path", "image_path", "poster", "cover", "foto", "foto_sampul" };
                                string[] blobCandidates = new[] { "poster_blob", "image_blob", "poster_data", "image", "foto" };

                                var allCandidates = pathCandidates.Concat(blobCandidates).Distinct(StringComparer.OrdinalIgnoreCase);

                                foreach (var name in allCandidates)
                                {
                                    if (!columnNames.Contains(name)) continue;
                                    var val = rdr[name];
                                    if (val == DBNull.Value) continue;

                                    if (val is byte[] bytes)
                                    {
                                        film.PosterBlob = bytes;
                                        break;
                                    }

                                    var s = val.ToString();
                                    if (string.IsNullOrWhiteSpace(s)) continue;

                                    var hex = s.Trim();
                                    if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) hex = hex.Substring(2);
                                    bool isHex = hex.Length % 2 == 0 && hex.All(c => Uri.IsHexDigit(c));
                                    if (isHex)
                                    {
                                        try
                                        {
                                            film.PosterBlob = HexToBytes(hex);
                                            break;
                                        }
                                        catch { /* fallthrough */ }
                                    }

                                    // try base64
                                    try
                                    {
                                        var b64 = Convert.FromBase64String(s);
                                        if (b64 != null && b64.Length > 0)
                                        {
                                            film.PosterBlob = b64;
                                            break;
                                        }
                                    }
                                    catch { }

                                    // otherwise treat as a file path / url
                                    film.PosterPath = s;
                                    break;
                                }

                                return film;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari film: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        private static byte[] HexToBytes(string hex)
        {
            if (hex.Length % 2 == 1) throw new ArgumentException("Hex string must have an even length");
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }

        public List<Showtime> AmbilJadwal(int filmId)
        {
            var list = new List<Showtime>();
            try
            {
                using (var conn = GetConn())
                {
                    if (conn == null) return list;
                    string sql = "SELECT showtime_id, show_date, show_time, studio FROM showtimes WHERE film_id = @fid ORDER BY show_date, show_time";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@fid", MySqlDbType.Int32).Value = filmId;
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                list.Add(new Showtime
                                {
                                    ShowtimeId = Convert.ToInt32(rdr["showtime_id"]),
                                    ShowDate = rdr.GetDateTime(rdr.GetOrdinal("show_date")),
                                    ShowTime = rdr.GetTimeSpan(rdr.GetOrdinal("show_time")),
                                    Studio = rdr["studio"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil jadwal: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }
    }
}
