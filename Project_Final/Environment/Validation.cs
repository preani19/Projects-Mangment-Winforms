using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Final.Environment
{
    public class Validation
    {
        public static bool Check(string type, List<string> arg)
        {
            if (type == "agency") 
            {
                if (arg[0] == "" )
                {
                    MessageBox.Show("الرجاء ادخال اسم الجهة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if(arg[1] == "none")
                {
                    MessageBox.Show("الرجاء دخال نوع الجهة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            if (type == "user") 
            {
                if (arg[0] == "" )
                {
                    MessageBox.Show("الرجاء دخال اسم المستخدم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if(arg[1].Length < 8  )
                {
                    MessageBox.Show("الرجاء ادخال رمز الجهة اكبر من 8 رموز", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            if (type == "project") 
            {
                if (arg[0] == "")
                {
                    MessageBox.Show("الرجاء ادخال اسم المشروع", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (arg[1] == "none")
                {
                    MessageBox.Show("الرجاء ادخال نوع المشروع", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (decimal.Parse(arg[2]) < 250000 || decimal.Parse(arg[2]) > 1000000000)
                {
                    MessageBox.Show("الرجاء دخال رقم بين ال 250,000 و 1,000,000,000", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (arg[3] == "none")
                {
                    MessageBox.Show("الرجاء ادخال جهة مستفيدة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            if (type == "receipt") 
            {
                if (arg[0] == "none")
                {
                    MessageBox.Show("الرجاء ادخال نوع السند", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (decimal.Parse(arg[1]) < 250000 || decimal.Parse(arg[1]) > 1000000000)
                {
                    MessageBox.Show("الرجاء دخال رقم بين ال 250,000 و 1,000,000,000", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (arg[2] == "none")
                {
                    MessageBox.Show("الرجاء ادخال جهة منفذة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (arg[3] == "none")
                {
                    MessageBox.Show("الرجاء ادخال المشروع", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }
    }
}
