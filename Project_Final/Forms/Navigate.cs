using System.ComponentModel;

namespace Project_Final.Forms
{
    static public class Navigate
    {
        public static void Nav(this Form current, Form target)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Runtime) return;
            current.Hide();
            target.Show();
        }
    }
}
