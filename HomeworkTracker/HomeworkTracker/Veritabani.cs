using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace HomeworkTracker
{
    internal class Veritabani
    {
        private static readonly string dosyaYolu =
     Path.Combine(AppContext.BaseDirectory, "homework.db");

        public static SqliteConnection OpenConnection()
        {
            var baglanti = new SqliteConnection(
                $"Data Source={dosyaYolu};Foreign Keys=True");

            baglanti.Open();
            return baglanti;
        }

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

                INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Rol)
                VALUES ('ogretmen1', '1234', 'Deneme Öğretmen', 'Ogretmen');

                INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Rol)
                        VALUES ('ogrenci1', '1234', 'Ayşe Yılmaz', 'Ogrenci');
                
                 INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Rol)
                        VALUES ('ogrenci2', '1234', 'Mehmet Yılmaz', 'Ogrenci');
            ";
                komut.ExecuteNonQuery();

                UpdateSubmissionSchema(baglanti);

                if (isNewDatabase)
                {
                    InsertSampleAssignment(baglanti);
                }

                ClassMigration.Apply(baglanti);
            }
        }

        // Hiç ödev tanımı yoksa denemek için bir tane ekler.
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
