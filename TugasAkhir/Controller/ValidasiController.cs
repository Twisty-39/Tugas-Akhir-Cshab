using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TugasAkhir.Controller
{
    internal class ValidasiController
    {
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex DigitsOnly = new Regex("^\\d+$", RegexOptions.Compiled);

        public bool ValidateCustomer(string nama, string email, string noTelp, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(nama))
            {
                error = "Nama harus diisi.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                error = "Email harus diisi.";
                return false;
            }

            if (!EmailRegex.IsMatch(email))
            {
                error = "Format email tidak valid.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(noTelp))
            {
                error = "Nomor telepon harus diisi.";
                return false;
            }

            if (!DigitsOnly.IsMatch(noTelp))
            {
                error = "Nomor telepon hanya boleh berisi angka.";
                return false;
            }

            return true;
        }
    }
}
