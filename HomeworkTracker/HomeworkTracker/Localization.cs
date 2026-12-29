using System.Globalization;
using System.Windows.Forms;

namespace HomeworkTracker
{
    // Programın dilini tutar. Bütün formlar yazılarını buradan seçer.
    internal static class Localization
    {
        public static bool Ingilizce { get; private set; }

        // Butonda geçilecek dilin kısaltması yazar.
        public static string ButonYazisi
        {
            get { return Ingilizce ? "TR" : "EN"; }
        }

        // Switches the program between Turkish and English.
        public static void ToggleLanguage()
        {
            Ingilizce = !Ingilizce;

            // Butonlar yazıyı büyük harfe çevirir. Türkçe kuralında "i" harfi "İ" olur,
            // İngilizcede "I" olmalı. Bu yüzden kültürü de değiştiriyoruz.
            CultureInfo.CurrentCulture =
                new CultureInfo(Ingilizce ? "en-US" : "tr-TR");
        }

        // Returns the Turkish or the English text, depending on the selected language.
        public static string SelectText(string turkce, string ingilizce)
        {
            return Ingilizce ? ingilizce : turkce;
        }

        // Changes only the title of a table column. The column name in the code stays the same.
        public static void SetColumnHeader(DataGridView tablo, string sutun, string ingilizce)
        {
            if (tablo.Columns.Contains(sutun))
                tablo.Columns[sutun].HeaderText = SelectText(sutun, ingilizce);
        }
    }
}
