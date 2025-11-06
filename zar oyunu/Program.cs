using System;
using System.Globalization;

namespace ZarStratejisi
{
    class Program
    {
        static Random rng = new Random();
        const double HouseEdge = 0.05; // %5 kasa avantajı

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            decimal bakiye = 1000m;

            while (true)
            {
                Console.WriteLine("\n🎲 Zar Stratejisi");
                Console.WriteLine("1) Tek / Çift");
                Console.WriteLine("2) Toplam sayı (2–12)");
                Console.WriteLine("3) Toplam 7");
                Console.WriteLine("4) 7’den düşük mü yüksek mi?");
                Console.WriteLine("5) Bakiye göster");
                Console.WriteLine("0) Çıkış");
                Console.Write("Seçimin: ");
                var secim = Console.ReadLine();

                if (secim == "0") break;
                if (secim == "5") { Console.WriteLine($"💼 Bakiye: {bakiye:F2} TL"); continue; }

                decimal bahis = OkuBahis(bakiye);
                if (bahis == 0) continue;

                // Kullanıcı bahsini seçer
                BetResult bet;
                switch (secim)
                {
                    case "1": bet = Hazirla_TekCift(); break;
                    case "2": bet = Hazirla_ToplamSayi(); break;
                    case "3": bet = Hazirla_Toplam7(); break;
                    case "4": bet = Hazirla_YuksekDusuk(); break;
                    default:
                        Console.WriteLine("Geçersiz seçim."); continue;
                }

                Console.Write("Zarları atmak için Enter…");
                Console.ReadLine();

                // Zarlar atılır
                int z1 = ZarAt(), z2 = ZarAt();
                int toplam = z1 + z2;

                bool kazandi = bet.KazanmaKriteri(toplam);
                decimal kar = kazandi ? bahis * (decimal)bet.NetOran : -bahis;
                bakiye += kar;

                // Sonuç ekranı (sadece net bilgi)
                Console.WriteLine($"\n🎲 Zarlar: {z1} + {z2} = {toplam}");
                YazRenkli(kazandi ? "✅ Kazandınız!" : "❌ Kaybettiniz.", kazandi ? ConsoleColor.Green : ConsoleColor.Red);
                Console.WriteLine($"Bahis: {bet.Ad}");
                Console.WriteLine($"Olasılık: {bet.PKesir()}  (~{bet.POndalik():F4})");
                Console.WriteLine($"Kâr/Zarar: {(kar >= 0 ? "+" : "")}{kar:F2} TL");
                Console.WriteLine($"Yeni Bakiye: {bakiye:F2} TL");

                if (bakiye <= 0)
                {
                    YazRenkli("Bakiye bitti. Oyun sona erdi.", ConsoleColor.Red);
                    break;
                }
            }
        }

        // ---- Bahis hazırlayıcıları ----
        static BetResult Hazirla_TekCift()
        {
            Console.Write("Tek mi Çift mi? (T/C): ");
            bool tekSecildi = (Console.ReadLine()?.Trim().ToUpperInvariant() == "T");

            int num = 18, den = 36;
            double fairNet = (double)den / num - 1;
            double net = fairNet * (1 - HouseEdge);

            return new BetResult
            {
                Ad = tekSecildi ? "TEK" : "ÇİFT",
                PN = num,
                PD = den,
                NetOran = net,
                KazanmaKriteri = (sum) =>
                {
                    bool tek = (sum % 2 == 1);
                    return tekSecildi ? tek : !tek;
                }
            };
        }

        static BetResult Hazirla_ToplamSayi()
        {
            int hedef = OkuAralik("Hedef toplam (2–12): ", 2, 12);
            int num = YolSayisi(hedef), den = 36;
            double fairNet = (num == 0) ? 0 : (double)den / num - 1;
            double net = fairNet * (1 - HouseEdge);

            return new BetResult
            {
                Ad = $"Toplam {hedef}",
                PN = num,
                PD = den,
                NetOran = net,
                KazanmaKriteri = (sum) => sum == hedef
            };
        }

        static BetResult Hazirla_Toplam7()
        {
            int num = 6, den = 36;
            double fairNet = (double)den / num - 1;
            double net = fairNet * (1 - HouseEdge);

            return new BetResult
            {
                Ad = "Toplam 7",
                PN = num,
                PD = den,
                NetOran = net,
                KazanmaKriteri = (sum) => sum == 7
            };
        }

        static BetResult Hazirla_YuksekDusuk()
        {
            Console.Write("7’den (Y)üksek mi, (D)üşük mü?: ");
            bool yuksek = (Console.ReadLine()?.Trim().ToUpperInvariant() == "Y");

            int num = 15, den = 36;
            double fairNet = (double)den / num - 1;
            double net = fairNet * (1 - HouseEdge);

            return new BetResult
            {
                Ad = yuksek ? "7’den YÜKSEK" : "7’den DÜŞÜK",
                PN = num,
                PD = den,
                NetOran = net,
                KazanmaKriteri = (sum) => yuksek ? (sum > 7) : (sum < 7)
            };
        }

        // ---- Yardımcılar ----
        static int ZarAt() => rng.Next(1, 7);

        static int YolSayisi(int toplam) => toplam switch
        {
            2 => 1,
            3 => 2,
            4 => 3,
            5 => 4,
            6 => 5,
            7 => 6,
            8 => 5,
            9 => 4,
            10 => 3,
            11 => 2,
            12 => 1,
            _ => 0
        };

        static decimal OkuBahis(decimal bakiye)
        {
            while (true)
            {
                Console.Write($"Bahis (Mevcut {bakiye:F2} TL, 0=iptal): ");
                if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var m))
                {
                    if (m == 0) return 0;
                    if (m > 0 && m <= bakiye) return m;
                }
                Console.WriteLine("Geçersiz miktar.");
            }
        }

        static int OkuAralik(string mesaj, int min, int max)
        {
            while (true)
            {
                Console.Write(mesaj);
                if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"[{min}–{max}] aralığında giriniz.");
            }
        }

        static void YazRenkli(string text, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = old;
        }

        // ---- Model ----
        class BetResult
        {
            public string Ad { get; set; } = "";
            public int PN { get; set; } = 0;
            public int PD { get; set; } = 36;
            public double NetOran { get; set; } = 0;
            public Func<int, bool> KazanmaKriteri { get; set; } = _ => false;

            public string PKesir() => $"{PN}/{PD}";
            public double POndalik() => (PD == 0) ? 0 : (double)PN / PD;
        }
    }
}