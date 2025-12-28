using Npgsql;
using System;
using System.Data;
using System.Threading.Tasks;

namespace CafeIS
{
    public static class Db
    {
        // TODO: вынести в конфиг / appsettings.json
        private const string ConnString =
            "Host=localhost;Port=5432;Database=kafe_db;Username=postgres;Password=postgres";

        // общий таймаут команд (секунды)
        private const int DefaultCommandTimeout = 30;

        // ---------- ВСПОМОГАТЕЛЬНОЕ ----------

        private static NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(ConnString);

        private static NpgsqlCommand CreateCommand(string sql, NpgsqlConnection conn)
        {
            if (sql is null) throw new ArgumentNullException(nameof(sql));
            if (conn is null) throw new ArgumentNullException(nameof(conn));

            return new NpgsqlCommand(sql, conn)
            {
                CommandTimeout = DefaultCommandTimeout
            };
        }

        private static void ApplyBinder(NpgsqlCommand cmd, Action<NpgsqlCommand>? binder)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            binder?.Invoke(cmd);
        }

        /// <summary>Удобный хелпер для параметров: Db.Param("@id", 5)</summary>
        public static NpgsqlParameter Param(string name, object? value)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя параметра не задано.", nameof(name));

            return new NpgsqlParameter
            {
                ParameterName = name,
                Value = value ?? DBNull.Value
            };
        }

        /// <summary>Унифицированный AddWithValue, чтобы не размазывать по коду.</summary>
        public static void AddWithValue(this NpgsqlParameterCollection parameters, string name, object? value)
        {
            if (parameters is null) throw new ArgumentNullException(nameof(parameters));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя параметра не задано.", nameof(name));

            parameters.Add(new NpgsqlParameter
            {
                ParameterName = name,
                Value = value ?? DBNull.Value
            });
        }

        // ---------- SELECT (DataTable) ----------

        public static DataTable Query(string sql, Action<NpgsqlCommand>? binder = null)
        {
            using var conn = CreateConnection();
            using var cmd = CreateCommand(sql, conn);

            ApplyBinder(cmd, binder);

            using var da = new NpgsqlDataAdapter(cmd);
            var table = new DataTable();

            conn.Open();
            da.Fill(table);

            return table;
        }

        public static async Task<DataTable> QueryAsync(string sql, Action<NpgsqlCommand>? binder = null)
        {
            using var conn = CreateConnection();
            await conn.OpenAsync().ConfigureAwait(false);

            using var cmd = CreateCommand(sql, conn);
            ApplyBinder(cmd, binder);

            using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
            var table = new DataTable();
            table.Load(reader);

            return table;
        }

        // ---------- INSERT / UPDATE / DELETE ----------

        public static int Execute(string sql, Action<NpgsqlCommand>? binder = null)
        {
            using var conn = CreateConnection();
            conn.Open();

            using var cmd = CreateCommand(sql, conn);
            ApplyBinder(cmd, binder);

            return cmd.ExecuteNonQuery();
        }

        public static async Task<int> ExecuteAsync(string sql, Action<NpgsqlCommand>? binder = null)
        {
            using var conn = CreateConnection();
            await conn.OpenAsync().ConfigureAwait(false);

            using var cmd = CreateCommand(sql, conn);
            ApplyBinder(cmd, binder);

            return await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        // ---------- СКАЛЯРНЫЕ ЗАПРОСЫ ----------

        public static object? Scalar(string sql, Action<NpgsqlCommand>? binder = null)
        {
            using var conn = CreateConnection();
            conn.Open();

            using var cmd = CreateCommand(sql, conn);
            ApplyBinder(cmd, binder);

            return cmd.ExecuteScalar();
        }

        public static async Task<object?> ScalarAsync(string sql, Action<NpgsqlCommand>? binder = null)
        {
            using var conn = CreateConnection();
            await conn.OpenAsync().ConfigureAwait(false);

            using var cmd = CreateCommand(sql, conn);
            ApplyBinder(cmd, binder);

            return await cmd.ExecuteScalarAsync().ConfigureAwait(false);
        }

        // ---------- ПЕРЕГРУЗКИ С params ----------

        public static DataTable Query(string sql, params NpgsqlParameter[] parameters)
            => Query(sql, cmd => cmd.Parameters.AddRange(parameters));

        public static Task<DataTable> QueryAsync(string sql, params NpgsqlParameter[] parameters)
            => QueryAsync(sql, cmd => cmd.Parameters.AddRange(parameters));

        public static int Execute(string sql, params NpgsqlParameter[] parameters)
            => Execute(sql, cmd => cmd.Parameters.AddRange(parameters));

        public static Task<int> ExecuteAsync(string sql, params NpgsqlParameter[] parameters)
            => ExecuteAsync(sql, cmd => cmd.Parameters.AddRange(parameters));

        public static object? Scalar(string sql, params NpgsqlParameter[] parameters)
            => Scalar(sql, cmd => cmd.Parameters.AddRange(parameters));

        public static Task<object?> ScalarAsync(string sql, params NpgsqlParameter[] parameters)
            => ScalarAsync(sql, cmd => cmd.Parameters.AddRange(parameters));
    }
}
