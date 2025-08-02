namespace Project_Final
{
    partial class Agencies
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Agencies));
            dataGridView = new DataGridView();
            label1 = new Label();
            textBox_name = new TextBox();
            add_btn = new Button();
            edit_btn = new Button();
            delete_btn = new Button();
            label2 = new Label();
            impl_ag_radio = new RadioButton();
            benf_ag_radio = new RadioButton();
            pictureBox1 = new PictureBox();
            textBox_search = new TextBox();
            pictureBox3 = new PictureBox();
            id_dec = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            Nav = new Panel();
            Home_btn = new Button();
            report_btn = new Button();
            agency_btn = new Button();
            projects_btn = new Button();
            receipt_btn = new Button();
            pictureBox2 = new PictureBox();
            user_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            Nav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AllowUserToOrderColumns = true;
            dataGridView.AllowUserToResizeColumns = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle1.BackColor = Color.White;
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
            dataGridViewCellStyle3.Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.NullValue = "لا يوجد";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView.GridColor = SystemColors.MenuBar;
            dataGridView.Location = new Point(521, 106);
            dataGridView.Margin = new Padding(0, 2, 2, 2);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView.RowTemplate.Height = 35;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(444, 495);
            dataGridView.TabIndex = 23;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(1, 169, 182);
            label1.Location = new Point(246, 156);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(91, 29);
            label1.TabIndex = 24;
            label1.Text = "اسم الجهة :";
            // 
            // textBox_name
            // 
            textBox_name.Location = new Point(253, 188);
            textBox_name.Margin = new Padding(2);
            textBox_name.Name = "textBox_name";
            textBox_name.Size = new Size(229, 36);
            textBox_name.TabIndex = 25;
            // 
            // add_btn
            // 
            add_btn.Location = new Point(253, 403);
            add_btn.Margin = new Padding(2);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(64, 35);
            add_btn.TabIndex = 26;
            add_btn.Text = "اضافة";
            add_btn.UseVisualStyleBackColor = true;
            add_btn.Click += add_btn_Click;
            // 
            // edit_btn
            // 
            edit_btn.Location = new Point(334, 403);
            edit_btn.Margin = new Padding(2);
            edit_btn.Name = "edit_btn";
            edit_btn.Size = new Size(64, 35);
            edit_btn.TabIndex = 27;
            edit_btn.Text = "تعديل";
            edit_btn.UseVisualStyleBackColor = true;
            edit_btn.Click += edit_btn_Click;
            // 
            // delete_btn
            // 
            delete_btn.Location = new Point(417, 403);
            delete_btn.Margin = new Padding(2);
            delete_btn.Name = "delete_btn";
            delete_btn.Size = new Size(64, 35);
            delete_btn.TabIndex = 28;
            delete_btn.Text = "حذف";
            delete_btn.UseVisualStyleBackColor = true;
            delete_btn.Click += delete_btn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(1, 169, 182);
            label2.Location = new Point(246, 267);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(84, 29);
            label2.TabIndex = 29;
            label2.Text = "نوع الجهة :";
            // 
            // impl_ag_radio
            // 
            impl_ag_radio.AutoSize = true;
            impl_ag_radio.Location = new Point(260, 299);
            impl_ag_radio.Margin = new Padding(2);
            impl_ag_radio.Name = "impl_ag_radio";
            impl_ag_radio.Size = new Size(79, 33);
            impl_ag_radio.TabIndex = 30;
            impl_ag_radio.TabStop = true;
            impl_ag_radio.Text = "تنفيذية";
            impl_ag_radio.UseVisualStyleBackColor = true;
            // 
            // benf_ag_radio
            // 
            benf_ag_radio.AutoSize = true;
            benf_ag_radio.Location = new Point(260, 335);
            benf_ag_radio.Margin = new Padding(2);
            benf_ag_radio.Name = "benf_ag_radio";
            benf_ag_radio.Size = new Size(94, 33);
            benf_ag_radio.TabIndex = 31;
            benf_ag_radio.TabStop = true;
            benf_ag_radio.Text = "مستفيدة";
            benf_ag_radio.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(51, 54, 65);
            pictureBox1.Location = new Point(-2, 10);
            pictureBox1.MaximumSize = new Size(600, 1000000000);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(0, 100);
            pictureBox1.TabIndex = 36;
            pictureBox1.TabStop = false;
            // 
            // textBox_search
            // 
            textBox_search.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_search.Location = new Point(521, 45);
            textBox_search.Margin = new Padding(2);
            textBox_search.Name = "textBox_search";
            textBox_search.Size = new Size(444, 36);
            textBox_search.TabIndex = 37;
            textBox_search.TextChanged += textBox_search_TextChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox3.BackColor = Color.White;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(936, 48);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(29, 29);
            pictureBox3.TabIndex = 38;
            pictureBox3.TabStop = false;
            // 
            // id_dec
            // 
            id_dec.AutoSize = true;
            id_dec.ForeColor = SystemColors.Control;
            id_dec.Location = new Point(260, 93);
            id_dec.Name = "id_dec";
            id_dec.Size = new Size(53, 29);
            id_dec.TabIndex = 39;
            id_dec.Text = "label3";
            id_dec.Visible = false;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // Nav
            // 
            Nav.BackColor = Color.FromArgb(51, 54, 65);
            Nav.Controls.Add(user_btn);
            Nav.Controls.Add(Home_btn);
            Nav.Controls.Add(report_btn);
            Nav.Controls.Add(agency_btn);
            Nav.Controls.Add(projects_btn);
            Nav.Controls.Add(receipt_btn);
            Nav.Dock = DockStyle.Left;
            Nav.Location = new Point(0, 0);
            Nav.Name = "Nav";
            Nav.Size = new Size(182, 665);
            Nav.TabIndex = 82;
            // 
            // Home_btn
            // 
            Home_btn.BackColor = Color.FromArgb(51, 54, 65);
            Home_btn.BackgroundImageLayout = ImageLayout.Center;
            Home_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            Home_btn.FlatAppearance.BorderSize = 0;
            Home_btn.FlatStyle = FlatStyle.Flat;
            Home_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            Home_btn.ForeColor = SystemColors.Control;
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
            agency_btn.ForeColor = Color.FromArgb(1, 169, 182);
            agency_btn.Location = new Point(0, 128);
            agency_btn.Name = "agency_btn";
            agency_btn.Size = new Size(182, 57);
            agency_btn.TabIndex = 2;
            agency_btn.Text = "الجهات";
            agency_btn.UseVisualStyleBackColor = false;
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
            pictureBox2.TabIndex = 83;
            pictureBox2.TabStop = false;
            // 
            // user_btn
            // 
            user_btn.BackColor = Color.FromArgb(51, 54, 65);
            user_btn.BackgroundImageLayout = ImageLayout.Center;
            user_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            user_btn.FlatAppearance.BorderSize = 0;
            user_btn.FlatStyle = FlatStyle.Flat;
            user_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            user_btn.ForeColor = Color.White;
            user_btn.Location = new Point(0, 380);
            user_btn.Name = "user_btn";
            user_btn.Size = new Size(182, 57);
            user_btn.TabIndex = 76;
            user_btn.Text = "المستخدمين";
            user_btn.UseVisualStyleBackColor = false;
            user_btn.Click += user_btn_Click;
            // 
            // Agencies
            // 
            AutoScaleDimensions = new SizeF(8F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 665);
            Controls.Add(pictureBox2);
            Controls.Add(Nav);
            Controls.Add(id_dec);
            Controls.Add(pictureBox3);
            Controls.Add(textBox_search);
            Controls.Add(pictureBox1);
            Controls.Add(benf_ag_radio);
            Controls.Add(impl_ag_radio);
            Controls.Add(label2);
            Controls.Add(delete_btn);
            Controls.Add(edit_btn);
            Controls.Add(add_btn);
            Controls.Add(textBox_name);
            Controls.Add(label1);
            Controls.Add(dataGridView);
            Font = new Font("Cairo", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 6, 3, 6);
            Name = "Agencies";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "الجهات";
            WindowState = FormWindowState.Maximized;
            Load += Agencies_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            Nav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridView;
        private Label label1;
        private TextBox textBox_name;
        private Button add_btn;
        private Button edit_btn;
        private Button delete_btn;
        private Label label2;
        private RadioButton impl_ag_radio;
        private RadioButton benf_ag_radio;
        private PictureBox pictureBox1;
        private TextBox textBox_search;
        private PictureBox pictureBox3;
        private Label id_dec;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel Nav;
        private Button Home_btn;
        private Button report_btn;
        private Button agency_btn;
        private Button projects_btn;
        private Button receipt_btn;
        private PictureBox pictureBox2;
        private Button user_btn;
    }
}