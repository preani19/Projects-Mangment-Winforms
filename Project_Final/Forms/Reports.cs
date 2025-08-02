using Project_Final.Environment;
using Project_Final.Forms;
using Project_Final.Models;
using System.Data;

namespace Project_Final
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
            this.FormClosed += AnyForm_FormClosed;
        }

        private void Report_Load(object sender, EventArgs e)
        {
            update_table(Report.SelectAll());
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            update_table(Report.SearchByName(textBox_search.Text));
        }

        public void update_table(DataTable table)
        {
            GridContent.FinalTable(dataGridView, table, "report");
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (start_date.Value < end_date.Value)
            {
                try
                {
                    MessageBox.Show("تم انشاء التقرير!", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    update_table(Report.GetByDateRange(start_date.Value, end_date.Value));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء عمل التقرير" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("تاريخ البداية لا يمكن ان يكون اكبر من تاريخ النهاية", "خطأ",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        //nav
        public void AnyForm_FormClosed(object? sender, FormClosedEventArgs e) => Application.Exit();
        private void Home_btn_Click(object sender, EventArgs e) => this.Nav(new MainForm());
        private void agency_btn_Click(object sender, EventArgs e) => this.Nav(new Agencies());
        private void projects_btn_Click(object sender, EventArgs e) => this.Nav(new Projects());
        private void receipt_btn_Click(object sender, EventArgs e) => this.Nav(new Receipts());
        private void users_btn_Click(object sender, EventArgs e) => this.Nav(new Users());
    }
}
