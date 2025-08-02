using Project_Final.Environment;
using Project_Final.Forms;
using Project_Final.Models;
using System.Data;

namespace Project_Final
{
    public partial class Receipts : Form
    {
        public Receipts()
        {
            InitializeComponent();
            this.FormClosed += AnyForm_FormClosed;
        }

        private void Receipts_Load(object sender, EventArgs e)
        {
            RefreshGrid(Receipt.GetReceipts());
        }
        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid(Receipt.SearchReceipts( textBox_search.Text));
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = this.dataGridView.Rows[e.RowIndex];


            id_dec.Text = row.Cells["receipt_id"].Value.ToString();

            int value3 = (byte)row.Cells["receipt_type"].Value;

            if (value3 == 1)
            {
                receipt_type1.Checked = true;
            }
            else if (value3 == 2)
            {
                receipt_type2.Checked = true;
            }


            var impl = row.Cells["im_agency_id"].Value;
            if (impl != null)
            {
                comboBox_impl.SelectedValue = impl;
            }

            comboBox_projects.SelectedValue = row.Cells["p_id"].Value;

            dateTime.Value = (DateTime)row.Cells["receipt_date"].Value;
            cost_num.Value = Convert.ToDecimal(row.Cells["cost"].Value);
            notes.Text = row.Cells["notes"].Value.ToString();


        }



        public void RefreshGrid(DataTable table)
        {
            GridContent.FinalTable(dataGridView, table, "recipt");


            var agencies = Receipt.GetImplementersForReceipts();
            comboBox_impl.DataSource = agencies;
            comboBox_impl.DisplayMember = "name_of_agency";
            comboBox_impl.ValueMember = "agency_id";

            var projects = Receipt.GetProjectsForReceipts();
            comboBox_projects.DataSource = projects;
            comboBox_projects.DisplayMember = "project_name";
            comboBox_projects.ValueMember = "project_id";

        }

        private void receipt_type2_CheckedChanged(object sender, EventArgs e)
        {

            if (receipt_type2.Checked)
            {
                comboBox_impl.Enabled = true;
            }
            else
            {
                comboBox_impl.Enabled = false;
            }
        }




        private void add_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                Guid implId = Guid.Parse(comboBox_impl.SelectedValue.ToString());
                Guid progectId = Guid.Parse(comboBox_projects.SelectedValue.ToString());

                var r = new Receipt
                {
                    ProjectId = progectId,
                    RecType = receipt_type1.Checked ? 1 : 2,
                    RecDate = dateTime.Value,
                    RecCost = cost_num.Value,
                    ImplId = receipt_type2.Checked ? implId : null,
                    RecNotes = notes.Text
                };
                r.AddReceipt();
                RefreshGrid(Receipt.GetReceipts());
            }
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid rid) && rid != Guid.Empty)
                {
                    var r = new Receipt
                    {
                        RecId = rid
                    };
                    r.DeleteReceipt();
                    RefreshGrid(Receipt.GetReceipts());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار سند أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid recid) && recid != Guid.Empty)
                {

                    Guid? impld = receipt_type2.Checked
                    ? Guid.Parse(comboBox_impl.SelectedValue.ToString())
                    : null;

                    Guid progectId = Guid.Parse(comboBox_projects.SelectedValue.ToString());

                    var r = new Receipt
                    {
                        RecId = recid,
                        ProjectId = progectId,
                        RecType = receipt_type1.Checked ? 1 : 2,
                        RecDate = dateTime.Value,
                        RecCost = cost_num.Value,
                        ImplId = impld,
                        RecNotes = notes.Text

                    };
                    r.EditReceipt();
                    RefreshGrid(Receipt.GetReceipts());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار سند أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public bool check()
        {
            string radio = receipt_type2.Checked ? "2"
                           : receipt_type1.Checked ? "1"
                           : "none";
            string combo1 = comboBox_impl.SelectedValue == null && receipt_type2.Checked ? "none"
                           : comboBox_impl.SelectedValue == null && receipt_type1.Checked ? "ok"
                           : comboBox_impl.SelectedValue.ToString();

            string combo2 = comboBox_projects.SelectedValue == null ? "none"
                           : comboBox_impl.SelectedValue.ToString();

            if (Validation.Check("receipt", new List<string> { radio, cost_num.Value.ToString() , combo1,combo2 }))
            {
                return true;
            }
            else { return false; }
        }

        //nav
        public void AnyForm_FormClosed(object? sender, FormClosedEventArgs e) => Application.Exit();
        private void Home_btn_Click_1(object sender, EventArgs e) => this.Nav(new MainForm());
        private void agency_btn_Click_1(object sender, EventArgs e) => this.Nav(new Agencies());
        private void projects_btn_Click_1(object sender, EventArgs e) => this.Nav(new Projects());
        private void report_btn_Click_1(object sender, EventArgs e) => this.Nav(new Reports());
        private void users_btn_Click(object sender, EventArgs e) => this.Nav(new Users());
    }
}
