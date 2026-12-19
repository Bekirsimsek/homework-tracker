using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeworkTracker
{
    public partial class FormOgrenci : Form
    {
        private readonly int ogrenciId;
        public FormOgrenci(int id, string adSoyad)
        {
            InitializeComponent();
            ogrenciId = id;
            Text = "Hoş geldin, " + adSoyad;
        }



        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            if (ofdPdf.ShowDialog() != DialogResult.OK)
                return;

            string dosyaYolu = ofdPdf.FileName;

            try
            {
                if (!PdfGecerliMi(dosyaYolu))
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        "Please select a valid PDF file.",
                        "Invalid File",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                txtPdfYolu.Text = dosyaYolu;
            }
            catch (Exception ex)
            {
                txtPdfYolu.Clear();

                MessageBox.Show(
                    "File could not be read: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool PdfGecerliMi(string dosyaYolu)
        {
            if (Path.GetExtension(dosyaYolu).ToLowerInvariant() != ".pdf")
                return false;

            using (BinaryReader reader = new BinaryReader(File.OpenRead(dosyaYolu)))
            {
                byte[] header = reader.ReadBytes(5);

                return Encoding.ASCII.GetString(header) == "%PDF-";
            }
        }

    }
}
