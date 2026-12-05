namespace Sports_Equipment_Borrowing_Management_System
{
    partial class Equipment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Equipment));
            panel1 = new Panel();
            panel12 = new Panel();
            label3 = new Label();
            btnReports = new Button();
            label2 = new Label();
            btnBorrowingHistory = new Button();
            btnReturnEquipment = new Button();
            btnBorrowEquipment = new Button();
            btnEquipment = new Button();
            btnBorrowers = new Button();
            btnDashboard = new Button();
            panel4 = new Panel();
            btnLogout = new Button();
            label1 = new Label();
            panel13 = new Panel();
            panel3 = new Panel();
            panel2 = new Panel();
            btnReturn = new Button();
            lblAvailable_Quantity = new Label();
            lblAvailableQuantity = new Label();
            picQRCode = new PictureBox();
            btnPrint = new Button();
            btnBack = new Button();
            btnQR = new Button();
            btnGenerateQR = new Button();
            cmbCategory = new ComboBox();
            txtTotalQuantity = new TextBox();
            btnDelete = new Button();
            lblEquipmentId = new Label();
            dgvDisplay = new DataGridView();
            lblEquip_ID = new Label();
            lblCategory = new Label();
            btnSave = new Button();
            lblTotalQuantity = new Label();
            lblEquipmentName = new Label();
            txtEquipmentName = new TextBox();
            pnlDesign = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnClear = new Button();
            btnUpdate = new Button();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisplay).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 58, 117);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel12);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnReports);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnBorrowingHistory);
            panel1.Controls.Add(btnReturnEquipment);
            panel1.Controls.Add(btnBorrowEquipment);
            panel1.Controls.Add(btnEquipment);
            panel1.Controls.Add(btnBorrowers);
            panel1.Controls.Add(btnDashboard);
            panel1.Controls.Add(panel4);
            panel1.Location = new Point(-2, -5);
            panel1.Name = "panel1";
            panel1.Size = new Size(258, 815);
            panel1.TabIndex = 7;
            // 
            // panel12
            // 
            panel12.BackgroundImage = (Image)resources.GetObject("panel12.BackgroundImage");
            panel12.BackgroundImageLayout = ImageLayout.Zoom;
            panel12.Location = new Point(36, 12);
            panel12.Name = "panel12";
            panel12.Size = new Size(181, 141);
            panel12.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(120, 177, 238);
            label3.Location = new Point(60, 213);
            label3.Name = "label3";
            label3.Size = new Size(157, 25);
            label3.TabIndex = 1;
            label3.Text = "Equipment Room";
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(15, 23, 42);
            btnReports.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnReports.ForeColor = Color.FromArgb(196, 211, 221);
            btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnReports.Location = new Point(-1, 586);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(258, 49);
            btnReports.TabIndex = 6;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += button7_Click_1;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Black", 28.2F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(196, 211, 221);
            label2.Location = new Point(60, 153);
            label2.Name = "label2";
            label2.Size = new Size(161, 60);
            label2.TabIndex = 0;
            label2.Text = "SLSU";
            // 
            // btnBorrowingHistory
            // 
            btnBorrowingHistory.BackColor = Color.FromArgb(15, 23, 42);
            btnBorrowingHistory.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnBorrowingHistory.FlatAppearance.BorderSize = 0;
            btnBorrowingHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnBorrowingHistory.FlatStyle = FlatStyle.Flat;
            btnBorrowingHistory.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnBorrowingHistory.ForeColor = Color.FromArgb(196, 211, 221);
            btnBorrowingHistory.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrowingHistory.Location = new Point(-1, 529);
            btnBorrowingHistory.Name = "btnBorrowingHistory";
            btnBorrowingHistory.Size = new Size(258, 49);
            btnBorrowingHistory.TabIndex = 5;
            btnBorrowingHistory.Text = "Borrowing History";
            btnBorrowingHistory.UseVisualStyleBackColor = false;
            btnBorrowingHistory.Click += button5_Click_1;
            // 
            // btnReturnEquipment
            // 
            btnReturnEquipment.BackColor = Color.FromArgb(15, 23, 42);
            btnReturnEquipment.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnReturnEquipment.FlatAppearance.BorderSize = 0;
            btnReturnEquipment.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnReturnEquipment.FlatStyle = FlatStyle.Flat;
            btnReturnEquipment.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnReturnEquipment.ForeColor = Color.FromArgb(196, 211, 221);
            btnReturnEquipment.ImageAlign = ContentAlignment.MiddleLeft;
            btnReturnEquipment.Location = new Point(-1, 472);
            btnReturnEquipment.Name = "btnReturnEquipment";
            btnReturnEquipment.Size = new Size(258, 49);
            btnReturnEquipment.TabIndex = 4;
            btnReturnEquipment.Text = "Return Equipment";
            btnReturnEquipment.UseVisualStyleBackColor = false;
            btnReturnEquipment.Click += button6_Click_1;
            // 
            // btnBorrowEquipment
            // 
            btnBorrowEquipment.BackColor = Color.FromArgb(15, 23, 42);
            btnBorrowEquipment.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnBorrowEquipment.FlatAppearance.BorderSize = 0;
            btnBorrowEquipment.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnBorrowEquipment.FlatStyle = FlatStyle.Flat;
            btnBorrowEquipment.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnBorrowEquipment.ForeColor = Color.FromArgb(196, 211, 221);
            btnBorrowEquipment.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrowEquipment.Location = new Point(-1, 415);
            btnBorrowEquipment.Name = "btnBorrowEquipment";
            btnBorrowEquipment.Size = new Size(258, 49);
            btnBorrowEquipment.TabIndex = 3;
            btnBorrowEquipment.Text = "Borrow Equipment";
            btnBorrowEquipment.UseVisualStyleBackColor = false;
            btnBorrowEquipment.Click += button3_Click_1;
            // 
            // btnEquipment
            // 
            btnEquipment.BackColor = Color.FromArgb(120, 177, 238);
            btnEquipment.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnEquipment.FlatAppearance.BorderSize = 0;
            btnEquipment.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnEquipment.FlatStyle = FlatStyle.Flat;
            btnEquipment.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnEquipment.ForeColor = Color.FromArgb(15, 23, 42);
            btnEquipment.ImageAlign = ContentAlignment.MiddleLeft;
            btnEquipment.Location = new Point(-1, 358);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Size = new Size(258, 49);
            btnEquipment.TabIndex = 2;
            btnEquipment.Text = "Equipment";
            btnEquipment.UseVisualStyleBackColor = false;
            btnEquipment.Click += btnEquipment_Click;
            // 
            // btnBorrowers
            // 
            btnBorrowers.BackColor = Color.FromArgb(15, 23, 42);
            btnBorrowers.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnBorrowers.FlatAppearance.BorderSize = 0;
            btnBorrowers.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnBorrowers.FlatStyle = FlatStyle.Flat;
            btnBorrowers.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnBorrowers.ForeColor = Color.FromArgb(196, 211, 221);
            btnBorrowers.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrowers.Location = new Point(-1, 301);
            btnBorrowers.Name = "btnBorrowers";
            btnBorrowers.Size = new Size(258, 49);
            btnBorrowers.TabIndex = 1;
            btnBorrowers.Text = "Borrowers";
            btnBorrowers.UseVisualStyleBackColor = false;
            btnBorrowers.Click += button2_Click_1;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(15, 23, 42);
            btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(196, 211, 221);
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(-1, 244);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(258, 49);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += button1_Click_1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(11, 18, 32);
            panel4.Controls.Add(btnLogout);
            panel4.Location = new Point(3, 666);
            panel4.Name = "panel4";
            panel4.Size = new Size(254, 148);
            panel4.TabIndex = 3;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(11, 18, 32);
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(196, 211, 221);
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(3, 72);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(258, 49);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Log Out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += button9_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(196, 211, 221);
            label1.Location = new Point(3, 28);
            label1.Name = "label1";
            label1.Size = new Size(310, 67);
            label1.TabIndex = 1;
            label1.Text = "EQUIPMENT";
            // 
            // panel13
            // 
            panel13.BackgroundImage = (Image)resources.GetObject("panel13.BackgroundImage");
            panel13.BackgroundImageLayout = ImageLayout.Stretch;
            panel13.Location = new Point(552, 13);
            panel13.Name = "panel13";
            panel13.Size = new Size(682, 115);
            panel13.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 58, 117);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(panel13);
            panel3.Location = new Point(262, -5);
            panel3.Name = "panel3";
            panel3.Size = new Size(998, 122);
            panel3.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(btnReturn);
            panel2.Controls.Add(lblAvailable_Quantity);
            panel2.Controls.Add(lblAvailableQuantity);
            panel2.Controls.Add(picQRCode);
            panel2.Controls.Add(btnPrint);
            panel2.Controls.Add(btnBack);
            panel2.Controls.Add(btnQR);
            panel2.Controls.Add(btnGenerateQR);
            panel2.Controls.Add(cmbCategory);
            panel2.Controls.Add(txtTotalQuantity);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(lblEquipmentId);
            panel2.Controls.Add(dgvDisplay);
            panel2.Controls.Add(lblEquip_ID);
            panel2.Controls.Add(lblCategory);
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(lblTotalQuantity);
            panel2.Controls.Add(lblEquipmentName);
            panel2.Controls.Add(txtEquipmentName);
            panel2.Controls.Add(pnlDesign);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(btnClear);
            panel2.Controls.Add(btnUpdate);
            panel2.Location = new Point(262, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(984, 670);
            panel2.TabIndex = 11;
            panel2.Paint += panel2_Paint;
            // 
            // btnReturn
            // 
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnReturn.Location = new Point(848, 195);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(110, 36);
            btnReturn.TabIndex = 58;
            btnReturn.Text = "RETURN";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Visible = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // lblAvailable_Quantity
            // 
            lblAvailable_Quantity.BackColor = Color.White;
            lblAvailable_Quantity.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailable_Quantity.ForeColor = Color.Black;
            lblAvailable_Quantity.Location = new Point(701, 72);
            lblAvailable_Quantity.Name = "lblAvailable_Quantity";
            lblAvailable_Quantity.Size = new Size(274, 28);
            lblAvailable_Quantity.TabIndex = 57;
            lblAvailable_Quantity.Visible = false;
            // 
            // lblAvailableQuantity
            // 
            lblAvailableQuantity.AutoSize = true;
            lblAvailableQuantity.BackColor = Color.Transparent;
            lblAvailableQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAvailableQuantity.ForeColor = Color.White;
            lblAvailableQuantity.Location = new Point(542, 72);
            lblAvailableQuantity.Name = "lblAvailableQuantity";
            lblAvailableQuantity.Size = new Size(145, 28);
            lblAvailableQuantity.TabIndex = 56;
            lblAvailableQuantity.Text = "Available Qty:";
            lblAvailableQuantity.Visible = false;
            // 
            // picQRCode
            // 
            picQRCode.BackColor = Color.White;
            picQRCode.BackgroundImageLayout = ImageLayout.Stretch;
            picQRCode.BorderStyle = BorderStyle.FixedSingle;
            picQRCode.Location = new Point(376, 319);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new Size(267, 268);
            picQRCode.TabIndex = 51;
            picQRCode.TabStop = false;
            picQRCode.Visible = false;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(128, 255, 128);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnPrint.Location = new Point(578, 619);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(110, 36);
            btnPrint.TabIndex = 55;
            btnPrint.Text = "Print QR";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Visible = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Blue;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(213, 237);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(110, 36);
            btnBack.TabIndex = 54;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Visible = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnQR
            // 
            btnQR.BackColor = Color.Blue;
            btnQR.FlatAppearance.BorderSize = 0;
            btnQR.FlatStyle = FlatStyle.Flat;
            btnQR.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnQR.ForeColor = Color.White;
            btnQR.Location = new Point(456, 239);
            btnQR.Name = "btnQR";
            btnQR.Size = new Size(110, 36);
            btnQR.TabIndex = 53;
            btnQR.Text = "Show QR";
            btnQR.UseVisualStyleBackColor = false;
            btnQR.Visible = false;
            btnQR.Click += btnQR_Click;
            // 
            // btnGenerateQR
            // 
            btnGenerateQR.BackColor = Color.FromArgb(128, 255, 128);
            btnGenerateQR.FlatAppearance.BorderSize = 0;
            btnGenerateQR.FlatStyle = FlatStyle.Flat;
            btnGenerateQR.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnGenerateQR.Location = new Point(322, 619);
            btnGenerateQR.Name = "btnGenerateQR";
            btnGenerateQR.Size = new Size(110, 36);
            btnGenerateQR.TabIndex = 52;
            btnGenerateQR.Text = "Generate";
            btnGenerateQR.UseVisualStyleBackColor = false;
            btnGenerateQR.Visible = false;
            btnGenerateQR.Click += btnGenerateQR_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.Font = new Font("Segoe UI", 12F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(252, 116);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(274, 36);
            cmbCategory.TabIndex = 50;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // txtTotalQuantity
            // 
            txtTotalQuantity.Font = new Font("Segoe UI", 12F);
            txtTotalQuantity.Location = new Point(701, 14);
            txtTotalQuantity.MaxLength = 11;
            txtTotalQuantity.Name = "txtTotalQuantity";
            txtTotalQuantity.Size = new Size(274, 34);
            txtTotalQuantity.TabIndex = 48;
            txtTotalQuantity.KeyPress += txtTotalQuantity_KeyPress;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnDelete.Location = new Point(10, 195);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 36);
            btnDelete.TabIndex = 45;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Visible = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblEquipmentId
            // 
            lblEquipmentId.BackColor = Color.White;
            lblEquipmentId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEquipmentId.ForeColor = Color.Black;
            lblEquipmentId.Location = new Point(252, 17);
            lblEquipmentId.Name = "lblEquipmentId";
            lblEquipmentId.Size = new Size(274, 28);
            lblEquipmentId.TabIndex = 44;
            // 
            // dgvDisplay
            // 
            dgvDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDisplay.BackgroundColor = Color.White;
            dgvDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDisplay.Location = new Point(43, 312);
            dgvDisplay.Name = "dgvDisplay";
            dgvDisplay.RowHeadersWidth = 51;
            dgvDisplay.Size = new Size(915, 342);
            dgvDisplay.TabIndex = 39;
            // 
            // lblEquip_ID
            // 
            lblEquip_ID.AutoSize = true;
            lblEquip_ID.BackColor = Color.Transparent;
            lblEquip_ID.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEquip_ID.ForeColor = Color.White;
            lblEquip_ID.Location = new Point(44, 20);
            lblEquip_ID.Name = "lblEquip_ID";
            lblEquip_ID.Size = new Size(146, 28);
            lblEquip_ID.TabIndex = 43;
            lblEquip_ID.Text = "Equipment ID:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(44, 120);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(103, 28);
            lblCategory.TabIndex = 42;
            lblCategory.Text = "Category:";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(128, 255, 128);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnSave.Location = new Point(416, 173);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 36);
            btnSave.TabIndex = 33;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblTotalQuantity
            // 
            lblTotalQuantity.AutoSize = true;
            lblTotalQuantity.BackColor = Color.Transparent;
            lblTotalQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalQuantity.ForeColor = Color.White;
            lblTotalQuantity.Location = new Point(542, 20);
            lblTotalQuantity.Name = "lblTotalQuantity";
            lblTotalQuantity.Size = new Size(153, 28);
            lblTotalQuantity.TabIndex = 41;
            lblTotalQuantity.Text = "Total Quantity:";
            // 
            // lblEquipmentName
            // 
            lblEquipmentName.AutoSize = true;
            lblEquipmentName.BackColor = Color.Transparent;
            lblEquipmentName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEquipmentName.ForeColor = Color.White;
            lblEquipmentName.Location = new Point(44, 72);
            lblEquipmentName.Name = "lblEquipmentName";
            lblEquipmentName.Size = new Size(181, 28);
            lblEquipmentName.TabIndex = 27;
            lblEquipmentName.Text = "Equipment Name:";
            // 
            // txtEquipmentName
            // 
            txtEquipmentName.Font = new Font("Segoe UI", 12F);
            txtEquipmentName.Location = new Point(252, 69);
            txtEquipmentName.Name = "txtEquipmentName";
            txtEquipmentName.Size = new Size(274, 34);
            txtEquipmentName.TabIndex = 26;
            // 
            // pnlDesign
            // 
            pnlDesign.BackColor = Color.FromArgb(120, 177, 238);
            pnlDesign.Location = new Point(44, 279);
            pnlDesign.Name = "pnlDesign";
            pnlDesign.Size = new Size(915, 34);
            pnlDesign.TabIndex = 40;
            // 
            // btnSearch
            // 
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnSearch.Location = new Point(848, 237);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 36);
            btnSearch.TabIndex = 38;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.Location = new Point(588, 239);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(257, 34);
            txtSearch.TabIndex = 37;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Silver;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnClear.Location = new Point(552, 173);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 36);
            btnClear.TabIndex = 36;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(128, 128, 255);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnUpdate.Location = new Point(10, 237);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 36);
            btnUpdate.TabIndex = 35;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Visible = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Equipment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(120, 177, 238);
            ClientSize = new Size(1258, 805);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "Equipment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Equipment";
            Load += Equipment_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisplay).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel12;
        private Label label3;
        private Button btnReports;
        private Label label2;
        private Button btnBorrowingHistory;
        private Button btnReturnEquipment;
        private Button btnBorrowEquipment;
        private Button btnEquipment;
        private Button btnBorrowers;
        private Button btnDashboard;
        private Panel panel4;
        private Button btnLogout;
        private Label label1;
        private Panel panel13;
        private Panel panel3;
        private Panel panel2;
        private Button btnDelete;
        private DataGridView dgvDisplay;
        private Label lblEquip_ID;
        private Label lblCategory;
        private Button btnSave;
        private Label lblTotalQuantity;
        private Label lblEquipmentName;
        private TextBox txtEquipmentName;
        private Panel pnlDesign;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnClear;
        private Button btnUpdate;
        private TextBox txtTotalQuantity;
        private ComboBox cmbCategory;
        private Label lblEquipmentId;
        private PictureBox picQRCode;
        private Button btnGenerateQR;
        private Button btnQR;
        private Button btnBack;
        private Button btnPrint;
        private Label lblAvailable_Quantity;
        private Label lblAvailableQuantity;
        private Button btnReturn;
    }
}