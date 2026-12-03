using MySql.Data.MySqlClient;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Sports_Equipment_Borrowing_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private SerialPort gsmPort;
        private bool isCheckingOverdueSMS = false;
        private void LoadDashboardCounts()
        {
            using (MySqlConnection conn = Connect_Database.GetConnection())
            {
                // 1. Total Equipment
                string query1 = @"
            SELECT COALESCE(SUM(Total_Quantity), 0)
            FROM equipments";

                using (MySqlCommand cmd = new MySqlCommand(query1, conn))
                {
                    lblTotalEquipment.Text = cmd.ExecuteScalar().ToString();
                }


                // 2. Currently Borrowed
                string query2 = @"
            SELECT COALESCE(SUM(bd.Quantity - bd.Quantity_Returned), 0)
            FROM borrowing_details bd
            INNER JOIN borrowings b
                ON bd.Borrowing_Id = b.Borrowing_Id
            WHERE bd.Quantity > bd.Quantity_Returned";

                using (MySqlCommand cmd = new MySqlCommand(query2, conn))
                {
                    lblCurrentlyBorrowed.Text = cmd.ExecuteScalar().ToString();
                }


                // 3. Overdue Returns
                string query3 = @"
            SELECT COALESCE(SUM(bd.Quantity - bd.Quantity_Returned), 0)
            FROM borrowing_details bd
            INNER JOIN borrowings b
                ON bd.Borrowing_Id = b.Borrowing_Id
            WHERE bd.Quantity > bd.Quantity_Returned
            AND b.Expected_Return_Date < CURDATE()";

                using (MySqlCommand cmd = new MySqlCommand(query3, conn))
                {
                    lblOverdueReturns.Text = cmd.ExecuteScalar().ToString();
                }
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)

        {
            LoadRecentBorrowings();
            LoadDashboardCounts();

            

        }
        private void dgvRecentHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvRecentHistory.Rows[e.RowIndex];

            string status = Convert.ToString(
                row.Cells["Borrowing_Status"].Value
            );

            if (status == "Returned")
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
            else if (status == "Overdue")
            {
                row.DefaultCellStyle.BackColor = Color.LightCoral;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.LightBlue;
            }

            row.DefaultCellStyle.ForeColor = Color.Black;
        }

        private void LoadRecentBorrowings()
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
        ORDER BY b.Borrowing_Id DESC
        LIMIT 10";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvRecentHistory.DataSource = dt;
            }
        }



        private void button5_Click(object sender, EventArgs e)
        {
            Borrowing_History borrowing_History = new Borrowing_History();
            borrowing_History.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Borrowers borrow = new Borrowers();
            borrow.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Equipment equipment = new Equipment();
            equipment.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Borrow_Equipment borrow = new Borrow_Equipment();
            borrow.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Return_Equipment ret = new Return_Equipment();
            ret.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Reports report = new Reports();
            report.Show();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Activated(object sender, EventArgs e)
        {
            LoadRecentBorrowings();
        }

        private void dgvRecentHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
