namespace Project_Final
{
    partial class Receipts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Receipts));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            id_dec = new Label();
            pictureBox3 = new PictureBox();
            textBox_search = new TextBox();
            receipt_type1 = new RadioButton();
            receipt_type2 = new RadioButton();
            label2 = new Label();
            delete_btn = new Button();
            edit_btn = new Button();
            add_btn = new Button();
            dataGridView = new DataGridView();
            label3 = new Label();
            dateTime = new DateTimePicker();
            label4 = new Label();
            cost_num = new NumericUpDown();
            label5 = new Label();
            comboBox_impl = new ComboBox();
            notes = new TextBox();
            label1 = new Label();
            comboBox_projects = new ComboBox();
            label6 = new Label();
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
            ((System.ComponentModel.ISupportInitialize)cost_num).BeginInit();
            Nav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // id_dec
            // 
            id_dec.AutoSize = true;
            id_dec.ForeColor = SystemColors.Control;
            id_dec.Location = new Point(323, 39);
            id_dec.Name = "id_dec";
            id_dec.Size = new Size(53, 29);
            id_dec.TabIndex = 54;
            id_dec.Text = "label3";
            id_dec.Visible = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox3.BackColor = Color.White;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(976, 39);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(29, 29);
            pictureBox3.TabIndex = 53;
            pictureBox3.TabStop = false;
            // 
            // textBox_search
            // 
            textBox_search.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_search.Location = new Point(422, 36);
            textBox_search.Margin = new Padding(2);
            textBox_search.Name = "textBox_search";
            textBox_search.Size = new Size(585, 36);
            textBox_search.TabIndex = 52;
            textBox_search.TextChanged += textBox_search_TextChanged;
            // 
            // receipt_type1
            // 
            receipt_type1.AutoSize = true;
            receipt_type1.Location = new Point(193, 81);
            receipt_type1.Margin = new Padding(2);
            receipt_type1.Name = "receipt_type1";
            receipt_type1.Size = new Size(94, 33);
            receipt_type1.TabIndex = 51;
            receipt_type1.TabStop = true;
            receipt_type1.Text = "سند قبض";
            receipt_type1.UseVisualStyleBackColor = true;
            // 
            // receipt_type2
            // 
            receipt_type2.AutoSize = true;
            receipt_type2.Location = new Point(315, 81);
            receipt_type2.Margin = new Padding(2);
            receipt_type2.Name = "receipt_type2";
            receipt_type2.Size = new Size(95, 33);
            receipt_type2.TabIndex = 50;
            receipt_type2.TabStop = true;
            receipt_type2.Text = "سند صرف";
            receipt_type2.UseVisualStyleBackColor = true;
            receipt_type2.CheckedChanged += receipt_type2_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(1, 169, 182);
            label2.Location = new Point(183, 44);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(83, 29);
            label2.TabIndex = 49;
            label2.Text = "نوع السند :";
            // 
            // delete_btn
            // 
            delete_btn.Location = new Point(348, 617);
            delete_btn.Margin = new Padding(2);
            delete_btn.Name = "delete_btn";
            delete_btn.Size = new Size(64, 35);
            delete_btn.TabIndex = 48;
            delete_btn.Text = "حذف";
            delete_btn.UseVisualStyleBackColor = true;
            delete_btn.Click += delete_btn_Click;
            // 
            // edit_btn
            // 
            edit_btn.Location = new Point(270, 617);
            edit_btn.Margin = new Padding(2);
            edit_btn.Name = "edit_btn";
            edit_btn.Size = new Size(64, 35);
            edit_btn.TabIndex = 47;
            edit_btn.Text = "تعديل";
            edit_btn.UseVisualStyleBackColor = true;
            edit_btn.Click += edit_btn_Click;
            // 
            // add_btn
            // 
            add_btn.Location = new Point(189, 617);
            add_btn.Margin = new Padding(2);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(64, 35);
            add_btn.TabIndex = 46;
            add_btn.Text = "اضافة";
            add_btn.UseVisualStyleBackColor = true;
            add_btn.Click += add_btn_Click;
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
            dataGridViewCellStyle2.Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Cairo", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.NullValue = "لا يوجد";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView.GridColor = SystemColors.MenuBar;
            dataGridView.Location = new Point(422, 79);
            dataGridView.Margin = new Padding(2);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView.RowTemplate.Height = 35;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(584, 575);
            dataGridView.TabIndex = 43;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(1, 169, 182);
            label3.Location = new Point(183, 204);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(107, 29);
            label3.TabIndex = 55;
            label3.Text = "تاريخ الموصل :";
            // 
            // dateTime
            // 
            dateTime.Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTime.Location = new Point(190, 235);
            dateTime.MinDate = new DateTime(2000, 1, 2, 0, 0, 0, 0);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(223, 36);
            dateTime.TabIndex = 56;
            dateTime.Value = new DateTime(2025, 7, 5, 18, 46, 29, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(1, 169, 182);
            label4.Location = new Point(183, 287);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(60, 29);
            label4.TabIndex = 57;
            label4.Text = "المبلغ :";
            // 
            // cost_num
            // 
            cost_num.Font = new Font("Cairo", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cost_num.Increment = new decimal(new int[] { 250000, 0, 0, 0 });
            cost_num.Location = new Point(190, 320);
            cost_num.Maximum = new decimal(new int[] { -727379968, 232, 0, 0 });
            cost_num.Name = "cost_num";
            cost_num.Size = new Size(223, 47);
            cost_num.TabIndex = 59;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(1, 169, 182);
            label5.Location = new Point(181, 467);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(93, 29);
            label5.TabIndex = 60;
            label5.Text = "الملاحظات  :";
            // 
            // comboBox_impl
            // 
            comboBox_impl.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_impl.Enabled = false;
            comboBox_impl.FormattingEnabled = true;
            comboBox_impl.Location = new Point(187, 153);
            comboBox_impl.Name = "comboBox_impl";
            comboBox_impl.Size = new Size(223, 37);
            comboBox_impl.TabIndex = 61;
            // 
            // notes
            // 
            notes.Location = new Point(188, 499);
            notes.MaxLength = 4000;
            notes.Multiline = true;
            notes.Name = "notes";
            notes.Size = new Size(223, 113);
            notes.TabIndex = 62;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(1, 169, 182);
            label1.Location = new Point(181, 382);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(77, 29);
            label1.TabIndex = 63;
            label1.Text = "المشروع :";
            // 
            // comboBox_projects
            // 
            comboBox_projects.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_projects.FormattingEnabled = true;
            comboBox_projects.Location = new Point(188, 414);
            comboBox_projects.Name = "comboBox_projects";
            comboBox_projects.Size = new Size(223, 37);
            comboBox_projects.TabIndex = 64;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(1, 169, 182);
            label6.Location = new Point(183, 123);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(113, 29);
            label6.TabIndex = 65;
            label6.Text = "الجهة المنفذة :";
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
            Nav.TabIndex = 85;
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
            users_btn.TabIndex = 77;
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
            Home_btn.ForeColor = Color.White;
            Home_btn.Location = new Point(0, 61);
            Home_btn.Name = "Home_btn";
            Home_btn.Size = new Size(182, 57);
            Home_btn.TabIndex = 1;
            Home_btn.Text = "الرئيسية";
            Home_btn.UseVisualStyleBackColor = false;
            Home_btn.Click += Home_btn_Click_1;
            // 
            // report_btn
            // 
            report_btn.BackColor = Color.FromArgb(51, 54, 65);
            report_btn.BackgroundImageLayout = ImageLayout.Center;
            report_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            report_btn.FlatAppearance.BorderSize = 0;
            report_btn.FlatStyle = FlatStyle.Flat;
            report_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            report_btn.ForeColor = Color.White;
            report_btn.Location = new Point(0, 317);
            report_btn.Name = "report_btn";
            report_btn.Size = new Size(182, 57);
            report_btn.TabIndex = 75;
            report_btn.Text = "التقرير";
            report_btn.UseVisualStyleBackColor = false;
            report_btn.Click += report_btn_Click_1;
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
            agency_btn.Click += agency_btn_Click_1;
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
            projects_btn.Click += projects_btn_Click_1;
            // 
            // receipt_btn
            // 
            receipt_btn.BackColor = Color.FromArgb(51, 54, 65);
            receipt_btn.BackgroundImageLayout = ImageLayout.Center;
            receipt_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            receipt_btn.FlatAppearance.BorderSize = 0;
            receipt_btn.FlatStyle = FlatStyle.Flat;
            receipt_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            receipt_btn.ForeColor = Color.FromArgb(1, 169, 182);
            receipt_btn.Location = new Point(0, 254);
            receipt_btn.Name = "receipt_btn";
            receipt_btn.Size = new Size(182, 57);
            receipt_btn.TabIndex = 5;
            receipt_btn.Text = "السندات";
            receipt_btn.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(1, 169, 182);
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Location = new Point(182, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(836, 27);
            pictureBox2.TabIndex = 86;
            pictureBox2.TabStop = false;
            // 
            // Receipts
            // 
            AutoScaleDimensions = new SizeF(8F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 665);
            Controls.Add(pictureBox2);
            Controls.Add(Nav);
            Controls.Add(label6);
            Controls.Add(comboBox_projects);
            Controls.Add(label1);
            Controls.Add(notes);
            Controls.Add(comboBox_impl);
            Controls.Add(label5);
            Controls.Add(cost_num);
            Controls.Add(label4);
            Controls.Add(dateTime);
            Controls.Add(label3);
            Controls.Add(id_dec);
            Controls.Add(pictureBox3);
            Controls.Add(textBox_search);
            Controls.Add(receipt_type1);
            Controls.Add(receipt_type2);
            Controls.Add(label2);
            Controls.Add(delete_btn);
            Controls.Add(edit_btn);
            Controls.Add(add_btn);
            Controls.Add(dataGridView);
            Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 6, 3, 6);
            Name = "Receipts";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "السندات";
            WindowState = FormWindowState.Maximized;
            Load += Receipts_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)cost_num).EndInit();
            Nav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label id_dec;
        private PictureBox pictureBox3;
        private TextBox textBox_search;
        private RadioButton receipt_type1;
        private RadioButton receipt_type2;
        private Label label2;
        private Button delete_btn;
        private Button edit_btn;
        private Button add_btn;
        private DataGridView dataGridView;
        private Label label3;
        private DateTimePicker dateTime;
        private Label label4;
        private NumericUpDown cost_num;
        private Label label5;
        private ComboBox comboBox_impl;
        private TextBox notes;
        private Label label1;
        private ComboBox comboBox_projects;
        private Label label6;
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