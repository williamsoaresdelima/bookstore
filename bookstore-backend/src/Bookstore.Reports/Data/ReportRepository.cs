using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Bookstore.Reports.Data
{
    public class ReportRepository
    {
        private const string BookReportQuery = "SELECT AUTORID, AUTORNOME, LIVROID, LIVROTITULO, LIVROEDITORA, LIVROEDICAO, LIVROANOPUBLICACAO, ASSUNTOID, ASSUNTODESCRICAO FROM BOOKSTORE.VW_BOOKREPORTBYAUTHOR ORDER BY AUTORNOME, LIVROTITULO";

        private readonly string _connectionString;

        public ReportRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is required", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        public DataTable GetBookReportData()
        {
            DataTable dt = new DataTable();

            using (OracleConnection conn = new OracleConnection(_connectionString))
            {
                using (OracleCommand cmd = new OracleCommand(BookReportQuery, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}
