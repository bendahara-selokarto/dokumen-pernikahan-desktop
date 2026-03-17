using Microsoft.Data.Sqlite;
using PernikahanApp.Application.Abstractions;
using PernikahanApp.Domain.Entities;
using System.Globalization;

namespace PernikahanApp.Infrastructure.Persistence
{
    public sealed class SqlitePernikahanRepository : IPernikahanRepository
    {
        private readonly SqliteDatabase database;

        public SqlitePernikahanRepository(SqliteDatabase database)
        {
            this.database = database;
        }

        public void Insert(Pernikahan data)
        {
            using var conn = database.OpenConnection();

            const string sql = @"
                INSERT INTO Pernikahan
                (NamaSuami, NamaIstri, TanggalNikah, Alamat)
                VALUES
                (@suami, @istri, @tgl, @alamat);
            ";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@suami", data.NamaSuami);
            cmd.Parameters.AddWithValue("@istri", data.NamaIstri);
            cmd.Parameters.AddWithValue("@tgl", data.TanggalNikah.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@alamat", data.Alamat);

            cmd.ExecuteNonQuery();
        }

        public Pernikahan? GetLast()
        {
            using var conn = database.OpenConnection();

            const string sql = "SELECT * FROM Pernikahan ORDER BY Id DESC LIMIT 1";

            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            var tanggalText = reader.IsDBNull(3) ? null : reader.GetString(3);

            return new Pernikahan
            {
                Id = reader.GetInt32(0),
                NamaSuami = reader.GetString(1),
                NamaIstri = reader.GetString(2),
                TanggalNikah = ParseIsoDateOrDefault(tanggalText),
                Alamat = reader.IsDBNull(4) ? "" : reader.GetString(4),
            };
        }

        private static DateTime ParseIsoDateOrDefault(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DateTime.MinValue;

            if (DateTime.TryParseExact(
                    value,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsed))
            {
                return parsed;
            }

            return DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed)
                ? parsed
                : DateTime.MinValue;
        }
    }
}
