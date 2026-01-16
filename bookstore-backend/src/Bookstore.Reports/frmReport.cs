
using Bookstore.Reports.Data;

namespace Bookstore.Reports
{
    public partial class frmReport : Form
    {
        public frmReport()
        {
            InitializeComponent();

            string connectionString = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=FREEPDB1)));User Id=bookstore;Password=Bookstore123!;Validate Connection=true;Pooling=false;";

            var repository = new ReportRepository(connectionString);
            var data = repository.GetBookReportData();

            reportViewer1.LocalReport.ReportEmbeddedResource = "Bookstore.Reports.Report.rdlc";

            reportViewer1.LocalReport.DataSources.Add(
                new Microsoft.Reporting.WinForms.ReportDataSource
                ("DataSet1", data)
            );

            reportViewer1.RefreshReport();
        }

        private void frmReport_Load(object sender, EventArgs e)
        {

        }
    }
}
