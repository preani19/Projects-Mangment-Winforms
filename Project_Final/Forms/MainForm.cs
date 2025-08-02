using Project_Final.Environment;
using Project_Final.Forms;
using Project_Final.Models;
using System.Data;

namespace Project_Final
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.FormClosed += AnyForm_FormClosed;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DataTable dt = Repository.GetAll("statis_numbers");

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];

                projects_number.Text = row["project_nums"].ToString();
                impl_agency.Text = row["Impl_nums"].ToString();
                benf_agency.Text = row["Benef_nums"].ToString();
                receipts_number.Text = row["Recei_nums"].ToString();
            }

        }

        //nav
        public void AnyForm_FormClosed(object? sender, FormClosedEventArgs e) => Application.Exit();
        private void impl_agency_btn_Click(object sender, EventArgs e) => this.Nav(new Agencies());
        private void projects_btn_Click(object sender, EventArgs e) => this.Nav(new Projects());
        private void receipt_btn_Click(object sender, EventArgs e) => this.Nav(new Receipts());
        private void report_btn_Click(object sender, EventArgs e) => this.Nav(new Reports());
        private void users_btn_Click(object sender, EventArgs e) => this.Nav(new Users());
    }
}