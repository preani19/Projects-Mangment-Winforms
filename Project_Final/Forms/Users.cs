using Project_Final.Environment;
using Project_Final.Models;
using System.Data;

namespace Project_Final.Forms
{
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
            FormClosed += AnyForm_FormClosed;
        }

        private void Users_Load(object sender, EventArgs e)
        {
            RefreshGrid(User.GetUsers());
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid(User.SearchUsers(textBox_search.Text));
        }

        public void RefreshGrid(DataTable table)
        {
            GridContent.FinalTable(dataGridView, table,"");
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = this.dataGridView.Rows[e.RowIndex];


            textBox_name.Text = row.Cells["name"].Value.ToString();
            textBox_pass.Text = row.Cells["d_password"].Value.ToString();

            id_dec.Text = row.Cells["id"].Value.ToString();

        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                var u = new User
                {
                    Name = textBox_name.Text,
                    Password = EncryptionHelper.Encrypt(textBox_pass.Text),
                };
                u.AddUser();
                RefreshGrid(User.GetUsers());
            }
        }
        private void edit_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid id) && id != Guid.Empty)
                {
                    var u = new User
                    {
                        Id = id,
                        Name = textBox_name.Text,
                        Password = EncryptionHelper.Encrypt(textBox_pass.Text),
                    };
                    u.EditUser();
                    RefreshGrid(User.GetUsers());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار مستخدم أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid id) && id != Guid.Empty)
                {

                    var u = new User
                    {
                        Id = id,
                    };
                    u.DeleteUser();
                    RefreshGrid(User.GetUsers());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار مستخدم أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public bool check()
        {
            if (Validation.Check("user", new List<string> { textBox_name.Text, textBox_pass.Text }))
            {
                return true;
            }
            else { return false; }
        }


        //nav
        public void AnyForm_FormClosed(object? sender, FormClosedEventArgs e) => Application.Exit();
        private void Home_btn_Click(object sender, EventArgs e) => this.Nav(new MainForm());
        private void agency_btn_Click(object sender, EventArgs e) => this.Nav(new Agencies());
        private void projects_btn_Click(object sender, EventArgs e) => this.Nav(new Projects());
        private void receipt_btn_Click(object sender, EventArgs e) => this.Nav(new Receipts());
        private void report_btn_Click(object sender, EventArgs e) => this.Nav(new Reports());
    }
}
