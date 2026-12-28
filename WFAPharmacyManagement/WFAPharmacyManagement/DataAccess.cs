using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    static class DataAccess
    {
        private static readonly DataSet data = new DataSet("Pharmacy");
        internal static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;
        public static readonly DataTable Users = data.Tables.Add("Users");

        static DataAccess()
        {
            Users.Columns.Add("staffId");
            Users.Columns.Add("staffName");
            Users.Columns.Add("passwordHash");
            Users.Columns.Add("mobile");
            Users.Columns.Add("type");
            Users.Columns.Add("gender");
            Users.PrimaryKey = new[] { Users.Columns["staffId"] };

        }

        public static void Load()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                FillTable(connection, Users, "SELECT staffId, staffName, passwordHash, mobile, type, gender FROM dbo.Users");
            }
            data.AcceptChanges();
        }

        private static void FillTable(SqlConnection connection, DataTable table, string query)
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                adapter.Fill(table);
            }
        }

        public static bool Save()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlTransaction transaction = null;
                try
                {
                    connection.Open();
                    transaction = connection.BeginTransaction();

                    SaveUsers(connection, transaction);

                    transaction.Commit();
                    data.AcceptChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        try { transaction.Rollback(); }
                        catch { }
                    }
                    data.RejectChanges();
                    MessageBox.Show("Could not save changes to the database. " + ex.Message);
                    return false;
                }
            }
        }

        // The login ID is unique and immutable. SQL Server assigns the numeric identity.
        private static void SaveUsers(SqlConnection connection, SqlTransaction transaction)
        {
            using (var adapter = new SqlDataAdapter())
            {
                adapter.InsertCommand = new SqlCommand(
                    @"INSERT INTO dbo.Users (staffId, staffName, passwordHash, mobile, type, gender)
                      VALUES (@staffId, @staffName, @passwordHash, @mobile, @type, @gender)",
                    connection, transaction);
                adapter.UpdateCommand = new SqlCommand(
                    @"UPDATE dbo.Users SET staffName=@staffName, passwordHash=@passwordHash,
                      mobile=@mobile, type=@type, gender=@gender WHERE staffId=@staffId",
                    connection, transaction);
                adapter.DeleteCommand = new SqlCommand(
                    "DELETE FROM dbo.Users WHERE staffId=@staffId", connection, transaction);

                foreach (var command in new[] { adapter.InsertCommand, adapter.UpdateCommand })
                {
                    command.Parameters.Add("@staffId", SqlDbType.NVarChar, 32, "staffId");
                    command.Parameters.Add("@staffName", SqlDbType.NVarChar, 100, "staffName");
                    command.Parameters.Add("@passwordHash", SqlDbType.NVarChar, 200, "passwordHash");
                    command.Parameters.Add("@mobile", SqlDbType.NVarChar, 32, "mobile");
                    command.Parameters.Add("@type", SqlDbType.NVarChar, 32, "type");
                    command.Parameters.Add("@gender", SqlDbType.NVarChar, 16, "gender");
                }
                adapter.DeleteCommand.Parameters.Add("@staffId", SqlDbType.NVarChar, 32, "staffId")
                    .SourceVersion = DataRowVersion.Original;
                adapter.AcceptChangesDuringUpdate = false;
                adapter.Update(Users);
            }
        }

        public static DataView Search(DataTable table, string column, string text)
        {
            return table.AsEnumerable().Where(row => row[column].ToString()
                        .StartsWith(text.Trim(), StringComparison.OrdinalIgnoreCase)).AsDataView();
        }

        public static bool ValidAccount(string id, string name, string password, bool keepPassword = false)
        {
            if (id.Length == 0 || name.Length == 0 || id.Length > 32 || name.Length > 100)
            {
                MessageBox.Show("Enter a user ID (up to 32 characters) and name (up to 100).");
                return false;
            }
            if (!keepPassword && (password.Length < 8 || string.IsNullOrWhiteSpace(password)))
            {
                MessageBox.Show("Choose a password of at least 8 characters.");
                return false;
            }
            if (id.Any(char.IsWhiteSpace))
{
    MessageBox.Show("User ID cannot contain spaces.");
    return false;
}
if (!keepPassword && (!password.Any(char.IsLetter) || !password.Any(char.IsDigit)))
{
    MessageBox.Show("Password must contain at least one letter and one number.");
    return false;
}
            return true;
        }

        // Store the random salt and PBKDF2 result together.
        public static string HashPassword(string password, byte[] salt = null)
        {
            if (salt == null)
            {
                salt = new byte[16];
                using (var random = RandomNumberGenerator.Create())
                    random.GetBytes(salt);
            }
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                using (var key = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
                    return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(key.GetBytes(32));
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public static DataRow Login(string id, string password)
        {
            DataRow user = Users.Rows.Find(id.Trim());
            if (user == null) return null;
            string stored = user["passwordHash"].ToString();
            byte[] salt = Convert.FromBase64String(stored.Split(':')[0]);
            return HashPassword(password, salt) == stored ? user : null;
        }
    }
}
