using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkTracker
{
    internal static class PdfYardimci
    {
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
