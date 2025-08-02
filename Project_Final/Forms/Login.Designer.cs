namespace Project_Final
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            pictureBox1 = new PictureBox();
            login_btn = new Button();
            label1 = new Label();
            label2 = new Label();
            textBox_name = new TextBox();
            textBox_pass = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(51, 54, 65);
            pictureBox1.Location = new Point(467, -11);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(299, 457);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // login_btn
            // 
            login_btn.BackColor = Color.FromArgb(1, 169, 182);
            login_btn.Font = new Font("Noto Sans Arabic", 14F);
            login_btn.ForeColor = SystemColors.ControlLightLight;
            login_btn.Location = new Point(96, 342);
            login_btn.Margin = new Padding(4, 5, 4, 5);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(259, 56);
            login_btn.TabIndex = 1;
            login_btn.Text = "تسجيل الدخول";
            login_btn.UseVisualStyleBackColor = false;
            login_btn.Click += login_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Noto Sans Arabic", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(1, 169, 182);
            label1.Location = new Point(74, 21);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(302, 68);
            label1.TabIndex = 2;
            label1.Text = "منصة ادراة المشاريع";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Noto Sans Arabic", 14F);
            label2.ForeColor = Color.FromArgb(1, 169, 182);
            label2.Location = new Point(160, 89);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(130, 40);
            label2.TabIndex = 3;
            label2.Text = "تسجيل الدخول";
            // 
            // textBox_name
            // 
            textBox_name.BackColor = SystemColors.Window;
            textBox_name.Location = new Point(96, 182);
            textBox_name.Name = "textBox_name";
            textBox_name.Size = new Size(259, 33);
            textBox_name.TabIndex = 4;
            // 
            // textBox_pass
            // 
            textBox_pass.Location = new Point(96, 254);
            textBox_pass.Name = "textBox_pass";
            textBox_pass.PasswordChar = '*';
            textBox_pass.Size = new Size(259, 33);
            textBox_pass.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(51, 54, 65);
            label4.Font = new Font("Noto Sans Arabic", 20.25F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(552, 89);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(129, 57);
            label4.TabIndex = 7;
            label4.Text = "مرحبا بك";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(51, 54, 65);
            label3.Font = new Font("Noto Sans Arabic", 9.75F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(507, 182);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(219, 112);
            label3.TabIndex = 8;
            label3.Text = "أهلاً وسهلاً بك في نظامنا لادارة المشاريع\r\nمن هنا يمكنك التحكم بالمشاريع والجهات\r\nالمنفذة منها والمستفيدة بالاضافة لاعداد\r\nتقارير شاملة تخص الصقوق والمشاريع\r\n";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Noto Sans Arabic", 9F);
            label5.ForeColor = Color.FromArgb(1, 169, 182);
            label5.Location = new Point(96, 154);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(44, 25);
            label5.TabIndex = 9;
            label5.Text = "الاسم :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Noto Sans Arabic", 9F);
            label6.ForeColor = Color.FromArgb(1, 169, 182);
            label6.Location = new Point(96, 226);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(64, 25);
            label6.TabIndex = 10;
            label6.Text = "كلمة السر :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(757, 439);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(textBox_pass);
            Controls.Add(textBox_name);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(login_btn);
            Controls.Add(pictureBox1);
            Font = new Font("Noto Sans Arabic", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button login_btn;
        private Label label1;
        private Label label2;
        private TextBox textBox_name;
        private TextBox textBox_pass;
        private Label label4;
        private Label label3;
        private Label label5;
        private Label label6;
    }
}
