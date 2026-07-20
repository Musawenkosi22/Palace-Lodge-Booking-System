using System;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public class PasswordResetService
    {
        private readonly string _conn = @"Data Source=146.230.177.46;Initial Catalog=GroupWst20;User ID=GroupWst20;Password=62kqq;";

        public PasswordResetService(string connectionString)
        {
            _conn = connectionString;
        }

        public (bool success, string message) RequestReset(string input)
        {
            bool isEmail = input.Contains("@");
            var staff = GetStaffDetails(input, isEmail);

            if (staff == null)
                return (false, "No active staff account found with that email or phone number.");

            string fullName = staff.Item1;
            string email = staff.Item2;
            string token = GenerateToken();
            DateTime expiry = DateTime.Now.AddMinutes(30);

            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();

                var expire = new SqlCommand(
                    "UPDATE PasswordResetTokens SET IsUsed=1 WHERE Email=@e AND IsUsed=0", conn);
                expire.Parameters.AddWithValue("@e", email);
                expire.ExecuteNonQuery();

                var insert = new SqlCommand(
                    "INSERT INTO PasswordResetTokens (Email, Token, ExpiryDate, IsUsed) VALUES (@e, @t, @exp, 0)", conn);
                insert.Parameters.AddWithValue("@e", email);
                insert.Parameters.AddWithValue("@t", token);
                insert.Parameters.AddWithValue("@exp", expiry);
                insert.ExecuteNonQuery();
            }

            EmailHelper.SendResetCode(email, fullName, token);
            return (true, "Reset code sent to " + MaskEmail(email));
        }

        public (bool success, string message) ResetPassword(string input, string token, string newPassword)
        {
            if (newPassword.Length < 6)
                return (false, "Password must be at least 6 characters.");

            bool isEmail = input.Contains("@");
            var staff = GetStaffDetails(input, isEmail);
            if (staff == null)
                return (false, "No active staff account found.");

            string email = staff.Item2;

            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();

                var check = new SqlCommand(@"
                    SELECT Id FROM PasswordResetTokens
                    WHERE Email=@e AND Token=@t AND IsUsed=0 AND ExpiryDate > @now", conn);
                check.Parameters.AddWithValue("@e", email);
                check.Parameters.AddWithValue("@t", token.Trim().ToUpper());
                check.Parameters.AddWithValue("@now", DateTime.Now);

                var tokenId = check.ExecuteScalar();
                if (tokenId == null)
                    return (false, "Invalid or expired code. Please request a new one.");

                var update = new SqlCommand(
                    "UPDATE [dbo].[Staff] SET password=@p WHERE email_address=@e", conn);
                update.Parameters.AddWithValue("@p", newPassword);
                update.Parameters.AddWithValue("@e", email);
                update.ExecuteNonQuery();

                var markUsed = new SqlCommand(
                    "UPDATE PasswordResetTokens SET IsUsed=1 WHERE Id=@id", conn);
                markUsed.Parameters.AddWithValue("@id", tokenId);
                markUsed.ExecuteNonQuery();
            }

            return (true, "Password reset successfully!");
        }

        private Tuple<string, string> GetStaffDetails(string input, bool isEmail)
        {
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();

                string query = isEmail
                    ? "SELECT full_name, email_address FROM [dbo].[Staff] WHERE email_address=@v AND status='Active'"
                    : "SELECT full_name, email_address FROM [dbo].[Staff] WHERE contact=@v AND status='Active'";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@v", input.Trim());

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Tuple.Create(
                            reader["full_name"].ToString(),
                            reader["email_address"].ToString()
                        );
                }
            }
            return null;
        }

        private string MaskEmail(string email)
        {
            int atIndex = email.IndexOf('@');
            if (atIndex <= 2) return email;
            return email.Substring(0, 2) + "***" + email.Substring(atIndex);
        }

        private string GenerateToken()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }
    }
}