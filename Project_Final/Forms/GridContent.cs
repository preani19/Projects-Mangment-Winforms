using Project_Final.Environment;
using System.Data;
using System.Windows.Forms;

namespace Project_Final
{
    public class GridContent
    {
        public static void FinalTable(DataGridView grid,DataTable table, string s)
        {
            if(s == "agency")
            {
                table.Columns.Add("agency_type_text", typeof(string));

                foreach (DataRow row in table.Rows)
                {
                    int type = Convert.ToInt32(row["agency_type"]);
                    row["agency_type_text"] = type == 2 ? "مستفيدة"
                                           : type == 1 ? "تنفيذية"
                                           : "أخرى";
                }

                grid.DataSource = table;

                grid.Columns["agency_type"].Visible = false;
                grid.Columns["agency_id"].Visible = false;

                grid.Columns["name_of_agency"].HeaderText = "اسم الجهة";
                grid.Columns["agency_type_text"].HeaderText = "نوع الجهة";
                
            }

            else if (s == "project")
            {
                table.Columns.Add("project_type_text", typeof(string));

                foreach (DataRow row in table.Rows)
                {
                    int type = Convert.ToInt32(row["type_of_porject"]);
                    row["project_type_text"] = type == 2 ? "استثماري"
                                           : type == 1 ? "تنفيذي"
                                           : "أخرى";
                }

                grid.DataSource = table;


                grid.Columns["type_of_porject"].Visible = false;
                grid.Columns["project_id"].Visible = false;
                grid.Columns["agency_id"].Visible = false;


                grid.Columns["project_name"].HeaderText = "اسم المشروع";
                grid.Columns["project_type_text"].HeaderText = "نوع المشروع";
                grid.Columns["total_cost"].HeaderText = "التكلفة";
                grid.Columns["agency_name"].HeaderText = "الجهة المستفيدة";
                grid.Columns["start_date"].HeaderText = "تاريخ المباشرة";
                
            }

            else if (s == "recipt")
            {
                table.Columns.Add("receipt_type_text", typeof(string));

                foreach (DataRow row in table.Rows)
                {
                    int type = Convert.ToInt32(row["receipt_type"]);
                    row["receipt_type_text"] = type == 2 ? "سند صرف"
                                           : type == 1 ? "سند قبض"
                                           : "أخرى";
                }

                grid.DataSource = table;


                grid.Columns["receipt_type"].Visible = false;
                grid.Columns["p_id"].Visible = false;
                grid.Columns["im_agency_id"].Visible = false;
                grid.Columns["receipt_id"].Visible = false;


                grid.Columns["notes"].HeaderText = "الملاحظات";
                grid.Columns["cost"].HeaderText = "التكلفة";
                grid.Columns["impl_name"].HeaderText = "الجهة المنفذة";
                grid.Columns["receipt_date"].HeaderText = "تاريخ الصك";
                grid.Columns["receipt_type_text"].HeaderText = "نوع الصك";
                grid.Columns["p_name"].HeaderText = "اسم المشروع";
                
            }

            else if (s == "report")
            {
                table.Columns.Add("type_project", typeof(string));
                table.Columns.Add("type_rece", typeof(string));

                foreach (DataRow row in table.Rows)
                {
                    int raw = Convert.ToInt32(row["type_p"]);
                    row["type_project"] = raw == 1 ? "استشاري"
                                         : raw == 2 ? "تنفيذي"
                                         : "أخرى";


                }
                foreach (DataRow row in table.Rows)
                {
                    int raw = Convert.ToInt32(row["receipt_type"]);
                    row["type_rece"] = raw == 1 ? "سند قبض"
                                         : raw == 2 ? "سند صرف"
                                         : "أخرى";

                }

                grid.DataSource = table;

                grid.Columns["type_p"].Visible = false;
                grid.Columns["receipt_type"].Visible = false;


                grid.Columns["project_name"].HeaderText = "اسم المشروع";
                grid.Columns["type_project"].HeaderText = "نوع المشروع";
                grid.Columns["benf_agency"].HeaderText = "اسم الجهة المستفيدة";
                grid.Columns["receipt_date"].HeaderText = "تاريخ السند";
                grid.Columns["total_cost"].HeaderText = "الكلفة الكاملة";
                grid.Columns["type_rece"].HeaderText = "نوع السند";
                grid.Columns["cost"].HeaderText = "مبلغ السند";

            }
            else
            {
                grid.DataSource = table;

                table.Columns.Add("d_password", typeof(string));
                foreach (DataRow row in table.Rows)
                {
                    string raw = EncryptionHelper.Decrypt(row["password"].ToString());
                    row["d_password"] = raw;
                }

                grid.Columns["id"].Visible = false;
                grid.Columns["password"].Visible = false;

                grid.Columns["name"].HeaderText = "اسم المستخدم";
                grid.Columns["d_password"].HeaderText = "رمز المستخدم";
                
            }

        }
    }
}
