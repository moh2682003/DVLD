using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace DVLD.Helpers
{
    internal static class RememberMeHelper
    {
        static string FilePath = Path.Combine(Application.StartupPath, "RememberMe.txt"); 

        public static void SaveLoginInfo (string Username)
        {
            try
            {
                 File.WriteAllText(FilePath, Username);
            }
            catch (Exception ex){ MessageBox.Show(ex.Message);  }
        }

        public static string GetLoginInfo ()
        {
            if (!File.Exists(FilePath))
                return string.Empty; 


            try
            {
                return File.ReadAllText(FilePath).Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return string.Empty; 
            }

        }

        public static void DeleteLoginInfo ()
        {
            if (!File.Exists(FilePath))
                return;


            try
            {
                File.Delete(FilePath); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                
            }
        }

    }
}
