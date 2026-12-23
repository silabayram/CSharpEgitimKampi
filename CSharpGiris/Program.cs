using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace CSharpGiris
{
    internal class Program
    {
        static void Main(string[] args)
        {
              #region YazdirmaKomutlari 
            Console.Write("hello world " );
              Console.WriteLine("selam" );

            Console.WriteLine("********  yemek kategorılerı *****");
            Console.WriteLine();
            Console.WriteLine("corbalar: ");
            Console.WriteLine("tatlıalr : ");
            Console.Write("ana menu  : ");
            Console.WriteLine ();
            Console.WriteLine("ıcecekler ");


            Console.ReadLine();
            #endregion
            
         
                      #region StringÖrnekleri
                       string customerName;
                       string customerSurname;
                       string customerPhone;
                       string customerEmail;
                       string district;
                       string city;

                       customerName = "Sıla";
                       customerSurname = "Bayram ";
                       customerPhone = "543672387694";
                       district = "Altıeylul ";
                       city = "Balıkesır";
                       customerEmail = "silabayram@gmaıl.com";

                       Console.WriteLine("****** ogrencı kartı *******");
                       Console.WriteLine();
                       Console.WriteLine("-----------------------");
                       Console.WriteLine("Öğrenci:"+ customerName + " " + customerSurname );
                       Console.WriteLine("Adres: " + city + " " +  district );
                       Console.WriteLine("iletişim: " + customerEmail + " - " + customerPhone );
                       Console.WriteLine("------------------------");
                       #endregion
         

            #region İnt Değişkenleri 
            int hamburgerFiyati = 400;
            int icecek = 250;
            int su = 15;
            int tatli = 450;
            int pizza = 350;
            int asliToplam = (hamburgerFiyati + icecek + tatli);
            int yarenToplam = (pizza + su);
            int toplam = (asliToplam + yarenToplam);
              

            Console.WriteLine(" ******** RESTORANT MENÜ FİYATLARİ ********");
            Console.WriteLine();
            Console.WriteLine("Aslının Yediklerinin Fiyatı : " +( hamburgerFiyati + icecek + tatli) + "tl");
            Console.WriteLine("yarenın yedıklerının fıyatı : " + ( pizza  + su ) + "tl"  );
            Console.WriteLine("toplam tutar : " + toplam );

            Console.WriteLine("*********************************************");
            #endregion
        }

    }
}
