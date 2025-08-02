namespace Project_Final
{
    partial class Reports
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reports));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pictureBox3 = new PictureBox();
            textBox_search = new TextBox();
            dataGridView = new DataGridView();
            start_date = new DateTimePicker();
            label3 = new Label();
            end_date = new DateTimePicker();
            label1 = new Label();
            button2 = new Button();
            Nav = new Panel();
            users_btn = new Button();
            Home_btn = new Button();
            report_btn = new Button();
            agency_btn = new Button();
            projects_btn = new Button();
            receipt_btn = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            Nav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox3.BackColor = Color.White;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(977, 36);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(29, 29);
            pictureBox3.TabIndex = 78;
            pictureBox3.TabStop = false;
            // 
            // textBox_search
            // 
            textBox_search.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_search.Location = new Point(423, 33);
            textBox_search.Margin = new Padding(2);
            textBox_search.Name = "textBox_search";
            textBox_search.Size = new Size(585, 36);
            textBox_search.TabIndex = 77;
            textBox_search.TextChanged += textBox_search_TextChanged;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView.BackgroundColor = SystemColors.ControlLight;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.NullValue = "لا يوجد";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView.GridColor = SystemColors.MenuBar;
            dataGridView.Location = new Point(423, 78);
            dataGridView.Margin = new Padding(2);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView.RowTemplate.Height = 35;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(584, 575);
            dataGridView.TabIndex = 76;
            // 
            // start_date
            // 
            start_date.Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            start_date.Location = new Point(192, 201);
            start_date.MinDate = new DateTime(2000, 12, 31, 0, 0, 0, 0);
            start_date.Name = "start_date";
            start_date.Size = new Size(223, 36);
            start_date.TabIndex = 80;
            start_date.Value = new DateTime(2025, 7, 5, 18, 46, 29, 0);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(1, 169, 182);
            label3.Location = new Point(185, 170);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(96, 29);
            label3.TabIndex = 79;
            label3.Text = "تاريخ البداية :";
            // 
            // end_date
            // 
            end_date.Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            end_date.Location = new Point(192, 305);
            end_date.MinDate = new DateTime(2000, 12, 31, 0, 0, 0, 0);
            end_date.Name = "end_date";
            end_date.Size = new Size(223, 36);
            end_date.TabIndex = 82;
            end_date.Value = new DateTime(2025, 7, 5, 18, 46, 29, 0);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(1, 169, 182);
            label1.Location = new Point(185, 274);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(98, 29);
            label1.TabIndex = 81;
            label1.Text = "تاريخ النهاية :";
            // 
            // button2
            // 
            button2.Location = new Point(238, 391);
            button2.Name = "button2";
            button2.Size = new Size(110, 38);
            button2.TabIndex = 83;
            button2.Text = "انشاء تقرير";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Nav
            // 
            Nav.BackColor = Color.FromArgb(51, 54, 65);
            Nav.Controls.Add(users_btn);
            Nav.Controls.Add(Home_btn);
            Nav.Controls.Add(report_btn);
            Nav.Controls.Add(agency_btn);
            Nav.Controls.Add(projects_btn);
            Nav.Controls.Add(receipt_btn);
            Nav.Dock = DockStyle.Left;
            Nav.Location = new Point(0, 0);
            Nav.Name = "Nav";
            Nav.Size = new Size(182, 665);
            Nav.TabIndex = 84;
            // 
            // users_btn
            // 
            users_btn.BackColor = Color.FromArgb(51, 54, 65);
            users_btn.BackgroundImageLayout = ImageLayout.Center;
            users_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            users_btn.FlatAppearance.BorderSize = 0;
            users_btn.FlatStyle = FlatStyle.Flat;
            users_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            users_btn.ForeColor = Color.White;
            users_btn.Location = new Point(0, 382);
            users_btn.Name = "users_btn";
            users_btn.Size = new Size(182, 57);
            users_btn.TabIndex = 76;
            users_btn.Text = "المستخدمين";
            users_btn.UseVisualStyleBackColor = false;
            users_btn.Click += users_btn_Click;
            // 
            // Home_btn
            // 
            Home_btn.BackColor = Color.FromArgb(51, 54, 65);
            Home_btn.BackgroundImageLayout = ImageLayout.Center;
            Home_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            Home_btn.FlatAppearance.BorderSize = 0;
            Home_btn.FlatStyle = FlatStyle.Flat;
            Home_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            Home_btn.ForeColor = SystemColors.ButtonHighlight;
            Home_btn.Location = new Point(0, 61);
            Home_btn.Name = "Home_btn";
            Home_btn.Size = new Size(182, 57);
            Home_btn.TabIndex = 1;
            Home_btn.Text = "الرئيسية";
            Home_btn.UseVisualStyleBackColor = false;
            Home_btn.Click += Home_btn_Click;
            // 
            // report_btn
            // 
            report_btn.BackColor = Color.FromArgb(51, 54, 65);
            report_btn.BackgroundImageLayout = ImageLayout.Center;
            report_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            report_btn.FlatAppearance.BorderSize = 0;
            report_btn.FlatStyle = FlatStyle.Flat;
            report_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            report_btn.ForeColor = Color.FromArgb(1, 169, 182);
            report_btn.Location = new Point(0, 317);
            report_btn.Name = "report_btn";
            report_btn.Size = new Size(182, 57);
            report_btn.TabIndex = 75;
            report_btn.Text = "التقرير";
            report_btn.UseVisualStyleBackColor = false;
            // 
            // agency_btn
            // 
            agency_btn.BackColor = Color.FromArgb(51, 54, 65);
            agency_btn.BackgroundImageLayout = ImageLayout.Center;
            agency_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            agency_btn.FlatAppearance.BorderSize = 0;
            agency_btn.FlatStyle = FlatStyle.Flat;
            agency_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            agency_btn.ForeColor = SystemColors.Control;
            agency_btn.Location = new Point(0, 128);
            agency_btn.Name = "agency_btn";
            agency_btn.Size = new Size(182, 57);
            agency_btn.TabIndex = 2;
            agency_btn.Text = "الجهات";
            agency_btn.UseVisualStyleBackColor = false;
            agency_btn.Click += agency_btn_Click;
            // 
            // projects_btn
            // 
            projects_btn.BackColor = Color.FromArgb(51, 54, 65);
            projects_btn.BackgroundImageLayout = ImageLayout.Center;
            projects_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            projects_btn.FlatAppearance.BorderSize = 0;
            projects_btn.FlatStyle = FlatStyle.Flat;
            projects_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            projects_btn.ForeColor = SystemColors.Control;
            projects_btn.Location = new Point(0, 191);
            projects_btn.Name = "projects_btn";
            projects_btn.Size = new Size(182, 57);
            projects_btn.TabIndex = 4;
            projects_btn.Text = "المشاريع";
            projects_btn.UseVisualStyleBackColor = false;
            projects_btn.Click += projects_btn_Click;
            // 
            // receipt_btn
            // 
            receipt_btn.BackColor = Color.FromArgb(51, 54, 65);
            receipt_btn.BackgroundImageLayout = ImageLayout.Center;
            receipt_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            receipt_btn.FlatAppearance.BorderSize = 0;
            receipt_btn.FlatStyle = FlatStyle.Flat;
            receipt_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            receipt_btn.ForeColor = SystemColors.Control;
            receipt_btn.Location = new Point(0, 254);
            receipt_btn.Name = "receipt_btn";
            receipt_btn.Size = new Size(182, 57);
            receipt_btn.TabIndex = 5;
            receipt_btn.Text = "السندات";
            receipt_btn.UseVisualStyleBackColor = false;
            receipt_btn.Click += receipt_btn_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(1, 169, 182);
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Location = new Point(182, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(836, 27);
            pictureBox2.TabIndex = 85;
            pictureBox2.TabStop = false;
            // 
            // Report
            // 
            AutoScaleDimensions = new SizeF(8F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 665);
            Controls.Add(pictureBox2);
            Controls.Add(Nav);
            Controls.Add(button2);
            Controls.Add(end_date);
            Controls.Add(label1);
            Controls.Add(start_date);
            Controls.Add(label3);
            Controls.Add(pictureBox3);
            Controls.Add(textBox_search);
            Controls.Add(dataGridView);
            Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 6, 3, 6);
            Name = "Report";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "التقرير";
            WindowState = FormWindowState.Maximized;
            Load += Report_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            Nav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox3;
        private TextBox textBox_search;
        private DataGridView dataGridView;
        private DateTimePicker start_date;
        private Label label3;
        private DateTimePicker end_date;
        private Label label1;
        private Button button2;
        private Panel Nav;
        private Button Home_btn;
        private Button report_btn;
        private Button agency_btn;
        private Button projects_btn;
        private Button receipt_btn;
        private PictureBox pictureBox2;
        private Button users_btn;
    }
}