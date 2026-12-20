using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace personel_bilgi_ve_zam_sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PERSONEL BİLGİ SİSTEMİ VE MAAŞ ZAM SİSTEMİ 
            Console.WriteLine("adınız ve soyadınızı giriniz");
            string name = Console.ReadLine();
            Console.WriteLine("yaşınızı giriniz");
            bool result = int.TryParse(Console.ReadLine(), out int age);
            if (result == false)
            {
                Console.WriteLine("geçersiz işlem");
            }
            Console.WriteLine("maaşınızı yazınız");
            bool maas = double.TryParse(Console.ReadLine(), out double Maas);
            if (maas == false)
            {
                Console.WriteLine("geçersiz işlem");
            }
            // bool ile yazıldığını biliyorum ama kullanıcı evet hayır diye yazacağından bool değişkeni onu kabul etmeyecektir eveti true ya nasıl eşitleyeceğimi bilemedim
            Console.WriteLine(" Çalışıyor musunuz?(evet/hayır)");
            string answer = Console.ReadLine();
            if (answer.ToLower().Trim() == "evet")
            {
                answer = "çalışıyor";


            }
            else if (answer.ToLower().Trim() == "hayır")
            {
                answer = "çalışmıyor";
            }
            else
            {
                answer = "geçersiz işlem";
            }

            Console.WriteLine($"1-İsim Soyisim: {name} \n2-Yaş: {age}\n3-Maaş: {Maas}\n4-Çalışıyor mu?: {answer}");
            double puan = 0;
            if (Maas >= 40000)
            {
                puan = 0.3;
                double zam = Maas + (Maas * puan);
                Console.WriteLine($"puanınız 5 ve zamlı maaşınız:{zam}");
            }
            else if (Maas >= 30000)
            {
                puan = 0.2;
                double zam = Maas + (Maas * puan);
                Console.WriteLine($"puanınız 4 ve zamlı maaşınız:{zam}");


            }
            else if (Maas >= 20000)
            {
                puan = 0.1;
                double zam = Maas + (Maas * puan);
                Console.WriteLine($"puanınız 3 ve zamlı maaşınız:{zam}");


            }
            else
            {
                puan = 0;
                double zam = Maas + (Maas * puan);
                Console.WriteLine($" maalesef zam yok ,maaşınız{zam}");


            }
        }
    }
}
