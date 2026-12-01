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
    public partial class Borrowing_History : Form
    {
        public Borrowing_History()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Borrowers borrowers = new Borrowers();
            borrowers.Show();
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
            Borrow_Equipment borrow_Equipment = new Borrow_Equipment();
            borrow_Equipment.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Return_Equipment Return_Equipment = new Return_Equipment();
            Return_Equipment.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Reports reports = new Reports();
            reports.Show();
            this.Hide();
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

        private void button3_Click_1(object sender, EventArgs e)
        {
            Borrow_Equipment borrow_Equipment = new Borrow_Equipment();
            borrow_Equipment.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Return_Equipment return_Equipment = new Return_Equipment();
            return_Equipment.Show();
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

        private void btnBorrowingHistory_Click(object sender, EventArgs e)
        {

        }

        private void Borrowing_History_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("All");
            cmbStatus.Items.Add("Borrowed");
            cmbStatus.Items.Add("Partially Returned");
            cmbStatus.Items.Add("Returned");

            cmbStatus.SelectedIndex = 0;
            txtSearch.PlaceholderText = "Enter Student Id";

            LoadBorrowingHistory();
        }

        private void LoadBorrowingHistory(string search = "", string status = "All")
        {
            string query = @"
        SELECT
            b.Borrowing_Id,
            br.Student_Id,
            CONCAT(br.First_Name, ' ', br.Last_Name) AS Borrower_Name,
            e.Equipment_Name,
            bd.Quantity AS Borrowed_Quantity,
            bd.Quantity_Returned,
            (bd.Quantity - bd.Quantity_Returned) AS Remaining_Quantity,
            b.Borrow_Date,
            b.Expected_Return_Date,
            b.Borrowing_Status
        FROM borrowings b
        INNER JOIN borrowers br
            ON b.Borrower_Id = br.Borrower_Id
        INNER JOIN borrowing_details bd
            ON b.Borrowing_Id = bd.Borrowing_Id
        INNER JOIN equipments e
            ON bd.equipment_id = e.equipment_id
        WHERE
            (br.Student_Id LIKE @Search
            OR br.First_Name LIKE @Search
            OR br.Last_Name LIKE @Search
            OR e.Equipment_Name LIKE @Search)
            AND (@Status = 'All' OR b.Borrowing_Status = @Status)
        ORDER BY b.Borrowing_Id DESC";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                cmd.Parameters.AddWithValue("@Status", status);

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvHistory.DataSource = dt;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            string status = cmbStatus.Text;

            LoadBorrowingHistory(search, status);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;

            LoadBorrowingHistory();

        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedIndex < 0)
                return;

            string search = txtSearch.Text.Trim();
            string status = cmbStatus.Text;

            LoadBorrowingHistory(search, status);
        }
    }
}
