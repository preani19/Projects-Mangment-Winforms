namespace Project_Final
{
    partial class Projects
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Projects));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            id_dec = new Label();
            pictureBox3 = new PictureBox();
            textBox_search = new TextBox();
            benf_ag_radio = new RadioButton();
            impl_ag_radio = new RadioButton();
            label2 = new Label();
            delete_btn = new Button();
            edit_btn = new Button();
            add_btn = new Button();
            textBox_name = new TextBox();
            label1 = new Label();
            dataGridView = new DataGridView();
            label3 = new Label();
            dateTime = new DateTimePicker();
            label4 = new Label();
            cost_num = new NumericUpDown();
            label5 = new Label();
            comboBox1 = new ComboBox();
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
            id_dec.Location = new Point(331, 54);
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
            pictureBox3.Location = new Point(976, 46);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(29, 29);
            pictureBox3.TabIndex = 53;
            pictureBox3.TabStop = false;
            // 
            // textBox_search
            // 
            textBox_search.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_search.Location = new Point(442, 43);
            textBox_search.Margin = new Padding(2);
            textBox_search.Name = "textBox_search";
            textBox_search.Size = new Size(565, 36);
            textBox_search.TabIndex = 52;
            textBox_search.TextChanged += textBox_search_TextChanged;
            // 
            // benf_ag_radio
            // 
            benf_ag_radio.AutoSize = true;
            benf_ag_radio.Location = new Point(210, 223);
            benf_ag_radio.Margin = new Padding(2);
            benf_ag_radio.Name = "benf_ag_radio";
            benf_ag_radio.Size = new Size(96, 33);
            benf_ag_radio.TabIndex = 51;
            benf_ag_radio.TabStop = true;
            benf_ag_radio.Text = "أستثماري";
            benf_ag_radio.UseVisualStyleBackColor = true;
            // 
            // impl_ag_radio
            // 
            impl_ag_radio.AutoSize = true;
            impl_ag_radio.Location = new Point(339, 222);
            impl_ag_radio.Margin = new Padding(2);
            impl_ag_radio.Name = "impl_ag_radio";
            impl_ag_radio.Size = new Size(79, 33);
            impl_ag_radio.TabIndex = 50;
            impl_ag_radio.TabStop = true;
            impl_ag_radio.Text = "تنفيذي";
            impl_ag_radio.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(1, 169, 182);
            label2.Location = new Point(191, 189);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 29);
            label2.TabIndex = 49;
            label2.Text = "نوع المشروع :";
            // 
            // delete_btn
            // 
            delete_btn.Location = new Point(361, 593);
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
            edit_btn.Location = new Point(283, 593);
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
            add_btn.Location = new Point(202, 593);
            add_btn.Margin = new Padding(2);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(64, 35);
            add_btn.TabIndex = 46;
            add_btn.Text = "اضافة";
            add_btn.UseVisualStyleBackColor = true;
            add_btn.Click += add_btn_Click;
            // 
            // textBox_name
            // 
            textBox_name.Location = new Point(202, 132);
            textBox_name.Margin = new Padding(2);
            textBox_name.Name = "textBox_name";
            textBox_name.Size = new Size(223, 36);
            textBox_name.TabIndex = 45;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(1, 169, 182);
            label1.Location = new Point(190, 101);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(110, 29);
            label1.TabIndex = 44;
            label1.Text = "اسم المشروع :";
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
            dataGridView.Location = new Point(442, 96);
            dataGridView.Margin = new Padding(2);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView.RowTemplate.Height = 35;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(564, 535);
            dataGridView.TabIndex = 43;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(1, 169, 182);
            label3.Location = new Point(191, 280);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(176, 29);
            label3.TabIndex = 55;
            label3.Text = "تاربخ المباشرة بالمشروع :";
            // 
            // dateTime
            // 
            dateTime.Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTime.Location = new Point(202, 312);
            dateTime.MinDate = new DateTime(1999, 12, 2, 0, 0, 0, 0);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(223, 36);
            dateTime.TabIndex = 56;
            dateTime.Value = new DateTime(2025, 7, 5, 18, 46, 29, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(1, 169, 182);
            label4.Location = new Point(191, 372);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(112, 29);
            label4.TabIndex = 57;
            label4.Text = "تكلفة المشروع";
            // 
            // cost_num
            // 
            cost_num.Font = new Font("Cairo", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cost_num.Increment = new decimal(new int[] { 250000, 0, 0, 0 });
            cost_num.Location = new Point(202, 404);
            cost_num.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            cost_num.Name = "cost_num";
            cost_num.Size = new Size(223, 47);
            cost_num.TabIndex = 59;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(1, 169, 182);
            label5.Location = new Point(191, 481);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(134, 29);
            label5.TabIndex = 60;
            label5.Text = "الجهة المستفيدة :";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(202, 513);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(223, 37);
            comboBox1.TabIndex = 61;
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
            Nav.TabIndex = 83;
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
            users_btn.Location = new Point(0, 380);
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
            projects_btn.ForeColor = Color.FromArgb(1, 169, 182);
            projects_btn.Location = new Point(0, 191);
            projects_btn.Name = "projects_btn";
            projects_btn.Size = new Size(182, 57);
            projects_btn.TabIndex = 4;
            projects_btn.Text = "المشاريع";
            projects_btn.UseVisualStyleBackColor = false;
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
            receipt_btn.Click += receipt_btn_Click_1;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(1, 169, 182);
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Location = new Point(182, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(836, 27);
            pictureBox2.TabIndex = 84;
            pictureBox2.TabStop = false;
            // 
            // Projects
            // 
            AutoScaleDimensions = new SizeF(8F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 665);
            Controls.Add(pictureBox2);
            Controls.Add(Nav);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(cost_num);
            Controls.Add(label4);
            Controls.Add(dateTime);
            Controls.Add(label3);
            Controls.Add(id_dec);
            Controls.Add(pictureBox3);
            Controls.Add(textBox_search);
            Controls.Add(benf_ag_radio);
            Controls.Add(impl_ag_radio);
            Controls.Add(label2);
            Controls.Add(delete_btn);
            Controls.Add(edit_btn);
            Controls.Add(add_btn);
            Controls.Add(textBox_name);
            Controls.Add(label1);
            Controls.Add(dataGridView);
            Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 6, 3, 6);
            Name = "Projects";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "المشاريع";
            WindowState = FormWindowState.Maximized;
            Load += Projects_Load_1;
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
        private RadioButton benf_ag_radio;
        private RadioButton impl_ag_radio;
        private Label label2;
        private Button delete_btn;
        private Button edit_btn;
        private Button add_btn;
        private TextBox textBox_name;
        private Label label1;
        private DataGridView dataGridView;
        private Label label3;
        private DateTimePicker dateTime;
        private Label label4;
        private NumericUpDown cost_num;
        private Label label5;
        private ComboBox comboBox1;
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