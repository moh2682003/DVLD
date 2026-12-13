using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms; 

namespace DVLD.Helpers
{
    internal static class ImageHelper
    {
        const string ImageFolder = "Images";  
       public static  string GetImageFolder ()
        {
            string FolderPath = Path.Combine (Application.StartupPath, ImageFolder);

          
            
           Directory.CreateDirectory (FolderPath);
            

            return FolderPath; 
        }


        public static string CopyImage (string SourcePath)
        {
            if (string.IsNullOrEmpty(SourcePath))
                return string.Empty;
            if (!File.Exists (SourcePath))
                return string.Empty;

            string Folder = GetImageFolder();
            string Extention = Path.GetExtension(SourcePath);
            string newName = Guid.NewGuid ().ToString () +Extention;
            string Destination = Path.Combine(Folder, newName);

            File.Copy (SourcePath, Destination);
            return newName;
        }

        public static string GetFullPath(string ImageName)
        {
            if (string.IsNullOrEmpty(ImageName))
                return string.Empty;

            string FullPath = Path.Combine(GetImageFolder(), ImageName);

            if (!File.Exists(FullPath))
                return string.Empty;

            return FullPath;
        }

        public static void DeleteImage (string ImageName)
        {
            if (string.IsNullOrEmpty (ImageName))
                return;

            string FullPath = GetFullPath(ImageName);

            if (!File.Exists (FullPath))
                return;

            try
            { File.Delete(FullPath);  }

            catch (Exception ex){ Console.WriteLine(ex.Message);  }


        }

    }
}
