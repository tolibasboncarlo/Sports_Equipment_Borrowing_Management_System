using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sports_Equipment_Borrowing_Management_System
{
    public partial class Return_Equipment : Form
    {
        public Return_Equipment()
        {
            InitializeComponent();
        }

        private readonly GSM_Code _gsmCode = new GSM_Code("COM6", 9600);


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

        private void button3_Click_1(object sender, EventArgs e)
        {
            Borrow_Equipment borrow_Equipment = new Borrow_Equipment();
            borrow_Equipment.Show();
            this.Hide();

        }

        private void button6_Click(object sender, EventArgs e)
        {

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

        private void btnSettings_Click(object sender, EventArgs e)
        {

        }

        private void Return_Equipment_Load(object sender, EventArgs e)
        {
            LoadBorrowingRecords();
            dgvReturn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturn.MultiSelect = false;
            txtStudentId.PlaceholderText = "Enter Student Id";
        }
        private void LoadBorrowingRecords()
        {
            string query = @"
        SELECT
            bd.Detail_Id,
            b.Borrowing_Id,
            br.Student_Id,
            CONCAT(br.First_Name, ' ', br.Last_Name) AS Borrower_Name,
            e.Equipment_Name,
            bd.Quantity AS Borrowed_Quantity,
            bd.Quantity_Returned,
            (bd.Quantity - bd.Quantity_Returned) AS Remaining_Quantity,
            b.Borrow_Date,
            b.Expected_Return_Date,
            CASE
                WHEN b.Borrowing_Status <> 'Returned'
                     AND b.Expected_Return_Date < CURDATE()
                THEN 'Overdue'
                ELSE b.Borrowing_Status
            END AS Borrowing_Status
        FROM borrowings b
        INNER JOIN borrowers br
            ON b.Borrower_Id = br.Borrower_Id
        INNER JOIN borrowing_details bd
            ON b.Borrowing_Id = bd.Borrowing_Id
        INNER JOIN equipments e
            ON bd.equipment_id = e.equipment_id
        WHERE bd.Quantity > bd.Quantity_Returned
        ORDER BY b.Borrowing_Id DESC";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvReturn.DataSource = dt;
            }

            dgvReturn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturn.MultiSelect = false;

            if (dgvReturn.Columns.Contains("Detail_Id"))
                dgvReturn.Columns["Detail_Id"].Visible = false;
        }





        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. Check if Student ID is empty
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Please enter a Student ID.");
                LoadBorrowingRecords();
                return;
            }
            // Check if Student ID exists


            // 2. Search for the borrower's outstanding equipment
            string query = @"
        SELECT
            bd.Detail_Id,
            b.Borrowing_Id,
            br.Student_Id,
            CONCAT(br.First_Name, ' ', br.Last_Name) AS Borrower_Name,
            e.Equipment_Name,
            bd.Quantity AS Borrowed_Quantity,
            bd.Quantity_Returned,
            (bd.Quantity - bd.Quantity_Returned) AS Remaining_Quantity,
            b.Borrow_Date,
            b.Expected_Return_Date,
            CASE
                WHEN b.Borrowing_Status <> 'Returned'
                     AND b.Expected_Return_Date < CURDATE()
                THEN 'Overdue'
                ELSE b.Borrowing_Status
            END AS Borrowing_Status
        FROM borrowings b
        INNER JOIN borrowers br
            ON b.Borrower_Id = br.Borrower_Id
        INNER JOIN borrowing_details bd
            ON b.Borrowing_Id = bd.Borrowing_Id
        INNER JOIN equipments e
            ON bd.equipment_id = e.equipment_id
        WHERE bd.Quantity > bd.Quantity_Returned
        ORDER BY b.Borrowing_Id DESC";


            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@StudentID", txtStudentId.Text.Trim());

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvReturn.DataSource = dt;
                }
            }

            // 3. Hide the Detail_ID column
            if (dgvReturn.Columns.Contains("Detail_Id"))
            {
                dgvReturn.Columns["Detail_Id"].Visible = false;
            }

            if (dgvReturn.Rows.Count == 0)
            {
                MessageBox.Show("No outstanding borrowing records found.");

                // Reload all outstanding records
                LoadBorrowingRecords();
            }
        }



        private void dgvReturn_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvReturn.Rows[e.RowIndex];

            lblBorrowingId.Text = Convert.ToString(row.Cells["Borrowing_Id"].Value);
            lblBorrowerName.Text = Convert.ToString(row.Cells["Borrower_Name"].Value);
            lblEquipmentName.Text = Convert.ToString(row.Cells["Equipment_Name"].Value);
            lblBorrowedQuantity.Text = Convert.ToString(row.Cells["Borrowed_Quantity"].Value);
            lblBorrowedReturn.Text = Convert.ToString(row.Cells["Quantity_Returned"].Value);
            lblRemainingQuantity.Text = Convert.ToString(row.Cells["Remaining_Quantity"].Value);
            MessageBox.Show("Nigga");
        }

        private void dgvReturn_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvReturn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvReturn.Rows[e.RowIndex];

            lblBorrowingId.Text =
                row.Cells["Borrowing_Id"].Value.ToString();

            lblBorrowerName.Text =
                row.Cells["Borrower_Name"].Value.ToString();

            lblEquipmentName.Text =
                row.Cells["Equipment_Name"].Value.ToString();

            lblBorrowedQuantity.Text =
                row.Cells["Borrowed_Quantity"].Value.ToString();

            lblBorrowedReturn.Text =
                row.Cells["Quantity_Returned"].Value.ToString();

            lblRemainingQuantity.Text =
                row.Cells["Remaining_Quantity"].Value.ToString();
        }

        private void dgvReturn_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void btnReturn_Click(object sender, EventArgs e)
        {
            // 1. Check if a borrowing record is selected
            if (dgvReturn.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrowing record first.");
                return;
            }

            // 2. Get the selected record
            DataGridViewRow selectedRow = dgvReturn.SelectedRows[0];

            int detailID = Convert.ToInt32(
                selectedRow.Cells["Detail_Id"].Value
            );

            string borrowerName = Convert.ToString(
                selectedRow.Cells["Borrower_Name"].Value
            );

            string equipmentName = Convert.ToString(
                selectedRow.Cells["Equipment_Name"].Value
            );

            // 3. Validate the return quantity
            if (!int.TryParse(txtReturnQuantity.Text, out int returnQty)
                || returnQty <= 0)
            {
                MessageBox.Show("Please enter a valid return quantity.");
                return;
            }

            // Declare borrowingID outside the transaction
            // so it can be used later for the SMS notification.
            int borrowingID = 0;

            using (MySqlConnection conn = Connect_Database.GetConnection())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int equipmentID;
                        int borrowedQty;
                        int alreadyReturned;

                        // 4. Get the selected borrowing record
                        string selectQuery = @"
                    SELECT Borrowing_Id, equipment_id,
                           Quantity, Quantity_Returned
                    FROM borrowing_details
                    WHERE Detail_Id = @Detail_Id
                    FOR UPDATE";

                        using (MySqlCommand cmd =
                            new MySqlCommand(selectQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Detail_Id", detailID);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Borrowing record not found.");

                                borrowingID = Convert.ToInt32(reader["Borrowing_Id"]);
                                equipmentID = Convert.ToInt32(reader["equipment_id"]);
                                borrowedQty = Convert.ToInt32(reader["Quantity"]);
                                alreadyReturned = Convert.ToInt32(reader["Quantity_Returned"]);
                            }
                        }

                        // 5. Calculate remaining quantity
                        int remainingQty = borrowedQty - alreadyReturned;

                        if (returnQty > remainingQty)
                        {
                            throw new Exception(
                                "You can only return " + remainingQty + " item(s)."
                            );
                        }

                        // 6. Update the returned quantity
                        string updateDetailQuery = @"
                    UPDATE borrowing_details
                    SET Quantity_Returned = Quantity_Returned + @ReturnQty
                    WHERE Detail_Id = @Detail_Id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(updateDetailQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ReturnQty", returnQty);
                            cmd.Parameters.AddWithValue("@Detail_Id", detailID);

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception("Failed to update borrowing record.");
                        }

                        // 7. Add returned items back to available stock
                        string updateEquipmentQuery = @"
                    UPDATE equipments
                    SET Available_Quantity = Available_Quantity + @ReturnQty
                    WHERE equipment_id = @Equipment_Id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(updateEquipmentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ReturnQty", returnQty);
                            cmd.Parameters.AddWithValue("@Equipment_Id", equipmentID);

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new Exception("Failed to update equipment stock.");
                        }

                        // 8. Update borrowing status
                        string statusQuery = @"
                    UPDATE borrowings
                    SET Borrowing_Status =
                        CASE
                            WHEN EXISTS (
                                SELECT 1
                                FROM borrowing_details
                                WHERE Borrowing_ID = @Borrowing_Id
                                AND Quantity_Returned < Quantity
                            )
                            THEN 'Partially Returned'
                            ELSE 'Returned'
                        END
                    WHERE Borrowing_Id = @Borrowing_Id";

                        using (MySqlCommand cmd =
                            new MySqlCommand(statusQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Borrowing_Id", borrowingID);
                            cmd.ExecuteNonQuery();
                        }

                        // 9. Save all database changes
                        transaction.Commit();

                        MessageBox.Show(
                            "Equipment successfully returned!",
                            "Return Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Transaction may already be completed.
                        }

                        MessageBox.Show(
                            "Return failed: " + ex.Message,
                            "Return Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        return;
                    }
                }
            }

            // 10. Send SMS notification AFTER successful database commit
            try
            {
                string phoneNumber = "";

                using (MySqlConnection smsConn = Connect_Database.GetConnection())
                {
                    if (smsConn.State != ConnectionState.Open)
                        smsConn.Open();

                    string phoneQuery = @"
                SELECT br.Contact_No
                FROM borrowings b
                INNER JOIN borrowers br
                    ON b.Borrower_Id = br.Borrower_Id
                WHERE b.Borrowing_Id = @Borrowing_Id
                LIMIT 1";

                    using (MySqlCommand smsCmd =
                        new MySqlCommand(phoneQuery, smsConn))
                    {
                        smsCmd.Parameters.AddWithValue("@Borrowing_Id", borrowingID);

                        object result = smsCmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                            phoneNumber = Convert.ToString(result);
                    }
                }

                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    MessageBox.Show(
                        "Return successful, but the borrower's phone number was not found.",
                        "SMS Notification",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    string smsMessage =
                        "Hello " + borrowerName + "! " +
                        "Your equipment return has been successfully recorded. " +
                        "Equipment: " + equipmentName + ". " +
                        "Quantity Returned: " + returnQty + ". " +
                        "Return Date: " + DateTime.Now.ToString("MMMM dd, yyyy") + ". " +
                        "Thank you!";

                    try
                    {
                        _gsmCode.SendSms(phoneNumber, smsMessage);

                        MessageBox.Show(
                            "SMS return notification sent successfully!",
                            "SMS Notification",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception smsEx)
                    {
                        MessageBox.Show(
                            "Equipment was successfully returned, but SMS could not be sent.\n\n" +
                            "GSM Error: " + smsEx.Message,
                            "SMS Notification",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Equipment was successfully returned, but the SMS notification could not be processed.\n\n" +
                    ex.Message,
                    "SMS Notification",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            // 11. Clear the return quantity
            txtReturnQuantity.Clear();

            // 12. Refresh the DataGridView
            LoadBorrowingRecords();

            // 13. Clear the selected record labels
            ClearForms();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            ClearForms();
        }
        void ClearForms()
        {
            lblBorrowingId.Text = "";
            lblBorrowerName.Text = "";
            lblEquipmentName.Text = "";
            lblBorrowedQuantity.Text = "";
            lblBorrowedReturn.Text = "";
            lblRemainingQuantity.Text = "";

        }

        private void txtReturnQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }

}
