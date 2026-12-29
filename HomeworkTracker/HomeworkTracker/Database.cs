using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal class Database
    {
        private static readonly string dosyaYolu =
     Path.Combine(AppContext.BaseDirectory, "homework.db");

        // Opens a connection to the homework.db file next to the program.
        public static SqliteConnection OpenConnection()
        {
            var baglanti = new SqliteConnection(
                $"Data Source={dosyaYolu};Foreign Keys=True");

            baglanti.Open();
            return baglanti;
        }

        // Creates or updates all tables and adds the demo accounts when the program starts.
        public static void InitializeDatabase()
        {
            using (var baglanti = OpenConnection())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
                 SELECT COUNT(*)
                 FROM sqlite_master
                 WHERE type = 'table'
                 AND name = 'OdevTanimlari';";

                bool isNewDatabase =
                    Convert.ToInt64(komut.ExecuteScalar()) == 0;

                komut.CommandText = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL UNIQUE,
                    Sifre TEXT NOT NULL,
                    AdSoyad TEXT NOT NULL,
                    Rol TEXT NOT NULL
                );

                                  
                 CREATE TABLE IF NOT EXISTS OdevTanimlari (
                   Id INTEGER PRIMARY KEY AUTOINCREMENT,
                   OgretmenId INTEGER NOT NULL REFERENCES Kullanicilar(Id),
                   Baslik TEXT NOT NULL,
                   Aciklama TEXT NOT NULL DEFAULT '',
                   BaslangicTarihi TEXT NOT NULL,
                   BitisTarihi TEXT NOT NULL,
                   CHECK (BitisTarihi >= BaslangicTarihi)
);

                CREATE TABLE IF NOT EXISTS Odevler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OgrenciId INTEGER NOT NULL REFERENCES Kullanicilar(Id),
                    Baslik TEXT NOT NULL,
                  DosyaAdi TEXT NOT NULL,
                   Dosya BLOB NOT NULL,
                    YuklemeTarihi TEXT NOT NULL,
                    Puan INTEGER
);

            ";
                komut.ExecuteNonQuery();

                AccountMigration.Apply(baglanti);
                UpdateSubmissionSchema(baglanti);

                if (isNewDatabase)
                {
                    // Seed demo accounts only for a new database; renamed accounts must not reappear.
                    InsertDemoAccount(baglanti, "ogretmen1", "Deneme Öğretmen", AccountService.TeacherRole);
                    InsertDemoAccount(baglanti, "ogrenci1", "Ayşe Yılmaz", AccountService.StudentRole, "DEMO-001");
                    InsertDemoAccount(baglanti, "ogrenci2", "Mehmet Yılmaz", AccountService.StudentRole, "DEMO-002");
                    InsertSampleAssignment(baglanti);
                }

                ClassMigration.Apply(baglanti);
            }
        }

        // Adds a demo account with the password 1234 if it does not exist yet.
        private static void InsertDemoAccount(SqliteConnection connection, string username, string fullName, string role, string studentNumber = null)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT OR IGNORE INTO Kullanicilar
                    (KullaniciAdi, Sifre, PasswordHash, AdSoyad, Rol, StudentNumber)
                    VALUES (@username, '', @hash, @name, @role, @studentNumber);";
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@hash", PasswordService.Hash("1234"));
                command.Parameters.AddWithValue("@name", fullName);
                command.Parameters.AddWithValue("@role", role);
                command.Parameters.AddWithValue("@studentNumber", (object)studentNumber ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        // Adds one sample assignment when there are no assignments, so the app can be tested.
        private static void InsertSampleAssignment(SqliteConnection baglanti)
        {
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
                INSERT INTO OdevTanimlari
                    (OgretmenId, Baslik, Aciklama, BaslangicTarihi, BitisTarihi)
                SELECT
                    Id,
                    'Örnek Ödev',
                    'Deneme için eklenmiştir',
                    datetime('now', 'localtime'),
                    datetime('now', 'localtime', '+30 days')
                FROM Kullanicilar
                WHERE KullaniciAdi = 'ogretmen1'
                AND NOT EXISTS (SELECT 1 FROM OdevTanimlari);";

                komut.ExecuteNonQuery();
            }
        }

        // Returns true when the submissions table already has the given column.
        private static bool HasSubmissionColumn(
    SqliteConnection baglanti,
    SqliteTransaction transaction,
    string sutunAdi)
        {
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = transaction;
                komut.CommandText = "PRAGMA table_info(Odevler);";

                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        if (okuyucu.GetString(1) == sutunAdi)
                            return true;
                    }
                }
            }

            return false;
        }

        // Adds missing columns and rules to the submissions table of an old database.
        private static void UpdateSubmissionSchema(
    SqliteConnection baglanti)
        {
            using (var transaction = baglanti.BeginTransaction())
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = transaction;

                if (!HasSubmissionColumn(baglanti, transaction, "OdevTanimId"))
                {
                    komut.CommandText = @"
                ALTER TABLE Odevler
                ADD COLUMN OdevTanimId INTEGER
                REFERENCES OdevTanimlari(Id);";

                    komut.ExecuteNonQuery();
                }

                if (!HasSubmissionColumn(baglanti, transaction, "TeslimAciklamasi"))
                {
                    komut.CommandText = @"
                ALTER TABLE Odevler
                ADD COLUMN TeslimAciklamasi TEXT NOT NULL DEFAULT '';";

                    komut.ExecuteNonQuery();
                }

                komut.CommandText = @"
            CREATE UNIQUE INDEX IF NOT EXISTS UX_OdevTeslim
            ON Odevler(OgrenciId, OdevTanimId);";

                komut.ExecuteNonQuery();
                transaction.Commit();
            }
        }

    }
}
