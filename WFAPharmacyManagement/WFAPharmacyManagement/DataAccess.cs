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

                    UpdateTable(connection, transaction, Users,
                        "SELECT staffId, staffName, passwordHash, mobile, type, gender FROM dbo.Users");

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

        private static void UpdateTable(SqlConnection connection, SqlTransaction transaction,
            DataTable table, string query)
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.SelectCommand.Transaction = transaction;
                using (SqlCommandBuilder builder = new SqlCommandBuilder(adapter))
                {
                    builder.ConflictOption = ConflictOption.OverwriteChanges;
                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.UpdateCommand = builder.GetUpdateCommand();
                    adapter.DeleteCommand = builder.GetDeleteCommand();

                    adapter.InsertCommand.Transaction = transaction;
                    adapter.UpdateCommand.Transaction = transaction;
                    adapter.DeleteCommand.Transaction = transaction;
                    adapter.AcceptChangesDuringUpdate = false;
                    adapter.Update(table);
                }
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
