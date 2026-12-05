using MySql.Data.MySqlClient;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sports_Equipment_Borrowing_Management_System
{
    public partial class Equipment : Form
    {
        public Equipment()
        {
            InitializeComponent();
        }
        public void LoadEquipmentsTable()
        {
            string connectionString = "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            // 1. Fixed query: Removed single quotes so it reads the actual column data, 

            string query = "Select equipment_id, equipment_name, category, total_quantity from equipments";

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
            Connect_Database.getMaxIDEquipments();
            lblEquipmentId.Text = Instantiate.recordChecker.MaxID.ToString();
            txtEquipmentName.Clear();
            txtTotalQuantity.Clear();
            cmbCategory.SelectedIndex = 0;
            txtSearch.Clear();
            // Note: We leave the ID label alone so the user can still read it after saving!
        }

        private void LoadEquipment()
        {
            string query = @"SELECT
                        equipment_id,
                        Equipment_Name,
                        Category,
                        Total_Quantity,
                        Available_Quantity
                     FROM equipments";

            using (MySqlConnection conn = Connect_Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvDisplay.DataSource = dt;
            }
        }

        private void Equipment_Load(object sender, EventArgs e)
        {
            btnUpdate.Location = new Point(552, 173);
            btnDelete.Location = new Point(416, 173);
            btnBack.Location = new Point(14, 135);
            txtSearch.PlaceholderText = "Search Equipment ID";
            txtEquipmentName.PlaceholderText = "Enter Equipment Name";
            txtTotalQuantity.PlaceholderText = "Enter Total Quantity";



            Connect_Database.getMaxIDEquipments();
            lblEquipmentId.Text = Instantiate.recordChecker.MaxID.ToString();

            Connect_Database.displayDataEquipments(dgvDisplay);

            //LoadEquipmentsTable();
            LoadCategories();
            LoadEquipment();
        }

        private void GenerateQRCode(string equipmentID)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(
                equipmentID, QRCodeGenerator.ECCLevel.Q))
            {
                PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);

                byte[] qrCodeBytes = qrCode.GetGraphic(20);

                using (MemoryStream ms = new MemoryStream(qrCodeBytes))
                using (Image tempImage = Image.FromStream(ms))
                {
                    picQRCode.Image?.Dispose();
                    picQRCode.Image = new Bitmap(tempImage);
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Validate
            if (string.IsNullOrWhiteSpace(txtEquipmentName.Text))
            {
                MessageBox.Show("Please enter the equipment name.", "Missing data");
                return;
            }
            if (cmbCategory.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a category.", "Missing data");
                return;
            }
            if (!int.TryParse(txtTotalQuantity.Text.Trim(), out int totalQty) || totalQty < 1)
            {
                MessageBox.Show("Total quantity must be a whole number of 1 or more.", "Invalid quantity");
                return;
            }

            // 2. Fill the object
            var equipment = new Equipment_Class
            {
                equipment_name = txtEquipmentName.Text.Trim(),
                category = cmbCategory.Text.Trim(),
                total_quantity = totalQty,
            };


            string connectionString =
                "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // 3. Does this equipment already exist?
                    string checkQuery = "SELECT equipment_id FROM equipments " +
                                        "WHERE equipment_name = @name AND category = @category";
                    object existingId;
                    using (var check = new MySqlCommand(checkQuery, connection))
                    {
                        check.Parameters.AddWithValue("@name", equipment.equipment_name);
                        check.Parameters.AddWithValue("@category", equipment.category);
                        existingId = check.ExecuteScalar();
                    }

                    if (existingId != null)
                    {
                        // 4a. Yes: ask, then add to the existing stock
                        var confirm = MessageBox.Show(
                            $"This equipment already exists.\nAdd {totalQty} to its stock?",
                            "Add stock", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (confirm != DialogResult.Yes) return;

                        string addQuery = "UPDATE equipments " +
                    "SET total_quantity = total_quantity + @qty, " +
                    "available_quantity = available_quantity + @qty " +
                    "WHERE equipment_id = @equipment_id";
                        using (var add = new MySqlCommand(addQuery, connection))
                        {
                            add.Parameters.AddWithValue("@qty", totalQty);
                            add.Parameters.AddWithValue("@equipment_id", existingId);
                            add.ExecuteNonQuery();
                        }
                        lblEquipmentId.Text = existingId.ToString();
                        ClearFormExceptID();
                        MessageBox.Show($"Added {totalQty} to the existing stock.", "Success");

                    }
                    else
                    {
                        // 4b. No: insert a new row
                        string insertQuery =
      "INSERT INTO equipments " +
      "(equipment_name, category, total_quantity, available_quantity) " +
      "VALUES (@equipment_name, @category, @total_quantity, @total_quantity); " +
      "SELECT LAST_INSERT_ID();";
                        using (var insert = new MySqlCommand(insertQuery, connection))
                        {
                            insert.Parameters.AddWithValue("@equipment_name", equipment.equipment_name);
                            insert.Parameters.AddWithValue("@category", equipment.category);
                            insert.Parameters.AddWithValue("@total_quantity", equipment.total_quantity);

                            object newId = insert.ExecuteScalar();
                            lblEquipmentId.Text = newId.ToString();
                            MessageBox.Show($"Equipment added successfully!\nEquipment ID: {newId}", "Success");
                        }
                    }
                }
                LoadEquipmentsTable();
                ClearFormExceptID();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the equipment:\n" + ex.Message, "Error");
            }
        }
        private void btnEquipment_Click(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadCategories()
        {
            string connectionString =
                "Server=127.0.0.1;Port=3306;Database=Sports_Equipment_Management_System;Uid=root;Pwd=;";

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                using (var command = new MySqlCommand(
                    "SELECT category_name FROM categories ORDER BY category_name", connection))
                {
                    connection.Open();
                    cmbCategory.Items.Clear();
                    cmbCategory.Items.Add("Select category");   // index 0 placeholder

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            cmbCategory.Items.Add(reader.GetString(0));
                    }
                }
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load categories:\n" + ex.Message, "Error");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string query = "SELECT * FROM equipments WHERE equipment_id=@equipment_id";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@equipment_id", txtSearch.Text}
            };
            Equipment_Class equipments = Connect_Database.searchAndGetEquipmentInfo(query, parameters);


            if (equipments != null)
            {
                btnQR.Visible = true;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
                btnSave.Visible = false;
                btnClear.Visible = false;
                btnReturn.Location = new Point(848, 237);
                btnSearch.Visible = false;
                btnReturn.Visible = true;

                // Display data in the controls
                lblEquipmentId.Text = equipments.equipment_id.ToString();
                txtEquipmentName.Text = equipments.equipment_name.ToString();
                txtTotalQuantity.Text = equipments.total_quantity.ToString();
                lblAvailableQuantity.Visible = true;
                lblAvailable_Quantity.Visible = true;
                lblAvailable_Quantity.Text = equipments.available_quantity.ToString();
                cmbCategory.Text = equipments.category.ToString();



            }
            else
            {
                MessageBox.Show("No records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSearch.Clear();
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // 1. Validate equipment name
            if (string.IsNullOrWhiteSpace(txtEquipmentName.Text))
            {
                MessageBox.Show("Please enter the equipment name.", "Missing data");
                return;
            }

            // 2. Validate category
            if (cmbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a category.", "Missing data");
                return;
            }

            // 3. Validate quantity
            if (!int.TryParse(txtTotalQuantity.Text.Trim(), out int totalQty) || totalQty < 1)
            {
                MessageBox.Show("Total quantity must be a whole number of 1 or more.", "Invalid quantity");
                return;
            }

            // 4. Update equipment and ADD to existing stock
            string query = "UPDATE equipments SET " +
                           "Equipment_Name = @Equipment_Name, " +
                           "Category = @Category, " +
                           "Total_Quantity = Total_Quantity + @Total_Quantity " +
                           "WHERE equipment_id = @equipment_id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
    {
        { "@equipment_id", lblEquipmentId.Text.Trim() },
        { "@Equipment_Name", txtEquipmentName.Text.Trim() },
        { "@Category", cmbCategory.Text.Trim() },
        { "@Total_Quantity", totalQty }
    };

            try
            {
                Connect_Database.saveUpdateDeleteData(query, parameters);

                MessageBox.Show("Equipment stock updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the DataGridView
                LoadEquipmentsTable();

                // Reset buttons
                btnSave.Visible = true;
                btnClear.Visible = true;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;

                ClearFormExceptID();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating equipment:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEquipmentName.Clear();
            cmbCategory.SelectedIndex = 0;
            txtTotalQuantity.Clear();
            lblAvailable_Quantity.Text = " ";
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                // Fixed: Changed ID_Number to Id to match your database schema
                string query = "DELETE FROM equipments WHERE equipment_id = @equipment_id";

                Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "@equipment_id", lblEquipmentId.Text.Trim() }
        };
                btnSave.Visible = true;
                btnClear.Visible = true;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
                Connect_Database.saveUpdateDeleteData(query, parameters);
                Connect_Database.displayData(dgvDisplay);
                LoadEquipmentsTable();
                ClearFormExceptID();
            }
        }

        private void btnGenerateQR_Click(object sender, EventArgs e)
        {
            GenerateQRCode(lblEquipmentId.Text);
        }

        private void btnQR_Click(object sender, EventArgs e)
        {
            btnBack.Location = new Point(449, 248);
            dgvDisplay.Visible = false;
            pnlDesign.Visible = false;
            txtSearch.Visible = false;
            btnSearch.Visible = false;
            picQRCode.Visible = true;
            btnQR.Visible = false;
            btnBack.Visible = true;
            btnGenerateQR.Visible = true;
            btnPrint.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnSave.Visible = false;
            btnClear.Visible = false;
            btnReturn.Visible = false;
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            btnClear.Visible = true;
            btnBack.Visible = false;
            dgvDisplay.Visible = true;
            txtSearch.Visible = true;
            btnSearch.Visible = true;
            picQRCode.Visible = false;
            btnGenerateQR.Visible = false;
            pnlDesign.Visible = true;
            btnPrint.Visible = false;
            lblAvailable_Quantity.Text = " ";
            lblAvailableQuantity.Visible = false;
            lblAvailable_Quantity.Visible = false;


            ClearFormExceptID();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            // Check if a QR code exists
            if (picQRCode.Image == null)
            {
                MessageBox.Show("Please generate a QR code first.",
                    "No QR Code",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Get the existing QR code image
            Image qrImage = picQRCode.Image;

            // Get the selected equipment ID
            string equipmentID = lblEquipmentId.Text;

            PrintDocument printDoc = new PrintDocument();

            printDoc.DefaultPageSettings.Margins =
                new Margins(50, 50, 50, 50);

            // Printing instructions
            printDoc.PrintPage += (s, ev) =>
            {
                int qrSize = 180;

                // Center the QR code horizontally
                int x = ev.MarginBounds.Left +
                        (ev.MarginBounds.Width - qrSize) / 2;

                int y = ev.MarginBounds.Top + 30;

                // Draw QR code
                ev.Graphics.DrawImage(
                    qrImage,
                    x,
                    y,
                    qrSize,
                    qrSize
                );

                // Draw equipment ID below QR code
                using (Font font = new Font("Arial", 12, FontStyle.Bold))
                {
                    StringFormat format = new StringFormat();
                    format.Alignment = StringAlignment.Center;

                    ev.Graphics.DrawString(
                        "Equipment ID: " + equipmentID,
                        font,
                        Brushes.Black,
                        new RectangleF(
                            ev.MarginBounds.Left,
                            y + qrSize + 15,
                            ev.MarginBounds.Width,
                            30
                        ),
                        format
                    );
                }
            };

            // Show print preview
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = printDoc;
                preview.Width = 800;
                preview.Height = 600;

                preview.ShowDialog();
            }

            printDoc.Dispose();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            btnClear.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            lblAvailable_Quantity.Text = " ";
            btnReturn.Visible = false;
            btnSearch.Visible = true;
            txtEquipmentName.Clear();
            txtTotalQuantity.Clear();
            btnQR.Visible = false;
            lblAvailableQuantity.Visible = false;
            lblAvailable_Quantity.Visible = false;


            ClearFormExceptID();
        }

        private void txtTotalQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}

