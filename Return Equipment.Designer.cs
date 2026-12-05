namespace Sports_Equipment_Borrowing_Management_System
{
    partial class Return_Equipment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Return_Equipment));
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
            panel3 = new Panel();
            label1 = new Label();
            panel13 = new Panel();
            panel2 = new Panel();
            lblReturnQuantity = new Label();
            txtReturnQuantity = new TextBox();
            dgvReturn = new DataGridView();
            lblRemainingQuantity = new Label();
            lblBorrowedReturn = new Label();
            lblBorrowedQuantity = new Label();
            lblEquipmentName = new Label();
            lblBorrowerName = new Label();
            lblBorrowingId = new Label();
            label10 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label6 = new Label();
            label4 = new Label();
            panel5 = new Panel();
            txtStudentId = new TextBox();
            btnSearch = new Button();
            button2 = new Button();
            btnReturn = new Button();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturn).BeginInit();
            panel5.SuspendLayout();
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
            btnReturnEquipment.BackColor = Color.FromArgb(120, 177, 238);
            btnReturnEquipment.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnReturnEquipment.FlatAppearance.BorderSize = 0;
            btnReturnEquipment.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnReturnEquipment.FlatStyle = FlatStyle.Flat;
            btnReturnEquipment.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnReturnEquipment.ForeColor = Color.FromArgb(15, 23, 42);
            btnReturnEquipment.ImageAlign = ContentAlignment.MiddleLeft;
            btnReturnEquipment.Location = new Point(-1, 472);
            btnReturnEquipment.Name = "btnReturnEquipment";
            btnReturnEquipment.Size = new Size(258, 49);
            btnReturnEquipment.TabIndex = 4;
            btnReturnEquipment.Text = "Return Equipment";
            btnReturnEquipment.UseVisualStyleBackColor = false;
            btnReturnEquipment.Click += button6_Click;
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
            btnEquipment.BackColor = Color.FromArgb(15, 23, 42);
            btnEquipment.FlatAppearance.BorderColor = Color.FromArgb(11, 18, 32);
            btnEquipment.FlatAppearance.BorderSize = 0;
            btnEquipment.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 177, 238);
            btnEquipment.FlatStyle = FlatStyle.Flat;
            btnEquipment.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold);
            btnEquipment.ForeColor = Color.FromArgb(196, 211, 221);
            btnEquipment.ImageAlign = ContentAlignment.MiddleLeft;
            btnEquipment.Location = new Point(-1, 358);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.Size = new Size(258, 49);
            btnEquipment.TabIndex = 2;
            btnEquipment.Text = "Equipment";
            btnEquipment.UseVisualStyleBackColor = false;
            btnEquipment.Click += button4_Click_1;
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
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 58, 117);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(panel13);
            panel3.Location = new Point(262, -5);
            panel3.Name = "panel3";
            panel3.Size = new Size(1329, 122);
            panel3.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(196, 211, 221);
            label1.Location = new Point(-9, 28);
            label1.Name = "label1";
            label1.Size = new Size(513, 67);
            label1.TabIndex = 1;
            label1.Text = "RETURN EQUIPMENT";
            // 
            // panel13
            // 
            panel13.BackgroundImage = (Image)resources.GetObject("panel13.BackgroundImage");
            panel13.BackgroundImageLayout = ImageLayout.Stretch;
            panel13.Location = new Point(891, 7);
            panel13.Name = "panel13";
            panel13.Size = new Size(682, 115);
            panel13.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(lblReturnQuantity);
            panel2.Controls.Add(txtReturnQuantity);
            panel2.Controls.Add(dgvReturn);
            panel2.Controls.Add(lblRemainingQuantity);
            panel2.Controls.Add(lblBorrowedReturn);
            panel2.Controls.Add(lblBorrowedQuantity);
            panel2.Controls.Add(lblEquipmentName);
            panel2.Controls.Add(lblBorrowerName);
            panel2.Controls.Add(lblBorrowingId);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(btnReturn);
            panel2.Location = new Point(262, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(1310, 667);
            panel2.TabIndex = 12;
            // 
            // lblReturnQuantity
            // 
            lblReturnQuantity.AutoSize = true;
            lblReturnQuantity.BackColor = Color.Transparent;
            lblReturnQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReturnQuantity.ForeColor = Color.White;
            lblReturnQuantity.Location = new Point(25, 448);
            lblReturnQuantity.Name = "lblReturnQuantity";
            lblReturnQuantity.Size = new Size(121, 28);
            lblReturnQuantity.TabIndex = 51;
            lblReturnQuantity.Text = "Return Qty:";
            // 
            // txtReturnQuantity
            // 
            txtReturnQuantity.Font = new Font("Segoe UI", 12F);
            txtReturnQuantity.Location = new Point(208, 445);
            txtReturnQuantity.Name = "txtReturnQuantity";
            txtReturnQuantity.Size = new Size(236, 34);
            txtReturnQuantity.TabIndex = 52;
            txtReturnQuantity.KeyPress += txtReturnQuantity_KeyPress;
            // 
            // dgvReturn
            // 
            dgvReturn.BackgroundColor = Color.White;
            dgvReturn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReturn.Location = new Point(460, 117);
            dgvReturn.Name = "dgvReturn";
            dgvReturn.RowHeadersWidth = 51;
            dgvReturn.Size = new Size(816, 371);
            dgvReturn.TabIndex = 50;
            dgvReturn.CellClick += dgvReturn_CellClick;
            dgvReturn.CellContentClick += dgvReturn_CellContentClick_2;
            // 
            // lblRemainingQuantity
            // 
            lblRemainingQuantity.BackColor = Color.White;
            lblRemainingQuantity.Font = new Font("Segoe UI", 12F);
            lblRemainingQuantity.ForeColor = Color.Black;
            lblRemainingQuantity.Location = new Point(208, 379);
            lblRemainingQuantity.Name = "lblRemainingQuantity";
            lblRemainingQuantity.Size = new Size(236, 34);
            lblRemainingQuantity.TabIndex = 48;
            // 
            // lblBorrowedReturn
            // 
            lblBorrowedReturn.BackColor = Color.White;
            lblBorrowedReturn.Font = new Font("Segoe UI", 12F);
            lblBorrowedReturn.ForeColor = Color.Black;
            lblBorrowedReturn.Location = new Point(208, 313);
            lblBorrowedReturn.Name = "lblBorrowedReturn";
            lblBorrowedReturn.Size = new Size(236, 34);
            lblBorrowedReturn.TabIndex = 47;
            // 
            // lblBorrowedQuantity
            // 
            lblBorrowedQuantity.BackColor = Color.White;
            lblBorrowedQuantity.Font = new Font("Segoe UI", 12F);
            lblBorrowedQuantity.ForeColor = Color.Black;
            lblBorrowedQuantity.Location = new Point(208, 247);
            lblBorrowedQuantity.Name = "lblBorrowedQuantity";
            lblBorrowedQuantity.Size = new Size(236, 34);
            lblBorrowedQuantity.TabIndex = 46;
            // 
            // lblEquipmentName
            // 
            lblEquipmentName.BackColor = Color.White;
            lblEquipmentName.Font = new Font("Segoe UI", 12F);
            lblEquipmentName.ForeColor = Color.Black;
            lblEquipmentName.Location = new Point(208, 181);
            lblEquipmentName.Name = "lblEquipmentName";
            lblEquipmentName.Size = new Size(236, 34);
            lblEquipmentName.TabIndex = 45;
            // 
            // lblBorrowerName
            // 
            lblBorrowerName.BackColor = Color.White;
            lblBorrowerName.Font = new Font("Segoe UI", 12F);
            lblBorrowerName.ForeColor = Color.Black;
            lblBorrowerName.Location = new Point(208, 115);
            lblBorrowerName.Name = "lblBorrowerName";
            lblBorrowerName.Size = new Size(236, 34);
            lblBorrowerName.TabIndex = 44;
            // 
            // lblBorrowingId
            // 
            lblBorrowingId.BackColor = Color.White;
            lblBorrowingId.Font = new Font("Segoe UI", 12F);
            lblBorrowingId.ForeColor = Color.Black;
            lblBorrowingId.Location = new Point(208, 49);
            lblBorrowingId.Name = "lblBorrowingId";
            lblBorrowingId.Size = new Size(236, 34);
            lblBorrowingId.TabIndex = 43;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(25, 382);
            label10.Name = "label10";
            label10.Size = new Size(158, 28);
            label10.TabIndex = 42;
            label10.Text = "Remaining Qty:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(25, 316);
            label7.Name = "label7";
            label7.Size = new Size(179, 28);
            label7.TabIndex = 41;
            label7.Text = "Borrowed Return:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(25, 250);
            label8.Name = "label8";
            label8.Size = new Size(149, 28);
            label8.TabIndex = 40;
            label8.Text = "Borrowed Qty:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.White;
            label9.Location = new Point(25, 184);
            label9.Name = "label9";
            label9.Size = new Size(181, 28);
            label9.TabIndex = 39;
            label9.Text = "Equipment Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(25, 118);
            label6.Name = "label6";
            label6.Size = new Size(167, 28);
            label6.TabIndex = 38;
            label6.Text = "Borrower Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(25, 52);
            label4.Name = "label4";
            label4.Size = new Size(140, 28);
            label4.TabIndex = 37;
            label4.Text = "Borrowing Id:";
            // 
            // panel5
            // 
            panel5.Controls.Add(txtStudentId);
            panel5.Controls.Add(btnSearch);
            panel5.Location = new Point(461, 49);
            panel5.Name = "panel5";
            panel5.Size = new Size(815, 78);
            panel5.TabIndex = 22;
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 12F);
            txtStudentId.Location = new Point(459, 22);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(236, 34);
            txtStudentId.TabIndex = 21;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(128, 255, 128);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(701, 22);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(107, 34);
            btnSearch.TabIndex = 49;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Silver;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(345, 517);
            button2.Name = "button2";
            button2.Size = new Size(99, 43);
            button2.TabIndex = 31;
            button2.Text = "CLEAR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(128, 255, 128);
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.Location = new Point(207, 517);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(99, 43);
            btnReturn.TabIndex = 20;
            btnReturn.Text = "RETURN";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // Return_Equipment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(120, 177, 238);
            ClientSize = new Size(1584, 805);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "Return_Equipment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Return_Equipment";
            Load += Return_Equipment_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturn).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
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
        private Panel panel3;
        private Label label1;
        private Panel panel13;
        private Panel panel2;
        private Panel panel5;
        private TextBox txtStudentId;
        private Button button2;
        private Button btnReturn;
        private Label lblRemainingQuantity;
        private Label lblBorrowedReturn;
        private Label lblBorrowedQuantity;
        private Label lblEquipmentName;
        private Label lblBorrowerName;
        private Label lblBorrowingId;
        private Label label10;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label6;
        private Label label4;
        private Button btnSearch;
        private DataGridView dgvReturn;
        private Label lblReturnQuantity;
        private TextBox txtReturnQuantity;
    }
}