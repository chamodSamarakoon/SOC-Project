using System;
using System.Windows.Forms;

namespace AgriConnect.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string target = (args != null && args.Length > 0) ? args[0].Trim().ToLower() : "";

            if (target == "croplisting")
            {
                Application.Run(new CropListingForm());
            }
            else if (target == "inventory")
            {
                Application.Run(new ManageInventoryForm());
            }
            else
            {
                Application.Run(new Form1());
            }
        }
    }
}