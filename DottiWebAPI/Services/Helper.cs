using Dapper;
using DocumentFormat.OpenXml.InkML;
using FastReport.Table;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;


namespace DottiWebAPI.Services
{
    public static class Helper
    {
        public static string Normalizar(string texto)
        {
            if (texto == null) return string.Empty;

            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);

            StringBuilder textoSemAcentos = new StringBuilder();
            foreach (char c in textoNormalizado)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    textoSemAcentos.Append(c);
                }
            }

            string textoSemAcentosFinal = textoSemAcentos.ToString().Normalize(NormalizationForm.FormC);
            string textoLimpo = Regex.Replace(textoSemAcentosFinal, @"[^a-zA-Z0-9\s]", "");

            return textoLimpo.Trim().Replace(" ", "");
        }
        public static List<T> DLookup<T>(string tableName, string whereCondition)
        {
            var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            string? ConnectionString = config.GetConnectionString("DbConnection");

            using (var connection = new SqlConnection(ConnectionString))
            {
                string query = $"SELECT * FROM {tableName} WHERE {whereCondition}";

                var result = connection.Query<T>(query);

                return result.ToList();
            }
        }
        public static List<T> DLookup<T>(string Query)
        {
            var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            string? ConnectionString = config.GetConnectionString("DbConnection");

            using (var connection = new SqlConnection(ConnectionString))
            {
                var result = connection.Query<T>(Query);

                return result.ToList();
            }
        }
        public static string GerarCSV<T>(List<T> lista)
        {
            var sb = new StringBuilder();
            var propriedades = typeof(T).GetProperties();

            // Cabeçalho
            sb.AppendLine(string.Join(";", propriedades.Select(p => p.Name)));

            // Dados
            foreach (var item in lista)
            {
                sb.AppendLine(string.Join(";", propriedades.Select(p => p.GetValue(item))));
            }

            return sb.ToString();
        }
        public static List<string> GetHeaderTable(string tableName)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            string? connectionString = config.GetConnectionString("DbConnection");

            List<string> columnNames = new List<string>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = $"SELECT * FROM {tableName} WHERE 1=0"; // Retorna apenas os metadados da tabela

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader(CommandBehavior.SchemaOnly))
                {
                    DataTable schemaTable = reader.GetSchemaTable();
                    if (schemaTable != null)
                    {
                        foreach (DataRow row in schemaTable.Rows)
                        {
                            columnNames.Add(row["ColumnName"].ToString());
                        }
                    }
                }
            }

            return columnNames;
        }
    }
}