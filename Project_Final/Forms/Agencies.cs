using Project_Final.Environment;
using Project_Final.Models;
using System.Data;
using Project_Final.Forms;

namespace Project_Final
{
    public partial class Agencies : Form
    {

        public Agencies()
        {
            InitializeComponent();
            this.FormClosed += AnyForm_FormClosed;
        }

        private void Agencies_Load(object sender, EventArgs e)
        {
            var a = new Agency
            {
                AgencyName = textBox_name.Text,
                AgencyType = benf_ag_radio.Checked ? 2 : 1
            };
            RefreshGrid(Agency.GetAgencies());
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid(Agency.SearchAgencies(textBox_search.Text));
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = this.dataGridView.Rows[e.RowIndex];

            textBox_name.Text = row.Cells["name_of_agency"].Value.ToString();

            id_dec.Text = row.Cells["agency_id"].Value.ToString();

            int value3 = (int)row.Cells["agency_type"].Value;

            if (value3 == 1)
            {
                impl_ag_radio.Checked = true;
            }
            else if (value3 == 2)
            {
                benf_ag_radio.Checked = true;
            }
        }

        public void RefreshGrid(DataTable table)
        {
            GridContent.FinalTable(dataGridView, table, "agency");
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                var a = new Agency
                {
                    AgencyName = textBox_name.Text,
                    AgencyType = benf_ag_radio.Checked ? 2 : 1
                };
                a.AddAgency();
                RefreshGrid(Agency.GetAgencies());

            }
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {

                if (Guid.TryParse(id_dec.Text, out Guid aid) && aid != Guid.Empty)
                {
                    var a = new Agency
                    {
                        AgencyId = aid,
                        AgencyType = benf_ag_radio.Checked ? 2 : 1
                    };
                    a.DeleteAgency();
                    RefreshGrid(Agency.GetAgencies());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار جهة أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid aid) && aid != Guid.Empty)
                {
                    var a = new Agency
                    {
                        AgencyId = aid,
                        AgencyType = benf_ag_radio.Checked ? 2 : 1,
                        AgencyName = textBox_name.Text,
                    };
                    a.EditAgency();
                    RefreshGrid(Agency.GetAgencies());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار جهة أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public bool check()
        {
            string radio = benf_ag_radio.Checked ? "ok"
                           : impl_ag_radio.Checked ? "ok"
                           : "none";
            if (Validation.Check("agency", new List<string> { textBox_name.Text, radio }))
            {
                return true;
            }
            else { return false; }   
        }

        //nav
        public void AnyForm_FormClosed(object? sender, FormClosedEventArgs e) => Application.Exit();
        private void Home_btn_Click_1(object sender, EventArgs e) => this.Nav(new MainForm());
        private void projects_btn_Click_1(object sender, EventArgs e) => this.Nav(new Projects());
        private void receipt_btn_Click_1(object sender, EventArgs e) => this.Nav(new Receipts());
        private void report_btn_Click_1(object sender, EventArgs e) => this.Nav(new Reports());
        private void user_btn_Click(object sender, EventArgs e) => this.Nav(new Users());
    }
}
