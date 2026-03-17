using Microsoft.Data.Sqlite;
using System.IO;

namespace PernikahanApp.Infrastructure.Persistence
{
    public sealed class SqliteDatabase
    {
        private readonly string dbPath;
        private readonly string? legacyDbPath;

        public SqliteDatabase(string dbPath, string? legacyDbPath)
        {
            this.dbPath = dbPath;
            this.legacyDbPath = legacyDbPath;
        }

        public SqliteConnection OpenConnection()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            TryMigrateLegacyDatabase();

            var conn = new SqliteConnection($"Data Source={dbPath}");
            conn.Open();
            EnsureTables(conn);
            return conn;
        }

        private void TryMigrateLegacyDatabase()
        {
            if (File.Exists(dbPath))
                return;

            if (string.IsNullOrWhiteSpace(legacyDbPath) || !File.Exists(legacyDbPath))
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

        private static void EnsureTables(SqliteConnection conn)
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
