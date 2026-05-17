using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OfficeSupplyRequestSystem
{
    public static class DatabaseHelper
    {
        // =========================================================
        // CONNECTION STRING — change Server/Database/Uid/Pwd here
        // =========================================================
        private static string connectionString =
            "Server=localhost;Database=office_supply_db;Uid=root;Pwd=;";

        // -------------------------------------------------------
        // Get a fresh open connection
        // -------------------------------------------------------
        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed:\n" + ex.Message,
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return conn;
        }

        // -------------------------------------------------------
        // Execute a non-query (INSERT / UPDATE / DELETE)
        // Returns number of rows affected, or -1 on error.
        // -------------------------------------------------------
        public static int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // -------------------------------------------------------
        // Execute a SELECT and return a filled DataTable
        // -------------------------------------------------------
        public static DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        // -------------------------------------------------------
        // Execute a scalar query (returns single value)
        // -------------------------------------------------------
        public static object ExecuteScalar(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // -------------------------------------------------------
        // Create all required tables if they don't exist
        // Call this once at application start (optional utility)
        // -------------------------------------------------------
        public static void InitializeDatabase()
        {
            string createUsers = @"
                CREATE TABLE IF NOT EXISTS Users (
                    UserID   INT AUTO_INCREMENT PRIMARY KEY,
                    Username VARCHAR(50)  NOT NULL UNIQUE,
                    Password VARCHAR(100) NOT NULL,
                    Role     VARCHAR(10)  NOT NULL DEFAULT 'User'
                );";

            string createItems = @"
                CREATE TABLE IF NOT EXISTS Items (
                    ItemID      INT AUTO_INCREMENT PRIMARY KEY,
                    UserID      INT          NOT NULL,
                    ItemName    VARCHAR(100) NOT NULL,
                    Quantity    INT          NOT NULL DEFAULT 1,
                    Description TEXT,
                    FOREIGN KEY (UserID) REFERENCES Users(UserID)
                );";

            string createRequests = @"
                CREATE TABLE IF NOT EXISTS Requests (
                    RequestID INT AUTO_INCREMENT PRIMARY KEY,
                    UserID    INT         NOT NULL,
                    ItemID    INT         NOT NULL,
                    Status    VARCHAR(20) NOT NULL DEFAULT 'Pending',
                    FOREIGN KEY (UserID) REFERENCES Users(UserID),
                    FOREIGN KEY (ItemID) REFERENCES Items(ItemID)
                );";

            string seedAdmin = @"
                INSERT IGNORE INTO Users (Username, Password, Role)
                VALUES ('admin', 'admin123', 'Admin');";

            string seedUser = @"
                INSERT IGNORE INTO Users (Username, Password, Role)
                VALUES ('user1', 'user123', 'User');";

            ExecuteNonQuery(createUsers);
            ExecuteNonQuery(createItems);
            ExecuteNonQuery(createRequests);
            ExecuteNonQuery(seedAdmin);
            ExecuteNonQuery(seedUser);
        }
    }
}
