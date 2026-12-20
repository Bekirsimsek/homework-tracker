using Microsoft.Data.Sqlite;
using System.Globalization;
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
            OdevleriListele();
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


        private DataTable OdevleriGetir(bool aktif, string simdi)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
            SELECT
                o.Id AS AssignmentId,
                o.Baslik AS Assignment,
                o.Aciklama AS Description,
                o.BaslangicTarihi AS [Start Date],
                o.BitisTarihi AS [Due Date],

                CASE
                    WHEN t.Id IS NULL THEN 'Not Submitted'
                    ELSE 'Submitted'
                END AS Status,

                CASE
                    WHEN t.Puan IS NULL THEN 'Not Graded'
                    ELSE CAST(t.Puan AS TEXT)
                END AS Grade

            FROM OdevTanimlari o

            LEFT JOIN Odevler t
                ON t.OdevTanimId = o.Id
                AND t.OgrenciId = @ogrenciId

        " + (aktif
                    ? @"WHERE o.BaslangicTarihi <= @simdi
                AND o.BitisTarihi >= @simdi"
                    : @"WHERE o.BitisTarihi < @simdi")

                + " ORDER BY o.BitisTarihi;";

                komut.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                komut.Parameters.AddWithValue("@simdi", simdi);

                using (var okuyucu = komut.ExecuteReader())
                {
                    DataTable tablo = new DataTable();
                    tablo.Load(okuyucu);

                    return tablo;
                }
            }
        }


        private void OdevleriListele()
        {
            try
            {
                string simdi = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture);

                DataTable aktifOdevler = OdevleriGetir(true, simdi);
                DataTable suresiDolanOdevler = OdevleriGetir(false, simdi);

                dgvAktifOdevler.AutoGenerateColumns = true;
                dgvSuresiDolanOdevler.AutoGenerateColumns = true;

                dgvAktifOdevler.DataSource = aktifOdevler;
                dgvSuresiDolanOdevler.DataSource = suresiDolanOdevler;

                dgvAktifOdevler.Columns["AssignmentId"].Visible = false;
                dgvSuresiDolanOdevler.Columns["AssignmentId"].Visible = false;

                dgvAktifOdevler.ClearSelection();
                dgvSuresiDolanOdevler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Assignments could not be loaded: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
