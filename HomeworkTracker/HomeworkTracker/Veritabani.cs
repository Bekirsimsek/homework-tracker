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

        public static SqliteConnection BaglantiAc()
        {
            var baglanti = new SqliteConnection($"Data Source={dosyaYolu}");
            baglanti.Open();
            return baglanti;
        }

        public static void Hazirla()
        {
            using (var baglanti = BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL UNIQUE,
                    Sifre TEXT NOT NULL,
                    AdSoyad TEXT NOT NULL,
                    Rol TEXT NOT NULL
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
            ";
                komut.ExecuteNonQuery();
            }
        }
    }
}
