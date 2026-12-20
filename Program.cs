using System;

namespace SinemaBiletiSistemi
{
    class Program
    {
        // Sabit tam bilet fiyatı
        const double TAM_BILET_FIYATI = 200.0;
        const int MAKSIMUM_BILET = 100;

        // Satılan biletleri tutan diziler
        static string[] izleyiciAdlari = new string[MAKSIMUM_BILET];
        static string[] salonKodlari = new string[MAKSIMUM_BILET];
        static double[] biletTutarlari = new double[MAKSIMUM_BILET];
        static int satilanBiletSayisi = 0;

        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== SİNEMA BİLETİ SATIŞ SİSTEMİ ===");
                Console.WriteLine("1. Yeni Bilet Satışı");
                Console.WriteLine("2. Bilet Ara (İzleyici Adına Göre)");
                Console.WriteLine("3. Salon Bazlı Hasılat Dökümü");
                Console.WriteLine("4. Toplam Hasılat ve Sadakat İndirimi (Recursive)");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        Console.WriteLine("Bilet satış modülü yakında eklenecek.");
                        break;
                    case "2":
                        Console.WriteLine("Bilet arama modülü yakında eklenecek.");
                        break;
                    case "3":
                        Console.WriteLine("Salon hasılat modülü yakında eklenecek.");
                        break;
                    case "4":
                        Console.WriteLine("Recursive hasılat modülü yakında eklenecek.");
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Sistemden çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                        break;
                }
            }
        }
    }
}