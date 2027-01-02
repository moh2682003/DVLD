using DVLD.ApplicationType;
using DVLD.TestType;
using DVLD.UI;
using DVLD.UI.DrivingApplication;
using DVLD.UI.LocalDriverLicense;
using DVLD.UserPresntion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Login());
           
            
            
            
            //Test Run 
            Application.Run(new TestForm());


            // Debug Run 
            //Application.Run(new TestAppointment());

        }
    }
}
