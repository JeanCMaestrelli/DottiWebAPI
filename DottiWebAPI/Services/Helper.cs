using Dapper;
using DocumentFormat.OpenXml.InkML;
using DottiWebAPI.DTOs;
using FastReport.Table;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;


namespace DottiWebAPI.Services
{
    public static class Helper
    {
        public static decimal BuscarAdiantamentos(string codSocio, string dataini, string datafim)
        {
            decimal TotalAdiantamento = 0;

            var Adiant = DLookup<AdiantamentosDTO>($@"SELECT 
                        CODADIANTAMENTO,
                        CODSOCIO,
                        MOTIVO,
                        REPLACE(FORMAT(VALOR, 'N2', 'pt-BR'), 'R$', '') AS VALOR,
                        VALOR as VALORD,
                        CONVERT(varchar, DATA, 103) AS DATA,
                        CODUSUARIOCAD,
                        CONVERT(varchar, DTCRIACAO, 103) AS DTCRIACAO,
                        CODUSUARIOALT,
                        CONVERT(varchar, DTALTERACAO, 103) AS DTALTERACAO
                    FROM CADIANTAMENTOS
                    WHERE CODSOCIO = '{codSocio}' AND
                    (DATA >= '{dataini}' and DATA < '{Convert.ToDateTime(datafim).AddDays(1).ToString("dd/MM/yyyy")}')");

            if (Adiant.Count() > 0)
            {
                TotalAdiantamento = Adiant.Sum(x => x.VALORD);
            }

            return TotalAdiantamento;

        }
        public static decimal BuscarPercentualIR(decimal valor)
        {
            decimal pir = 0;

            var lstPercentualImpostoRenda = DLookup<ProvisoesDTO>
                        ($"SELECT * FROM CPROVISOESVALORES WHERE VALOR <= {valor.ToString(CultureInfo.InvariantCulture)}");
            if (lstPercentualImpostoRenda.Count() > 0)
            {
                foreach (var item in lstPercentualImpostoRenda)
                {
                    pir += Convert.ToDecimal(item.PERCENTUAL, CultureInfo.InvariantCulture);
                }
            }

            return pir;
        }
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
        public static List<T> DLookupLegado<T>(string tableName, string whereCondition)
        {
            var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            string? ConnectionString = config.GetConnectionString("DbConnection2");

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
        public static List<T> DLookupLegado<T>(string Query)
        {
            var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            string? ConnectionString = config.GetConnectionString("DbConnection2");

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
        public static string FormatarValor(string valorStr)
        {
            if (decimal.TryParse(valorStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal valor))
            {
                return valor.ToString("N2", new CultureInfo("pt-BR"));
            }
            return valorStr; // Retorna original se não conseguir converter
        }
        public static int CompareHierarquiaCGerencial(string a, string b)
        {
            var partesA = a.Split('.');
            var partesB = b.Split('.');

            int max = Math.Max(partesA.Length, partesB.Length);

            for (int i = 0; i < max; i++)
            {
                int valorA = i < partesA.Length ? int.Parse(partesA[i]) : 0;
                int valorB = i < partesB.Length ? int.Parse(partesB[i]) : 0;

                if (valorA != valorB)
                    return valorA.CompareTo(valorB);
            }

            return 0;
        }

    }
}