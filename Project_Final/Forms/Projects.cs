using Project_Final.Environment;
using Project_Final.Forms;
using Project_Final.Models;
using System.Data;


namespace Project_Final
{
    public partial class Projects : Form
    {
        public Projects()
        {
            InitializeComponent();
            this.FormClosed += AnyForm_FormClosed;
        }
        private void Projects_Load_1(object sender, EventArgs e)
        {
            RefreshGrid(Project.GetProjects());
        }


        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid(Project.SearchProjects(textBox_search.Text));
        }


        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = this.dataGridView.Rows[e.RowIndex];


            textBox_name.Text = row.Cells["project_name"].Value.ToString();


            id_dec.Text = row.Cells["project_id"].Value.ToString();


            int value3 = (int)row.Cells["type_of_porject"].Value;

            if (value3 == 1)
            {
                impl_ag_radio.Checked = true;
            }
            else if (value3 == 2)
            {
                benf_ag_radio.Checked = true;
            }
            cost_num.Value = (Decimal)row.Cells["total_cost"].Value;
            dateTime.Value = (DateTime)row.Cells["start_date"].Value;
            comboBox1.SelectedValue = row.Cells["agency_id"].Value;

        }

        public void RefreshGrid(DataTable table)
        {
            GridContent.FinalTable(dataGridView, table, "project");


            var agencies = Project.GetBenf();
            comboBox1.DataSource = agencies;
            comboBox1.DisplayMember = "name_of_agency";
            comboBox1.ValueMember = "agency_id";

        }


        private void add_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                Guid befAgencyId = Guid.Parse(comboBox1.SelectedValue.ToString());

                var p = new Project
                {
                    ProjectName = textBox_name.Text,
                    ProjectType = benf_ag_radio.Checked ? 2 : 1,
                    ProjectDate = dateTime.Value,
                    ProjectCost = cost_num.Value,
                    BefId = befAgencyId
                };
                p.AddProject();
                RefreshGrid(Project.GetProjects());
            }
        }



        private void delete_btn_Click(object sender, EventArgs e)
        {

            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid pid) && pid != Guid.Empty)
                {
                    var p = new Project
                    {
                        ProjectId = pid
                    };
                    p.DeleteProject();
                    RefreshGrid(Project.GetProjects());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار مشروع أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            if (check())
            {
                if (Guid.TryParse(id_dec.Text, out Guid pid) && pid != Guid.Empty)
                {
                    Guid befAgencyId = Guid.Parse(comboBox1.SelectedValue.ToString());
                    var p = new Project
                    {
                        ProjectId = pid,
                        ProjectType = benf_ag_radio.Checked ? 2 : 1,
                        ProjectName = textBox_name.Text,
                        BefId = befAgencyId,
                        ProjectCost = cost_num.Value,
                        ProjectDate = dateTime.Value,

                    };
                    p.EditProject();
                    RefreshGrid(Project.GetProjects());
                    id_dec.Text = null;
                }
                else
                {
                    MessageBox.Show("الرجاء اختيار مشروع أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public bool check()
        {
            string radio = benf_ag_radio.Checked ? "2"
                           : impl_ag_radio.Checked ? "1"
                           : "none";

            string combo = comboBox1.SelectedValue == null ? "none"
                           : comboBox1.SelectedValue.ToString();

            if (Validation.Check("project", new List<string> { textBox_name.Text, radio, cost_num.Value.ToString() , combo }))
            {
                return true;
            }
            else { return false; }

        }

        //nav
        public void AnyForm_FormClosed(object? sender, FormClosedEventArgs e) => Application.Exit();
        private void agency_btn_Click_1(object sender, EventArgs e) => this.Nav(new Agencies());
        private void report_btn_Click_1(object sender, EventArgs e) => this.Nav(new Reports());
        private void Home_btn_Click_1(object sender, EventArgs e) => this.Nav(new MainForm());
        private void receipt_btn_Click_1(object sender, EventArgs e) => this.Nav(new Receipts());
        private void users_btn_Click(object sender, EventArgs e) => this.Nav(new Users());

    }
}
