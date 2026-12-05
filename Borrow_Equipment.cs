using MySql.Data.MySqlClient;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;
using ZXing.Windows.Compatibility;

namespace Sports_Equipment_Borrowing_Management_System
{
    public partial class Borrow_Equipment : Form
    {
        public Borrow_Equipment()
        {
            InitializeComponent();
            LoadEquipment();
        }

        private VideoCapture camera;
        private CancellationTokenSource cameraCancellation;
        private bool isScanning = false;
        private readonly GSM_Code _gsmCode = new GSM_Code("COM6", 9600);

        private async void btnScanQR_Click(object sender, EventArgs e)
        {
            if (isScanning)
                return;

            try
            {
                camera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                camera.Set(VideoCaptureProperties.FrameWidth, 640);
                camera.Set(VideoCaptureProperties.FrameHeight, 480);

                if (!camera.IsOpened())
                {
                    camera.Dispose();
                    camera = null;

                    MessageBox.Show("Unable to open camera. Please check your webcam.",
                        "Camera Error");
                    return;
                }

                isScanning = true;
                btnScanQR.Enabled = false;
                cameraCancellation = new CancellationTokenSource();

                await Task.Run(() =>
                {
                    using (Mat frame = new Mat())
                    {
                        BarcodeReader reader = new BarcodeReader
                        {
                            AutoRotate = true,
                            Options = new DecodingOptions
                            {
                                TryHarder = true,
                                PossibleFormats = new[]
                                {
                                    BarcodeFormat.QR_CODE
                                }
                            }
                        };

                        while (!cameraCancellation.Token.IsCancellationRequested)
                        {
                            if (!camera.Read(frame) || frame.Empty())
                                continue;

                            Bitmap bitmap = BitmapConverter.ToBitmap(frame);

                            var result = reader.Decode(bitmap);

                            // Display camera feed
                            if (!IsDisposed && IsHandleCreated)
                            {
                                Bitmap displayImage = new Bitmap(bitmap);

                                BeginInvoke(new Action(() =>
                                {
                                    var oldImage = picCamera.Image;
                                    picCamera.Image = displayImage;
                                    oldImage?.Dispose();
                                }));
                            }

                            bitmap.Dispose();

                            // QR code detected
                            if (result != null && !string.IsNullOrWhiteSpace(result.Text))
                            {
                                string equipmentID = result.Text.Trim();

                                BeginInvoke(new Action(() =>
                                {
                                    SelectScannedEquipment(equipmentID);
                                }));

                                break;
                            }
                        }
                    }
                }, cameraCancellation.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scanner error: " + ex.Message);
            }
            finally
            {
                cameraCancellation?.Dispose();
                cameraCancellation = null;

                camera?.Release();
                camera?.Dispose();
                camera = null;

                isScanning = false;

                if (!IsDisposed)
                {
                    btnScanQR.Enabled = true;
                }
            }
        }

        private void Borrow_Equipment_Load(object sender, EventArgs e)
        {
            txtStudentId.PlaceholderText = "Enter Student Id";
            txtQuantity.PlaceholderText = "Enter Quantity";
            txtPurpose.PlaceholderText = "Enter Purpose of Borrowing";
            lblBorrowingTransactions.Location = new System.Drawing.Point(104, 3);
            LoadBorrowingRecords();

            btnBack.Location = new System.Drawing.Point(206, 578);
        }

        private void SelectScannedEquipment(string equipmentID)
        {
            try
            {
                bool equipmentFound = false;

                for (int i = 0; i < cmbEquipment.Items.Count; i++)
                {
                    DataRowView row = cmbEquipment.Items[i] as DataRowView;

                    if (row != null &&
                        row["equipment_id"].ToString() == equipmentID)
                    {
                        cmbEquipment.SelectedIndex = i;
                        equipmentFound = true;
                        break;
                    }
                }

                if (equipmentFound)
                {
                    MessageBox.Show(
                        "Equipment successfully identified!",
                        "QR Code Scanned",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Equipment ID " + equipmentID +
                        " was not found. Please check the QR code.",
                        "Equipment Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not select equipment: " + ex.Message);
            }
        }

        private void LoadEquipment()
        {
            string query = "SELECT equipment_id, Equipment_Name " +
                           "FROM equipments";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbEquipment.DataSource = dt;
                        cmbEquipment.DisplayMember = "Equipment_Name";
                        cmbEquipment.ValueMember = "Equipment_ID";
                        cmbEquipment.SelectedIndex = -1;
                    }
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Borrowers borrowers = new Borrowers();
            borrowers.Show();
            this.Hide();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Equipment equipment = new Equipment();
            equipment.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Return_Equipment return_Equipment = new Return_Equipment();
            return_Equipment.Show();
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Borrowing_History borrowing_History = new Borrowing_History();
            borrowing_History.Show();
            this.Hide();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Reports reports = new Reports();
            reports.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to Log out",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Log out Successfully");
                Bridge.OpenForm(this, new Login());
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            // 1. Validate inputs
            string studentID = txtStudentId.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentID))
            {
                MessageBox.Show("Please enter a Student ID.");
                return;
            }

            if (!ValidateBorrower(studentID))
            {
                MessageBox.Show("Student ID not found!");
                return;
            }

            if (cmbEquipment.SelectedIndex < 0 ||
                cmbEquipment.SelectedValue == null)
            {
                MessageBox.Show("Please select equipment.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            if (dtpReturnDate.Value.Date < dtpBorrowDate.Value.Date)
            {
                MessageBox.Show("Return date cannot be earlier than borrow date.");
                return;
            }

            // 2. Get selected equipment ID
            int equipmentID = Convert.ToInt32(cmbEquipment.SelectedValue);

            using (MySqlConnection conn = Connect_Database.GetConnection())
            {
                MySqlTransaction transaction = null;
                bool isCommitted = false;

                try
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    transaction = conn.BeginTransaction();

                    // 3. Get Borrower ID using Student ID
                    string borrowerQuery =
                        @"SELECT Borrower_Id,
                               CONCAT(First_Name, ' ', Last_Name) AS Borrower_Name,
                               Contact_No
                        FROM borrowers
                        WHERE Student_Id = @Student_Id";

                    int borrowerID;
                    string borrowerName;
                    string phoneNumber;

                    using (MySqlCommand cmd = new MySqlCommand(
                        borrowerQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Student_Id", studentID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new Exception("Borrower not found.");

                            borrowerID = Convert.ToInt32(reader["Borrower_Id"]);
                            borrowerName = reader["Borrower_Name"].ToString();
                            phoneNumber = reader["Contact_No"].ToString();
                        }
                    }

                    // 4. Check available equipment quantity
                    string stockQuery =
                        "SELECT Available_Quantity FROM equipments " +
                        "WHERE Equipment_Id = @Equipment_Id FOR UPDATE";

                    int availableQuantity;

                    using (MySqlCommand cmd = new MySqlCommand(
                        stockQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Equipment_Id", equipmentID);

                        object result = cmd.ExecuteScalar();

                        if (result == null)
                            throw new Exception("Equipment not found.");

                        availableQuantity = Convert.ToInt32(result);
                    }

                    if (quantity > availableQuantity)
                    {
                        throw new Exception(
                            "Not enough equipment available. Available quantity: "
                            + availableQuantity);
                    }

                    // 5. Insert borrowing transaction
                    string borrowQuery =
                        @"INSERT INTO borrowings
                          (Borrower_Id, Borrow_Date,
                           Expected_Return_Date, Purpose, Borrowing_Status)
                          VALUES
                          (@BorrowerID, @BorrowDate,
                           @ReturnDate, @Purpose, 'Borrowed')";

                    int borrowingID;

                    using (MySqlCommand cmd = new MySqlCommand(
                        borrowQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BorrowerID", borrowerID);
                        cmd.Parameters.AddWithValue("@BorrowDate", dtpBorrowDate.Value.Date);
                        cmd.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Purpose", txtPurpose.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    borrowingID = Convert.ToInt32(
                        new MySqlCommand(
                            "SELECT LAST_INSERT_ID()", conn, transaction
                        ).ExecuteScalar()
                    );

                    // 6. Insert equipment borrowing details
                    string detailQuery =
                        @"INSERT INTO borrowing_details
                          (Borrowing_Id, equipment_id, Quantity)
                          VALUES
                          (@Borrowing_Id, @Equipment_Id, @Quantity)";

                    using (MySqlCommand cmd = new MySqlCommand(
                        detailQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Borrowing_Id", borrowingID);
                        cmd.Parameters.AddWithValue("@Equipment_Id", equipmentID);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);

                        cmd.ExecuteNonQuery();
                    }

                    // 7. Deduct available equipment quantity
                    string updateStockQuery =
                        @"UPDATE equipments
                          SET Available_Quantity = Available_Quantity - @Quantity
                          WHERE equipment_id = @Equipment_Id
                          AND Available_Quantity >= @Quantity";

                    using (MySqlCommand cmd = new MySqlCommand(
                        updateStockQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Equipment_Id", equipmentID);

                        if (cmd.ExecuteNonQuery() != 1)
                            throw new Exception("Unable to update equipment stock.");
                    }

                    // 8. Save all database changes
                    transaction.Commit();
                    isCommitted = true;

                    // 9. Send SMS confirmation (under 160 characters)
                    try
                    {
                        string equipmentName = cmbEquipment.Text;

                        string smsMessage =
                            $"Hi {borrowerName}, borrowing recorded: {equipmentName} (Qty: {quantity}). " +
                            $"Borrowed: {dtpBorrowDate.Value:MMM dd, yyyy}, Return by: {dtpReturnDate.Value:MMM dd, yyyy}. Thank you!";

                        _gsmCode.SendSms(phoneNumber, smsMessage);
                    }
                    catch (Exception smsEx)
                    {
                        MessageBox.Show(
                            "Borrowing was successful, but SMS could not be sent.\n\n" +
                            smsEx.Message,
                            "SMS Notification",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }

                    MessageBox.Show(
                        "Equipment successfully borrowed!",
                        "Borrowing Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // 10. Refresh borrowing records
                    LoadBorrowingRecords();
                    LoadEquipment();

                    txtStudentId.Clear();
                    txtQuantity.Clear();
                    txtPurpose.Clear();
                    cmbEquipment.SelectedIndex = -1;
                    lblAvailable_Quantity.Text = "";
                }
                catch (Exception ex)
                {
                    if (transaction != null && !isCommitted)
                        transaction.Rollback();

                    MessageBox.Show(
                        "Borrowing failed: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    transaction?.Dispose();
                }
            }
        }

        public void LoadBorrowingRecords()
        {
            string query = @"
                SELECT
                    b.Borrowing_Id,
                    br.Student_Id,
                    CONCAT(br.First_Name, ' ', br.Last_Name) AS Borrower_Name,
                    e.Equipment_Name,
                    bd.Quantity,
                    b.Borrow_Date,
                    b.Expected_Return_Date,
                    b.Borrowing_Status
                FROM borrowings b
                INNER JOIN borrowers br
                    ON b.Borrower_Id = br.Borrower_Id
                INNER JOIN borrowing_details bd
                    ON b.Borrowing_ID = bd.Borrowing_ID
                INNER JOIN equipments e
                    ON bd.equipment_id = e.equipment_id
                ORDER BY b.Borrowing_ID DESC";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvDisplay.DataSource = dt;
            }
        }

        private bool ValidateBorrower(string studentID)
        {
            string query = @"SELECT Borrower_Id
                             FROM borrowers
                             WHERE Student_Id = @Student_Id";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Student_Id", studentID);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return true;
                }
            }

            return false;
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void btnBorrowequipments_Click(object sender, EventArgs e)
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtQuantity.Clear();
            txtPurpose.Clear();
            dtpBorrowDate.Value = DateTime.Now;
            dtpReturnDate.Value = DateTime.Now;
            lblAvailable_Quantity.Text = "";
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            cameraCancellation?.Cancel();
        }

        private void btnUseQR_Click(object sender, EventArgs e)
        {
            btnScanQR.Visible = true;
            btnStopCamera.Visible = true;
            dgvDisplay.Visible = false;
            picCamera.Visible = true;
            btnUseQR.Visible = false;
            lblScanEquipment.Visible = true;
            btnBorrow.Visible = false;
            btnClear.Visible = false;
            lblBorrowingTransactions.Visible = false;

            btnBack.Visible = true;
            btnBack.Location = new System.Drawing.Point(206, 578);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            btnUseQR.Visible = true;
            dgvDisplay.Visible = true;
            pnlDesign.Visible = true;
            btnScanQR.Visible = false;
            btnStopCamera.Visible = false;
            picCamera.Visible = false;
            btnBack.Visible = false;
            lblScanEquipment.Visible = false;
            btnBorrow.Visible = true;
            btnClear.Visible = true;
            lblBorrowingTransactions.Visible = true;
        }

        private void cmbEquipment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEquipment.SelectedValue == null)
                return;

            if (!int.TryParse(cmbEquipment.SelectedValue.ToString(),
                out int equipmentID))
                return;

            string query = @"SELECT Available_Quantity
                             FROM equipments
                             WHERE equipment_id = @Equipment_Id";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Equipment_Id", equipmentID);

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    lblAvailable_Quantity.Text = result.ToString();
                }
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Allow only digits and Backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }

        }
    }
}