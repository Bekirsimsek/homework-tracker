using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkTracker
{
    internal static class PdfHelper
    {
        // Saves the PDF bytes to a temporary file and opens it with the default PDF viewer.
        public static void OpenPdf(string dosyaAdi, byte[] dosya)
        {
            string klasor = Path.Combine(
               Path.GetTempPath(), Guid.NewGuid().ToString());

            Directory.CreateDirectory(klasor);

            string yol= Path.Combine(klasor, dosyaAdi);

            File.WriteAllBytes(yol, dosya);

            Process.Start(yol);


        }
    }
}
