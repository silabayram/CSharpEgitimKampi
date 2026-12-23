using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeriTipleriandDönüşümler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region DoubleDeğişkenler


            //Console.WriteLine("--------- Fiyat Listesi -----------");
            //Console.WriteLine();
            //double elma, portakal, cilek, muz, armut, domates, patates;

            //elma = 2.34;
            //portakal = 5.57;
            //cilek = 78;
            //muz = 45.56;
            //armut = 65;
            //domates = 13.45;
            //patates = 98;


            //Console.WriteLine("**** Elma Birim Fiyatı :" + elma + "tl" );
            //Console.WriteLine("**** Portakal Birim Fiyatı :" + portakal + "tl");
            //Console.WriteLine("**** Çilek Birim Fiyatı :" + cilek + "tl") ;
            //Console.WriteLine("**** Muz Birim Fiyatı :" + muz + "tl");
            //Console.WriteLine("**** Armut Birim Fiyatı :" + armut + "tl");
            //Console.WriteLine("**** Domates Birim Fiyatı :" + domates + "tl");
            //Console.WriteLine("**** Patates Birim Fiyatı :" + patates + "tl");

            //Console.WriteLine("----------------------------------------");
            //Console.WriteLine();
            //double elmaGram , portakalGram , cilekGram , muzGram , armutGram , domatesGram , patatesGram ;
            //elmaGram = 1.345;
            //portakalGram = 4.500;
            //cilekGram = 1.200;
            //muzGram = 3.000;
            //armutGram = 6.800;
            //domatesGram = 2.345;
            //patatesGram = 8 ;

            //double elmaToplam = (elmaGram * elma);
            //Console.WriteLine("elmanın toplam fiyatı :" + elmaToplam + "tl");
            //double portakalToplam = (portakalGram * portakal);
            //Console.WriteLine("portakalının toplam fiyatı :" + portakalToplam + "tl");
            //double cilekToplam = (cilekGram *cilek );
            //Console.WriteLine("çilek toplam fiyatı :" + cilekToplam + "tl");
            //double muzToplam = (muzGram *muz );
            //Console.WriteLine("muzın toplam fiyatı :" + muzToplam + "tl");
            //double armutToplam = (armutGram * armut );
            //Console.WriteLine("armutunın toplam fiyatı :" + armutToplam + "tl");
            //double domatesToplam = (domatesGram *domates );
            //Console.WriteLine("domates toplam fiyatı :" + domatesToplam + "tl");
            //double patatesToplam = (patatesGram *patates  );
            //Console.WriteLine("patatesın toplam fiyatı :" + patatesToplam + "tl");
            //Console.WriteLine();

            //double toplam = (elmaToplam + portakalToplam + cilekToplam + muzToplam + armutToplam + domatesToplam + patatesToplam);

            //Console.WriteLine("Toplam Tutar : " + toplam + "tl ");



            //Console.ReadLine();





            #endregion

            #region Char Değişkenler

            //char symbol;
            //symbol = 'm';
            //Console.WriteLine(symbol);


            //char deger;
            //deger = 'k';
            //Console.WriteLine( deger);
            //Console.ReadLine(); 
            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler
            //Console.WriteLine("------CSharp havayolları yolcu bilgisi -------");
            //Console.WriteLine();
            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;

            //Console.Write("yolcu adı : ");
            //passengerName = Console.ReadLine();

            //Console.Write("yolcu soyadı : ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("ilçe bilgisi : ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("sehır bılgısı :");
            //passengerCity = Console.ReadLine();

            //Console.Write("yas bılgısı : ");  
            //passengerAge = Console.ReadLine();

            //Console.Write("yolcu tc kımlık no : ");
            //    passengerIdentityNumber  = Console.ReadLine();
            //Console.WriteLine();


            //Console.WriteLine("--------------------------------");

            //Console.Write("yolcu : " + passengerName+ " "+ passengerSurname + passengerDistrict+ "" + passengerCity+ ""+  passengerAge +"" + passengerIdentityNumber );





            #endregion

            #region Klavyeden Tamsayı Girişleri (İnt Değişkeni)


            //int shoePrice, computerPrice, tvPrice, chairPrice;
            //shoePrice = 1000;
            //computerPrice = 20000;
            //tvPrice = 12000;
            //chairPrice =5000;

            //Console.WriteLine();

            //int shoeSay, computerSay, tvSay, chairSay;
            //Console.Write("lütfen aldıgınız ayakkabı sayısını gırınız : " );
            //shoeSay = Convert.ToInt32(Console.ReadLine()); // burda int.Parse degerını de gırebılırdık
            //                                               // convert.Toİnt32 yerıne aynı seyler hemen
            //                                               // hemen asırı bısey fark ettırmıyor 

            //Console.Write("lutfen aldıgın bilgisayar sayısını gır : ");
            //computerSay = int.Parse(Console.ReadLine());

            //Console.Write("lutfen aldıgın sandalye sayısını gır : "  );
            //chairSay = int.Parse(Console.ReadLine());

            //Console.Write("lütfen aldıgın tv sayısını gır : ");
            //tvSay = int.Parse(Console.ReadLine());

            //int toplamTutar;
            //toplamTutar = (shoePrice * shoeSay + computerSay * computerPrice + chairPrice * chairSay + tvSay * tvPrice);
            //Console.WriteLine();

            //Console.WriteLine("Ödenecek toplam tutar : " + toplamTutar + ""+ "tl" );





            //Console.ReadLine();

            #endregion


            #region Klavyeden Ondalıklı Sayı İşlemleri 

            //int exam1, exam2, exam3;
            //double result;

            //Console.Write("Lütfen bırıncı sınav notunu gırınız : "  );
            //exam1 =Convert.ToInt32( Console.ReadLine() );

            //Console.Write("Lütfen ikinci sınav notunu gırınız :");
            //exam2 =Convert.ToInt32(Console.ReadLine());

            //Console.Write("Lütfen üçüncü sınav notunu gırınız :");
            //exam3 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine();


            //result = ((exam1 + exam2 + exam3) / 3);
            //Console.WriteLine("ortalama sınav sonucu : " + result );




            #endregion

            #region Klavyeden Karekter Girişleri 


           //  Console.Write("lütfen cinsiyet seçiniz : ");
           //string  gender = Convert.ToString(Console.ReadLine());

           // Console.WriteLine("seçtiğiniz cinsiyet : " + gender );
           // Console.ReadLine();
            // bu kodu bu sekılde yaxabılıırız cınsııyetı sadece e k gıbı de
            // yazabılırızı bunun icin char degıskenı tanımlıyoruz örnegın :

            //char gender;
            //Console.Write("lutfen cınsıyet secınız : ");
            //gender = char.Parse (Console.ReadLine());
            //Console.WriteLine("sectıgınız cınsıyet : "+ gender );


            #endregion 



        }
    }
}
