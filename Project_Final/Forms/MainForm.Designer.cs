namespace Project_Final
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Home_btn = new Button();
            agency_btn = new Button();
            projects_btn = new Button();
            receipt_btn = new Button();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            projects_number = new Label();
            impl_agency = new Label();
            receipts_number = new Label();
            benf_agency = new Label();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox10 = new PictureBox();
            report_btn = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            pictureBox9 = new PictureBox();
            Container = new Panel();
            panel5 = new Panel();
            Nav = new Panel();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            users_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            Container.SuspendLayout();
            panel5.SuspendLayout();
            Nav.SuspendLayout();
            SuspendLayout();
            // 
            // Home_btn
            // 
            Home_btn.BackColor = Color.FromArgb(51, 54, 65);
            Home_btn.BackgroundImageLayout = ImageLayout.Center;
            Home_btn.FlatAppearance.BorderColor = Color.FromArgb(128, 255, 255);
            Home_btn.FlatAppearance.BorderSize = 0;
            Home_btn.FlatStyle = FlatStyle.Flat;
            Home_btn.Font = new Font("Cairo", 11.249999F, FontStyle.Bold);
            Home_btn.ForeColor = Color.FromArgb(1, 169, 182);
            Home_btn.Location = new Point(0, 61);
            Home_btn.Name = "Home_btn";
            Home_btn.Size = new Size(182, 57);
            Home_btn.TabIndex = 1;
            Home_btn.Text = "الرئيسية";
            Home_btn.UseVisualStyleBackColor = false;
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
            agency_btn.Click += impl_agency_btn_Click;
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
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(28, 172, 224);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(150, 104);
            label1.Name = "label1";
            label1.Size = new Size(126, 36);
            label1.TabIndex = 11;
            label1.Text = "عدد المشاريع";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(252, 160, 28);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(70, 101);
            label2.Name = "label2";
            label2.Size = new Size(206, 36);
            label2.TabIndex = 12;
            label2.Text = "عدد الجهات المستفيدة";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(56, 225, 168);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(151, 106);
            label3.Name = "label3";
            label3.Size = new Size(119, 36);
            label3.TabIndex = 13;
            label3.Text = "عدد الصكوك";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(255, 119, 135);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(97, 106);
            label4.Name = "label4";
            label4.Size = new Size(179, 36);
            label4.TabIndex = 14;
            label4.Text = "عدد الجهات المنفذة";
            // 
            // projects_number
            // 
            projects_number.AutoSize = true;
            projects_number.BackColor = Color.FromArgb(28, 172, 224);
            projects_number.Font = new Font("Cairo", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            projects_number.ForeColor = SystemColors.ControlLightLight;
            projects_number.Location = new Point(21, 17);
            projects_number.Name = "projects_number";
            projects_number.Size = new Size(43, 60);
            projects_number.TabIndex = 16;
            projects_number.Text = "0";
            // 
            // impl_agency
            // 
            impl_agency.AutoSize = true;
            impl_agency.BackColor = Color.FromArgb(255, 119, 135);
            impl_agency.Font = new Font("Cairo", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            impl_agency.ForeColor = SystemColors.ControlLightLight;
            impl_agency.Location = new Point(21, 17);
            impl_agency.Name = "impl_agency";
            impl_agency.Size = new Size(43, 60);
            impl_agency.TabIndex = 17;
            impl_agency.Text = "0";
            // 
            // receipts_number
            // 
            receipts_number.AutoSize = true;
            receipts_number.BackColor = Color.FromArgb(56, 225, 168);
            receipts_number.Font = new Font("Cairo", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            receipts_number.ForeColor = SystemColors.ControlLightLight;
            receipts_number.Location = new Point(21, 17);
            receipts_number.Name = "receipts_number";
            receipts_number.Size = new Size(43, 60);
            receipts_number.TabIndex = 18;
            receipts_number.Text = "0";
            // 
            // benf_agency
            // 
            benf_agency.AutoSize = true;
            benf_agency.BackColor = Color.FromArgb(252, 160, 28);
            benf_agency.Font = new Font("Cairo", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            benf_agency.ForeColor = SystemColors.ControlLightLight;
            benf_agency.Location = new Point(23, 14);
            benf_agency.Name = "benf_agency";
            benf_agency.Size = new Size(43, 60);
            benf_agency.TabIndex = 19;
            benf_agency.Text = "0";
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.FromArgb(28, 172, 224);
            pictureBox7.BackgroundImage = (Image)resources.GetObject("pictureBox7.BackgroundImage");
            pictureBox7.BackgroundImageLayout = ImageLayout.Center;
            pictureBox7.Location = new Point(219, 24);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(57, 45);
            pictureBox7.TabIndex = 20;
            pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.FromArgb(252, 160, 28);
            pictureBox8.BackgroundImage = (Image)resources.GetObject("pictureBox8.BackgroundImage");
            pictureBox8.BackgroundImageLayout = ImageLayout.Center;
            pictureBox8.Location = new Point(220, 19);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(56, 50);
            pictureBox8.TabIndex = 21;
            pictureBox8.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.BackColor = Color.FromArgb(255, 119, 135);
            pictureBox10.BackgroundImage = (Image)resources.GetObject("pictureBox10.BackgroundImage");
            pictureBox10.BackgroundImageLayout = ImageLayout.Center;
            pictureBox10.Location = new Point(219, 24);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(56, 50);
            pictureBox10.TabIndex = 23;
            pictureBox10.TabStop = false;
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
            report_btn.Click += report_btn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(252, 160, 28);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pictureBox8);
            panel1.Controls.Add(benf_agency);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 154);
            panel1.TabIndex = 76;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(28, 172, 224);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(pictureBox7);
            panel2.Controls.Add(projects_number);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(451, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 154);
            panel2.TabIndex = 77;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(255, 119, 135);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(pictureBox10);
            panel3.Controls.Add(impl_agency);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(451, 295);
            panel3.Name = "panel3";
            panel3.Size = new Size(300, 154);
            panel3.TabIndex = 78;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(56, 225, 168);
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(pictureBox9);
            panel4.Controls.Add(receipts_number);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(3, 294);
            panel4.Name = "panel4";
            panel4.Size = new Size(300, 154);
            panel4.TabIndex = 79;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.FromArgb(56, 225, 168);
            pictureBox9.BackgroundImage = (Image)resources.GetObject("pictureBox9.BackgroundImage");
            pictureBox9.BackgroundImageLayout = ImageLayout.Center;
            pictureBox9.Location = new Point(219, 24);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(56, 50);
            pictureBox9.TabIndex = 22;
            pictureBox9.TabStop = false;
            // 
            // Container
            // 
            Container.Controls.Add(panel5);
            Container.Dock = DockStyle.Fill;
            Container.Location = new Point(0, 0);
            Container.Name = "Container";
            Container.Size = new Size(1018, 665);
            Container.TabIndex = 80;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel5.Controls.Add(panel2);
            panel5.Controls.Add(panel4);
            panel5.Controls.Add(panel1);
            panel5.Controls.Add(panel3);
            panel5.Location = new Point(44, 102);
            panel5.Name = "panel5";
            panel5.Size = new Size(753, 451);
            panel5.TabIndex = 81;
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
            Nav.TabIndex = 81;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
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
            users_btn.TabIndex = 82;
            users_btn.Text = "المستخدمين";
            users_btn.UseVisualStyleBackColor = false;
            users_btn.Click += users_btn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 665);
            Controls.Add(pictureBox2);
            Controls.Add(Nav);
            Controls.Add(Container);
            Font = new Font("Cairo", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 7, 4, 7);
            MaximizeBox = false;
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "الرئيسية";
            Load += MainForm_Load;
            EnabledChanged += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            Container.ResumeLayout(false);
            panel5.ResumeLayout(false);
            Nav.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button Home_btn;
        private Button agency_btn;
        private Button projects_btn;
        private Button receipt_btn;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label projects_number;
        private Label impl_agency;
        private Label receipts_number;
        private Label benf_agency;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox10;
        private Button report_btn;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private PictureBox pictureBox9;
        private Panel Container;
        private Panel Nav;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel panel5;
        private Button users_btn;
    }
}