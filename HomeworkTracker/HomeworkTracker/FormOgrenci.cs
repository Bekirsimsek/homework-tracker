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
            if (ofdPdf.ShowDialog() == DialogResult.OK)
            {
                txtPdfYolu.Text = ofdPdf.FileName;
            }
        }
    }
}
