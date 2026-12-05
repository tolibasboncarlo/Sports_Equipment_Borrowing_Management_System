using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sports_Equipment_Borrowing_Management_System
{
    public partial class Borrowers : Form
    {
        public Borrowers()
        {
            InitializeComponent();
        }

        private void Borrowers_Load(object sender, EventArgs e)
        {

            btnUpdate.Location = new Point(416, 244);
            btnDelete.Location = new Point(552, 244);
            txtStudentId.PlaceholderText = "Enter Student ID";
            txtFirstName.PlaceholderText = "Enter First Name";
            txtContactNo.PlaceholderText = "Enter Contact Number";
            txtLastName.PlaceholderText = "Enter Last Name";
            txtMiddleName.PlaceholderText = "Enter Middle Name";
            txtSearch.PlaceholderText = "Enter Borrower Id";
            txtSearchStudentId.PlaceholderText = "Search Student Id";

            LoadCourseAndYear();

            Connect_Database.getMaxID();
            lblID.Text = Instantiate.recordChecker.MaxID.ToString();

            Connect_Database.displayData(dgvDisplay);
            LoadBorrowersTable();

        }

        public void LoadBorrowersTable()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            // 1. Fixed query: Removed single quotes so it reads the actual column data, 
            // and added IFNULL so middle names don't break the spacing if they are empty.
            //string query = "SELECT Id, Student_Id, CONCAT(First_Name, ' ', IFNULL(Middle_Name, ''), ' ', Last_Name) AS 'Full Name', Course_Year, Contact_No FROM borrowers;";
            string query = @"
    SELECT
        Borrower_Id,
        Student_Id,
        First_Name,
        Middle_Name,
        Last_Name,
        Course,
        Year_Level,
        Contact_No
    FROM borrowers";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // 2. Bind the DataTable directly to your DataGridView
                        dgvDisplay.DataSource = dt;
                    }
                }
            }
        }
        private void ClearFormExceptID()
        {
            // Clears textboxes so you are ready for the next entry
            // Call this whenever you clear your form or want to reset to the next upcoming ID
            Connect_Database.getMaxID();
            lblID.Text = Instantiate.recordChecker.MaxID.ToString();
            txtStudentId.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbYear.SelectedIndex = -1;
            txtContactNo.Clear();
            txtSearch.Clear();
            // Note: We leave the ID label alone so the user can still read it after saving!
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. VALIDATION

            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("Please enter the Student ID.", "Missing Information");
                txtStudentId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter the First Name.", "Missing Information");
                txtFirstName.Focus();
                return;
            }

            // Middle Name is optional

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter the Last Name.", "Missing Information");
                txtLastName.Focus();
                return;
            }

            if (cmbCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Course.", "Missing Information");
                cmbCourse.Focus();
                return;
            }

            if (cmbYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Year Level.", "Missing Information");
                cmbYear.Focus();
                return;
            }

            string contactNumber = txtContactNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(contactNumber))
            {
                MessageBox.Show("Please enter the Contact Number.", "Missing Information");
                txtContactNo.Focus();
                return;
            }

            if (contactNumber.Length != 11 ||
                !contactNumber.All(char.IsDigit))
            {
                MessageBox.Show("Contact Number must contain exactly 11 digits.",
                                "Invalid Contact Number");
                txtContactNo.Focus();
                return;
            }

            // 2. DATABASE CONNECTION

            string connectionString =
                "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            string query = @"
        INSERT INTO borrowers
        (Student_Id, First_Name, Middle_Name, Last_Name,
         Course, Contact_No, Year_Level)
        VALUES
        (@Student_Id, @First_Name, @Middle_Name, @Last_Name,
         @Course, @Contact_No, @Year_Level);

        SELECT LAST_INSERT_ID();";

            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    // 3. PARAMETERS

                    command.Parameters.AddWithValue("@Student_Id",
                        txtStudentId.Text.Trim());

                    command.Parameters.AddWithValue("@First_Name",
                        txtFirstName.Text.Trim());

                    command.Parameters.AddWithValue("@Middle_Name",
                        txtMiddleName.Text.Trim());

                    command.Parameters.AddWithValue("@Last_Name",
                        txtLastName.Text.Trim());

                    command.Parameters.AddWithValue("@Course",
                        cmbCourse.SelectedValue.ToString());

                    command.Parameters.AddWithValue("@Year_Level",
                        cmbYear.SelectedValue.ToString());

                    command.Parameters.AddWithValue("@Contact_No",
                        contactNumber);

                    try
                    {
                        connection.Open();

                        // 4. SAVE RECORD

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            string newId = result.ToString();

                            lblID.Text = newId;

                            MessageBox.Show(
                                $"Borrower record added successfully!\nGenerated Borrower ID: {newId}",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            LoadBorrowersTable();

                            ClearFormExceptID();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "General Error:\n" + ex.Message,
                            "Error");
                    }
                }
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE borrowers SET " +
                "Student_Id = @Student_Id, " +
                "First_Name = @First_Name, " +
                "Middle_Name = @Middle_Name, " +
                "Last_Name = @Last_Name, " +
                "Course = @Course, " +
                "Year_Level = @Year_Level, " +
                "Contact_No = @Contact_No " +
                "WHERE Borrower_Id = @Borrower_Id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
    {
        { "@Borrower_Id", lblID.Text.Trim() },
        { "@Student_Id", txtStudentId.Text.Trim() }, // <-- Added this missing parameter!
        { "@First_Name", txtFirstName.Text.Trim() },
        { "@Middle_Name", txtMiddleName.Text.Trim() },
        { "@Last_Name", txtLastName.Text.Trim() },
        { "@Course", cmbCourse.Text.Trim() },
        { "@Year_Level", cmbYear.Text.Trim() },
        { "@Contact_No", txtContactNo.Text.Trim() }
    };

            Connect_Database.saveUpdateDeleteData(query, parameters);
            Connect_Database.displayData(dgvDisplay);

            MessageBox.Show("Updated Succesful");

            btnSave.Visible = true;
            btnClear.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;

            ClearFormExceptID();
            LoadBorrowersTable();
        }
        private void LoadCourseAndYear()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                // Load Courses
                string courseQuery = "SELECT Course_Name FROM courses ORDER BY Course_Name";

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(courseQuery, conn))
                {
                    DataTable courseTable = new DataTable();
                    adapter.Fill(courseTable);

                    cmbCourse.DataSource = courseTable;
                    cmbCourse.DisplayMember = "Course_Name";
                    cmbCourse.ValueMember = "Course_Name";
                    cmbCourse.SelectedIndex = -1;
                }

                // Load Year Levels
                string yearQuery = "SELECT Year_Name FROM year_levels ORDER BY Year_Id";

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(yearQuery, conn))
                {
                    DataTable yearTable = new DataTable();
                    adapter.Fill(yearTable);

                    cmbYear.DataSource = yearTable;
                    cmbYear.DisplayMember = "Year_Name";
                    cmbYear.ValueMember = "Year_Name";
                    cmbYear.SelectedIndex = -1;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFormExceptID();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {


            string query = "SELECT * FROM borrowers WHERE Borrower_Id=@Borrower_Id";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@Borrower_Id", txtSearch.Text}
            };
            Borrowers_Class borrowers = Connect_Database.searchAndGetPersonalInfo(query, parameters);


            if (borrowers != null)
            {
                btnUpdate.Enabled = true;
                btnClear.Enabled = true;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
                btnSave.Visible = false;
                btnClear.Visible = false;

                // Display data in the controls
                lblID.Text = borrowers.Borrower_Id.ToString();
                txtStudentId.Text = borrowers.Student_Id.ToString();
                txtFirstName.Text = borrowers.FirstName;
                txtMiddleName.Text = borrowers.MiddleName;
                txtLastName.Text = borrowers.LastName;
                cmbCourse.Text = borrowers.Course.ToString();
                cmbYear.Text = borrowers.Year_Level.ToString();
                txtContactNo.Text = borrowers.Contact_No;
            }
            else
            {
                MessageBox.Show("No records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                // Fixed: Changed ID_Number to Id to match your database schema
                string query = "DELETE FROM borrowers WHERE Borrower_Id = @Borrower_Id";

                Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "@Borrower_Id", lblID.Text.Trim() }
        };
                btnSave.Visible = true;
                btnClear.Visible = true;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
                Connect_Database.saveUpdateDeleteData(query, parameters);
                Connect_Database.displayData(dgvDisplay);
                LoadBorrowersTable();
                ClearFormExceptID();
            }
        }

        private void txtContactNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrowers_Click(object sender, EventArgs e)
        {

        }

        private void dgvDisplay_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtContactNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearchStudentId_Click(object sender, EventArgs e)
        {


            string query = "SELECT * FROM borrowers WHERE Student_Id=@Student_Id";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@Student_Id", txtSearchStudentId.Text}
            };
            Borrowers_Class borrowers = Connect_Database.searchAndGetPersonalInfo(query, parameters);


            if (borrowers != null)
            {
                btnUpdate.Enabled = true;
                btnClear.Enabled = true;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
                btnSave.Visible = false;
                btnClear.Visible = false;

                // Display data in the controls
                lblID.Text = borrowers.Borrower_Id.ToString();
                txtStudentId.Text = borrowers.Student_Id.ToString();
                txtFirstName.Text = borrowers.FirstName;
                txtMiddleName.Text = borrowers.MiddleName;
                txtLastName.Text = borrowers.LastName;
                cmbCourse.Text = borrowers.Course.ToString();
                cmbYear.Text = borrowers.Year_Level.ToString();
                txtContactNo.Text = borrowers.Contact_No;
            }
            else
            {
                MessageBox.Show("No records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}


