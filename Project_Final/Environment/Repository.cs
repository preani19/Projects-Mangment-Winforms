using Microsoft.Data.SqlClient;
using Project_Final.Models;
using System.Configuration;
using System.Data;
using System.Reflection;

namespace Project_Final.Environment
{
    public class Repository 
    {
        private static readonly string ConStr = ConfigurationManager
                                                .ConnectionStrings["MyDb"]
                                                .ConnectionString;

        public static DataTable GetAll( string procName, Dictionary<string, object>? parameters = null)
        {
            var table = new DataTable();
            using var con = new SqlConnection(ConStr);
            using var cmd = new SqlCommand(procName, con)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (parameters != null)
                foreach (var kvp in parameters)
                    cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }


        public static void Execute(
        string procName,
        Dictionary<string, object>? parameters = null)
        {
            try
            {
                using var con = new SqlConnection(ConStr);
                using var cmd = new SqlCommand(procName, con)
                {
                    CommandType = CommandType.StoredProcedure
                };

               
                 foreach (var p in parameters)
                 cmd.Parameters.AddWithValue(p.Key, p.Value);
                

                con.Open();
                cmd.ExecuteNonQuery();

                
                MessageBox.Show("تمت العملية بنجاح!", "نجاح",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("لا يمكن حذف بيانات مرتبطة بجداول أخرى.",
                                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("حدث خطأ أثناء العملية:\n" + ex.Message,
                                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static bool Login(string Name, string Pass)
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(ConStr))
            using (var cmd = new SqlCommand("SELECT password FROM users WHERE name = @Name", con))
            {
                cmd.Parameters.AddWithValue("@Name", Name);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            if (dt.Rows.Count == 0)
                return false;   

            
            string encrypted = dt.Rows[0]["password"].ToString();
            string decrypted;
            try
            {
                decrypted = EncryptionHelper.Decrypt(encrypted);
            }
            catch
            {
                return false;   
            }

            return decrypted == Pass;
        }

    }
}
