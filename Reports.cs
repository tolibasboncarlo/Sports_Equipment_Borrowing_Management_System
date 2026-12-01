using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using ClosedXML.Excel;
using System.IO;
using MySql.Data.MySqlClient;
using System.Drawing.Printing;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

namespace Sports_Equipment_Borrowing_Management_System
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
            printDocument.DefaultPageSettings.Landscape = true;

            //printDocument.PrintPage += printDocument_PrintPage;
        }

        PrintDocument printDocument = new PrintDocument();

        int currentRow = 0;
        int currentPage = 1;

     


        private void button5_Click_1(object sender, EventArgs e)
        {
            Borrowing_History borrowing_History = new Borrowing_History();
            borrowing_History.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Return_Equipment return_Equipment = new Return_Equipment();
            return_Equipment.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Borrow_Equipment borrow_Equipment = new Borrow_Equipment();
            borrow_Equipment.Show();
            this.Hide();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Equipment equipment = new Equipment();
            equipment.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Borrowers borrowers = new Borrowers();
            borrowers.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to Log out",
             "Confirm",
         MessageBoxButtons.YesNo
         );
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Log out Successfully");
                Bridge.OpenForm(this, new Login());
            }
            else
            {
                return;
            }
        }

        private SerialPort gsmPort;
        private string ReadGsmResponse(string expected, int timeoutMs = 10000)
        {
            StringBuilder response = new StringBuilder();
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                response.Append(gsmPort!.ReadExisting());

                string result = response.ToString();

                if (result.Contains(expected))
                {
                    return result;
                }

                if (result.Contains("ERROR"))
                {
                    throw new Exception("GSM Error: " + result);
                }

                Thread.Sleep(100);
            }

            throw new TimeoutException(
                "GSM did not respond correctly. Response: " + response
            );
        }
        private void SendSMS(string phoneNumber, string message)
        {
            if (gsmPort == null || !gsmPort.IsOpen)
            {
                throw new Exception("Please connect the GSM module first.");
            }

            // Set SMS text mode
            gsmPort.DiscardInBuffer();
            gsmPort.Write("AT+CMGF=1\r");

            ReadGsmResponse("OK");

            // Request SMS recipient
            gsmPort.DiscardInBuffer();
            gsmPort.Write("AT+CMGS=\"" + phoneNumber + "\"\r");

            ReadGsmResponse(">");

            // Send message and Ctrl+Z
            gsmPort.Write(message + char.ConvertFromUtf32(26));

            // Wait for successful sending response
            ReadGsmResponse("+CMGS:", 30000);
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            // REPORT TYPE
            cmbReportType.Items.Clear();

            cmbReportType.Items.Add("Borrowing Transactions");
            cmbReportType.Items.Add("Returned Equipment");
            cmbReportType.Items.Add("Currently Borrowed");
            cmbReportType.Items.Add("Overdue Transactions");
            cmbReportType.Items.Add("Equipment Inventory");

            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.SelectedIndex = 0;


            // STATUS
            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("All Statuses");
            cmbStatus.Items.Add("Borrowed");
            cmbStatus.Items.Add("Partially Returned");
            cmbStatus.Items.Add("Returned");
            cmbStatus.Items.Add("Overdue");

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.SelectedIndex = 0;



            //ReportLabels();
        }

        void ReportLabels()
        {

            using (MySqlConnection conn = Connect_Database.GetConnection())
            {
                //conn.Open();

                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1);

                // 1. Total Borrowed
                string query1 = @"
            SELECT COALESCE(SUM(bd.Quantity), 0)
            FROM borrowing_details bd
            INNER JOIN borrowings b
                ON bd.Borrowing_Id = b.Borrowing_Id
            WHERE b.Borrow_Date >= @StartDate
            AND b.Borrow_Date < @EndDate";

                using (MySqlCommand cmd = new MySqlCommand(query1, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    lblTotalBorrowed.Text = cmd.ExecuteScalar().ToString();
                }

                // 2. Returned
                string query2 = @"
            SELECT COALESCE(SUM(bd.Quantity_Returned), 0)
            FROM borrowing_details bd
            INNER JOIN borrowings b
                ON bd.Borrowing_Id = b.Borrowing_Id
            WHERE b.Borrow_Date >= @StartDate
            AND b.Borrow_Date < @EndDate";

                using (MySqlCommand cmd = new MySqlCommand(query2, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    lblReturned.Text = cmd.ExecuteScalar().ToString();
                }

                // 3. Still Borrowed
                string query3 = @"
            SELECT COALESCE(SUM(bd.Quantity - bd.Quantity_Returned), 0)
            FROM borrowing_details bd
            INNER JOIN borrowings b
                ON bd.Borrowing_Id = b.Borrowing_Id
            WHERE bd.Quantity > bd.Quantity_Returned
            AND b.Borrow_Date >= @StartDate
            AND b.Borrow_Date < @EndDate";

                using (MySqlCommand cmd = new MySqlCommand(query3, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    lblStillBorrowed.Text = cmd.ExecuteScalar().ToString();
                }

                // 4. Overdue
                string query4 = @"
            SELECT COALESCE(SUM(bd.Quantity - bd.Quantity_Returned), 0)
            FROM borrowing_details bd
            INNER JOIN borrowings b
                ON bd.Borrowing_Id = b.Borrowing_Id
            WHERE bd.Quantity > bd.Quantity_Returned
            AND b.Expected_Return_Date < CURDATE()
            AND b.Borrow_Date >= @StartDate
            AND b.Borrow_Date < @EndDate";

                using (MySqlCommand cmd = new MySqlCommand(query4, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    lblOverdue.Text = cmd.ExecuteScalar().ToString();
                }
            }
        }


        private void button1_Click_2(object sender, EventArgs e)
        {

            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date;

                // Validate date range
                if (startDate > endDate)
                {
                    MessageBox.Show("Start date cannot be later than end date.");
                    return;
                }

                string query = @"
            SELECT
                b.Borrowing_Id,
                br.Student_Id,
                CONCAT(br.First_Name, ' ', br.Last_Name) AS Borrower_Name,
                br.Course,
                br.Year_Level,
                e.Equipment_Name,
                bd.Quantity AS Borrowed_Quantity,
                bd.Quantity_Returned,
                (bd.Quantity - bd.Quantity_Returned) AS Remaining_Quantity,
                b.Borrow_Date,
                b.Expected_Return_Date,
                b.Purpose,
                b.Borrowing_Status

            FROM borrowings b

            INNER JOIN borrowers br
                ON b.Borrower_Id = br.Borrower_Id

            INNER JOIN borrowing_details bd
                ON b.Borrowing_Id = bd.Borrowing_Id

            INNER JOIN equipments e
                ON bd.equipment_id = e.equipment_id

          WHERE b.Borrow_Date >= @StartDate
  AND b.Borrow_Date < @EndDate
 AND (@Status = 'All' OR @Status = 'All Statuses'
     OR b.Borrowing_Status = @Status)

            ORDER BY b.Borrowing_Id DESC;
        ";

                using (MySqlConnection conn = Connect_Database.GetConnection())
                {

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate.AddDays(1));
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);


                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();

                            adapter.Fill(dt);

                            dgvReports.DataSource = dt;


                            MessageBox.Show(
                                dt.Rows.Count > 0
                                    ? "Report generated successfully!"
                                    : "No records found for the selected date range."
                            );
                        }
                    }
                }
                ReportLabels();


            }

            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message);
            }

        }

        private void button2_Click_2(object sender, EventArgs e)
        {


            if (dgvReports.Rows.Count == 0 ||
                dgvReports.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("Please generate a report first.",
                    "No Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.Filter = "PDF Files (*.pdf)|*.pdf";
            saveFile.FileName = "Borrowing_Report_" +
                                DateTime.Now.ToString("yyyyMMdd") + ".pdf";

            if (saveFile.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (FileStream stream = new FileStream(
                    saveFile.FileName, FileMode.Create))
                {
                    Document document = new Document(
                        PageSize.A4.Rotate(), 20, 20, 30, 30);

                    PdfWriter.GetInstance(document, stream);

                    document.Open();

                    // FONT DECLARATIONS
                    iTextSharp.text.Font titleFont =
                        FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);

                    iTextSharp.text.Font dateFont =
                        FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    // REPORT TITLE
                    Paragraph title = new Paragraph(
                        "SPORTS EQUIPMENT BORROWING REPORT",
                        titleFont);

                    title.Alignment = Element.ALIGN_CENTER;
                    title.SpacingAfter = 10f;

                    document.Add(title);

                    // SELECTED DATE RANGE
                    Paragraph dateRange = new Paragraph(
                        "Report Period: " +
                        dtpStartDate.Value.ToString("MMMM dd, yyyy") +
                        " - " +
                        dtpEndDate.Value.ToString("MMMM dd, yyyy"),
                        dateFont);

                    dateRange.Alignment = Element.ALIGN_CENTER;
                    dateRange.SpacingAfter = 5f;

                    document.Add(dateRange);

                    // GENERATION DATE
                    Paragraph generatedDate = new Paragraph(
                        "Generated on: " +
                        DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"),
                        dateFont);

                    generatedDate.Alignment = Element.ALIGN_RIGHT;
                    generatedDate.SpacingAfter = 15f;

                    document.Add(generatedDate);

                    // COUNT VISIBLE COLUMNS
                    int columnCount = dgvReports.Columns
                        .Cast<DataGridViewColumn>()
                        .Count(c => c.Visible);

                    if (columnCount == 0)
                    {
                        MessageBox.Show("No visible columns to export.");
                        document.Close();
                        return;
                    }

                    PdfPTable pdfTable = new PdfPTable(columnCount);

                    pdfTable.WidthPercentage = 100;
                    pdfTable.HeaderRows = 1;

                    // COLUMN HEADERS
                    foreach (DataGridViewColumn column in dgvReports.Columns)
                    {
                        if (!column.Visible)
                            continue;

                        PdfPCell cell = new PdfPCell(
                            new Phrase(column.HeaderText,
                                FontFactory.GetFont(
                                    FontFactory.HELVETICA_BOLD, 8)));

                        cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        cell.Padding = 5;

                        pdfTable.AddCell(cell);
                    }

                    // DATA ROWS
                    foreach (DataGridViewRow row in dgvReports.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        foreach (DataGridViewColumn column in dgvReports.Columns)
                        {
                            if (!column.Visible)
                                continue;

                            string value = row.Cells[column.Index]
                                .FormattedValue?.ToString() ?? "";

                            PdfPCell cell = new PdfPCell(
                                new Phrase(value,
                                    FontFactory.GetFont(
                                        FontFactory.HELVETICA, 8)));

                            cell.Padding = 4;
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE;

                            pdfTable.AddCell(cell);
                        }
                    }

                    document.Add(pdfTable);

                    document.Close();
                }

                MessageBox.Show(
                    "PDF report exported successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF Export Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {

            // Check if DataGridView has records
            if (dgvReports.Rows.Count == 0 ||
                dgvReports.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("Please generate a report first.",
                    "No Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.Filter = "Excel Files (*.xlsx)|*.xlsx";
            saveFile.FileName = "Borrowing_Report_" +
                                DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

            if (saveFile.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Borrowing Report");

                    int columnCount = dgvReports.Columns
                        .Cast<DataGridViewColumn>()
                        .Count(c => c.Visible);

                    // REPORT TITLE
                    worksheet.Cell(1, 1).Value =
                        "SPORTS EQUIPMENT BORROWING REPORT";

                    worksheet.Range(1, 1, 1, columnCount).Merge();

                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                    worksheet.Cell(1, 1).Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    // SELECTED DATE RANGE
                    worksheet.Cell(2, 1).Value =
                        "Report Period: " +
                        dtpStartDate.Value.ToString("MMMM dd, yyyy") +
                        " - " +
                        dtpEndDate.Value.ToString("MMMM dd, yyyy");

                    worksheet.Range(2, 1, 2, columnCount).Merge();

                    worksheet.Cell(2, 1).Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    // GENERATION DATE
                    worksheet.Cell(3, 1).Value =
                        "Generated on: " +
                        DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");

                    worksheet.Range(3, 1, 3, columnCount).Merge();

                    worksheet.Cell(3, 1).Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Right;

                    // COLUMN HEADERS
                    int excelColumn = 1;

                    foreach (DataGridViewColumn column in dgvReports.Columns)
                    {
                        if (!column.Visible)
                            continue;

                        worksheet.Cell(5, excelColumn).Value =
                            column.HeaderText;

                        excelColumn++;
                    }

                    // HEADER FORMATTING
                    var header = worksheet.Range(5, 1, 5, columnCount);

                    header.Style.Font.Bold = true;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    header.Style.Border.OutsideBorder =
                        XLBorderStyleValues.Thin;

                    header.Style.Border.InsideBorder =
                        XLBorderStyleValues.Thin;

                    // DATA ROWS
                    int excelRow = 6;

                    foreach (DataGridViewRow row in dgvReports.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        excelColumn = 1;

                        foreach (DataGridViewColumn column in dgvReports.Columns)
                        {
                            if (!column.Visible)
                                continue;

                            worksheet.Cell(excelRow, excelColumn).Value =
                                row.Cells[column.Index].FormattedValue?.ToString() ?? "";

                            excelColumn++;
                        }

                        excelRow++;
                    }

                    // FORMAT DATA TABLE
                    if (excelRow > 6)
                    {
                        var dataRange = worksheet.Range(
                            5, 1, excelRow - 1, columnCount);

                        dataRange.Style.Border.OutsideBorder =
                            XLBorderStyleValues.Thin;

                        dataRange.Style.Border.InsideBorder =
                            XLBorderStyleValues.Thin;
                    }

                    // AUTO-ADJUST COLUMN WIDTH
                    worksheet.Columns().AdjustToContents();

                    // FREEZE HEADER
                    worksheet.SheetView.FreezeRows(5);

                    // SAVE FILE
                    workbook.SaveAs(saveFile.FileName);
                }

                MessageBox.Show(
                    "Excel report exported successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Excel Export Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0 ||
                dgvReports.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("Please generate a report first.",
                    "No Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            currentRow = 0;
            currentPage = 1;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = printDocument;
                preview.WindowState = FormWindowState.Maximized;
                preview.ShowDialog();
            }
        }

        private void btnConnectionGsm_Click(object sender, EventArgs e)
        {
            try
            {
                if (gsmPort != null && gsmPort.IsOpen)
                {
                    MessageBox.Show("GSM is already connected!");
                    return;
                }

                gsmPort?.Dispose();

                gsmPort = new SerialPort("COM6", 9600)
                {
                    DataBits = 8,
                    Parity = Parity.None,
                    StopBits = StopBits.One,
                    Handshake = Handshake.None,
                    ReadTimeout = 3000,
                    WriteTimeout = 3000
                };

                gsmPort.Open();

                lblGSMStatus.Text = "Connected";

                MessageBox.Show("GSM connected successfully!");
            }
            catch (Exception ex)
            {
                lblGSMStatus.Text = "Disconnected";

                MessageBox.Show("GSM Connection Error:\n" + ex.Message);
            }
        }

        private void btnTestGsm_Click(object sender, EventArgs e)
        {
            try
            {
                if (gsmPort == null || !gsmPort.IsOpen)
                {
                    MessageBox.Show("Please connect the GSM module first.");
                    return;
                }

                gsmPort.DiscardInBuffer();
                gsmPort.WriteLine("AT");

                Thread.Sleep(1000);

                string response = gsmPort.ReadExisting();

                MessageBox.Show("GSM Response: " + response);
            }
            catch (Exception ex)
            {
                MessageBox.Show("GSM Test Error: " + ex.Message);
            }
        }

        private void btnDisconnectGSM_Click(object sender, EventArgs e)
        {
            try
            {
                if (gsmPort != null && gsmPort.IsOpen)
                {
                    gsmPort.Close();
                    gsmPort.Dispose();
                    gsmPort = null;
                }

                lblGSMStatus.Text = "Disconnected";

                MessageBox.Show("GSM disconnected!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}









