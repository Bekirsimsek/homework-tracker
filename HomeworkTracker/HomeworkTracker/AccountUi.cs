using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal static class AccountUi
    {
        // Shows a clear error message to the user in the selected language.
        public static void ShowError(IWin32Window owner, Exception error)
        {
            string message;
            var accountError = error as AccountException;
            var databaseError = error as SqliteException;
            if (accountError != null)
                message = Localization.SelectText(accountError.TurkishMessage, accountError.Message);
            else if (databaseError != null && databaseError.SqliteExtendedErrorCode == 2067)
                message = databaseError.Message.IndexOf("StudentNumber", StringComparison.OrdinalIgnoreCase) >= 0
                    ? Localization.SelectText("Bu öğrenci numarası zaten kullanılıyor.", "This student number is already taken.")
                    : Localization.SelectText("Bu kullanıcı adı zaten kullanılıyor.", "This username is already taken.");
            else
            {
                System.Diagnostics.Debug.WriteLine(error);
                message = Localization.SelectText("İşlem tamamlanamadı. Lütfen tekrar deneyin.", "The operation could not be completed. Please try again.");
            }

            MessageBox.Show(owner, message, Localization.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
