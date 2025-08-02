using Project_Final.Environment;
using Project_Final.Forms;
using Project_Final.Models;

namespace Project_Final
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void login_btn_Click(object sender, EventArgs e)
        {

            try
            {
                bool i = Repository.Login(textBox_name.Text, textBox_pass.Text);

                if (i)
                {
                    this.Nav(new MainForm());
                }
                else
                {
                    MessageBox.Show("الاسم او كلمة المرور غير صحيحين" ,
                    "خطأ ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }


    }
}
