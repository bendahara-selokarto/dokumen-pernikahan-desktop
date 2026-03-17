using Microsoft.Data.Sqlite;
using System.IO;

namespace PernikahanApp.Data
{
    public static class Database
    {
        private static readonly string legacyDbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "pernikahan.db"
        );

        private static readonly string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AplikasiDokumenPernikahan",
            "pernikahan.db"
        );

        private static readonly string connectionString = $"Data Source={dbPath}";

        public static SqliteConnection GetConnection()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            TryMigrateLegacyDatabase();

            var conn = new SqliteConnection(connectionString);

            // Ensure the database file and tables exist. Safe to call repeatedly.
            conn.Open();
            CreateTables(conn);
            conn.Close();

            return conn;
        }

        private static void TryMigrateLegacyDatabase()
        {
            // One-time migration from older versions that stored DB next to the executable.
            // Only runs when the new DB does not exist yet.
            if (File.Exists(dbPath))
                return;

            if (!File.Exists(legacyDbPath))
                return;

            try
            {
                File.Copy(legacyDbPath, dbPath, overwrite: false);
            }
            catch (Exception ex)
            {
                throw new IOException(
                    $"Gagal memigrasikan database lama dari '{legacyDbPath}' ke '{dbPath}'.",
                    ex
                );
            }
        }

        private static void CreateTables(SqliteConnection conn)
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS Pernikahan (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NamaSuami TEXT NOT NULL,
                    NamaIstri TEXT NOT NULL,
                    TanggalNikah TEXT,
                    Alamat TEXT
                );
            ";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
