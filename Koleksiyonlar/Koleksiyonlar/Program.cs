using System;
using System.Collections; // ArrayList, Hashtable, Queue, Stack, SortedList için bu kütüphane gereklidir.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Her bir koleksiyon örneğini sırayla çalıştırıyoruz.
            ArrayListExample.Run();
            HashtableExample.Run();
            QueueExample.Run();
            StackExample.Run();
            SortedListExample.Run();

            Console.WriteLine("\nTüm örnekler tamamlandı. Çıkmak için bir tuşa basın.");
            Console.ReadKey();
        }
    }

    // --- Örnek Sınıflar ---
    // Her bir koleksiyonun kendi mantığını ve kodlarını ayrı bir class içinde tuttuk.

    #region 1. ArrayList Örneği
    public class ArrayListExample //Düz dizilerdir
    {
        public static void Run()
        {
            Console.WriteLine("--- ArrayList Detaylı Örneği ---");

            // 1. Oluşturma
            System.Collections.ArrayList myArrayList = new System.Collections.ArrayList();
            Console.WriteLine("Boş bir ArrayList oluşturuldu.");

            // 2. Eleman Ekleme (farklı türlerde)
            myArrayList.Add("Elma");        // string
            myArrayList.Add(100);           // int
            myArrayList.Add(true);          // bool
            Console.WriteLine("\nArrayList'e 3 farklı türde eleman eklendi.");

            // Bir koleksiyonu toplu ekleme
            string[] renkler = { "Kırmızı", "Yeşil", "Mavi" };
            myArrayList.AddRange(renkler);
            Console.WriteLine("ArrayList'e bir dizi (renkler) toplu olarak eklendi.");

            PrintArrayList("Ekleme sonrası liste", myArrayList);

            // 3. Elemanlara Erişim
            Console.WriteLine("\n--- Elemanlara Erişim ---");
            string ilkEleman = (string)myArrayList[0];
            int ikinciEleman = (int)myArrayList[1];
            Console.WriteLine($"0. indisteki eleman: {ilkEleman}");
            Console.WriteLine($"1. indisteki eleman: {ikinciEleman}");

            // 4. Eleman Silme
            Console.WriteLine("\n--- Eleman Silme ---");
            myArrayList.Remove(100);
            Console.WriteLine("'100' değeri listeden silindi.");

            myArrayList.RemoveAt(2); // true değerinden sonra gelen "Kırmızı" elemanını siler
            Console.WriteLine("2. indisteki eleman silindi.");

            PrintArrayList("Silme sonrası liste", myArrayList);

            // 5. Diğer Yararlı Metotlar
            Console.WriteLine("\n--- Diğer Metotlar ---");
            Console.WriteLine($"Listedeki eleman sayısı: {myArrayList.Count}");
            bool iceriyorMu = myArrayList.Contains("Yeşil");
            Console.WriteLine($"Liste 'Yeşil' değerini içeriyor mu? : {iceriyorMu}");

            myArrayList.Clear();
            Console.WriteLine("Liste temizlendi.");
            Console.WriteLine($"Temizlendikten sonra eleman sayısı: {myArrayList.Count}");
            Console.WriteLine("---------------------------------\n");
        }

        private static void PrintArrayList(string message, System.Collections.ArrayList list)
        {
            Console.WriteLine(message);
            foreach (var item in list)
            {
                Console.Write(item + " | ");
            }
            Console.WriteLine("\n");
        }
    }
    #endregion

    #region 2. Hashtable Örneği 
    public class HashtableExample //Özgür ikili koleksiyon
    {
        public static void Run()
        {
            Console.WriteLine("--- Hashtable Detaylı Örneği ---");

            // 1. Oluşturma
            Hashtable ogrenciNotlari = new Hashtable();
            Console.WriteLine("Boş bir Hashtable oluşturuldu.");

            // 2. Eleman Ekleme (Anahtar-Değer)
            ogrenciNotlari.Add(101, 85);       // Anahtar: int, Değer: int
            ogrenciNotlari.Add("102", 92);      // Anahtar: string, Değer: int
            ogrenciNotlari.Add("Ahmet", 77.5);  // Anahtar: string, Değer: double
            Console.WriteLine("\nHashtable'a 3 eleman eklendi.");
            PrintHashtable("Ekleme sonrası Hashtable", ogrenciNotlari);

            // 3. Değere Erişim (Anahtar ile)
            Console.WriteLine("\n--- Değere Erişim ---");
            int not1 = (int)ogrenciNotlari[101];
            Console.WriteLine($"101 numaralı öğrencinin notu: {not1}");

            // 4. Anahtar ve Değer Kontrolü / Silme
            Console.WriteLine("\n--- Kontrol ve Silme ---");
            if (ogrenciNotlari.ContainsKey("102"))
            {
                Console.WriteLine("'102' anahtarı bulundu, bu anahtara sahip eleman siliniyor.");
                ogrenciNotlari.Remove("102");
            }
            PrintHashtable("Silme sonrası Hashtable", ogrenciNotlari);

            // 5. Diğer Yararlı Metotlar
            Console.WriteLine("\n--- Diğer Metotlar ---");
            Console.WriteLine($"Kalan eleman sayısı: {ogrenciNotlari.Count}");

            Console.WriteLine("\nSadece Anahtarlar:");
            foreach (var key in ogrenciNotlari.Keys)
            {
                Console.WriteLine(key);
            }

            ogrenciNotlari.Clear();
            Console.WriteLine("\nHashtable temizlendi.");
            Console.WriteLine("---------------------------------\n");
        }

        private static void PrintHashtable(string message, Hashtable ht)
        {
            Console.WriteLine(message);
            foreach (DictionaryEntry entry in ht)
            {
                Console.WriteLine($"Anahtar: {entry.Key}, Değer: {entry.Value}");
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region 3. Queue Örneği
    public class QueueExample //Baştan ekle baştan çıkar
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("--- Queue (Kuyruk) Detaylı Örneği ---");

            // 1. Oluşturma
            Queue marketSirasi = new Queue();
            Console.WriteLine("Boş bir kuyruk (Queue) oluşturuldu.");

            // 2. Eleman Ekleme (Enqueue)
            marketSirasi.Enqueue("Ali");
            marketSirasi.Enqueue("Ayşe");
            marketSirasi.Enqueue("Mehmet");
            Console.WriteLine("\nKuyruğa 3 kişi eklendi (Ali, Ayşe, Mehmet).");
            PrintQueue("Kuyruğun şu anki durumu", marketSirasi);

            // 3. Sıradaki Elemana Bakma (Peek) - Silmeden!
            Console.WriteLine("\n--- Sıradaki Elemana Bakma ---");
            object siradakiKisi = marketSirasi.Peek();
            Console.WriteLine($"Sırada ilk bekleyen kişi (silinmedi): {siradakiKisi}");
            Console.WriteLine($"Peek sonrası eleman sayısı: {marketSirasi.Count}");

            // 4. Eleman Çıkarma (Dequeue)
            Console.WriteLine("\n--- Elemanları İşleme (Sırayla) ---");
            while (marketSirasi.Count > 0)
            {
                object islemYapilanKisi = marketSirasi.Dequeue();
                Console.WriteLine($"{islemYapilanKisi} kasadan geçti. Kuyruktan çıkarıldı.");
                PrintQueue("Kalanlar", marketSirasi);
            }

            Console.WriteLine("\nKuyrukta kimse kalmadı.");
            Console.WriteLine($"Son eleman sayısı: {marketSirasi.Count}");
            Console.WriteLine("---------------------------------\n");
        }

        private static void PrintQueue(string message, Queue q)
        {
            Console.Write(message + ": ");
            foreach (var item in q)
            {
                Console.Write(item + " <- ");
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region 4. Stack Örneği
    public class StackExample //yığındır, sondan ekle sondan çıkar
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("--- Stack (Yığın) Detaylı Örneği ---");

            // 1. Oluşturma
            Stack kitapYigini = new Stack();
            Console.WriteLine("Boş bir yığın (Stack) oluşturuldu.");

            // 2. Eleman Ekleme (Push)
            kitapYigini.Push("Kitap 1: C# Programlama");
            kitapYigini.Push("Kitap 2: Veri Yapıları");
            kitapYigini.Push("Kitap 3: Algoritmalar");
            Console.WriteLine("\nYığına 3 kitap üst üste eklendi.");
            PrintStack("Yığının şu anki durumu", kitapYigini);

            // 3. En Üstteki Elemana Bakma (Peek) - Silmeden!
            Console.WriteLine("\n--- En Üstteki Elemana Bakma ---");
            object enUsttekiKitap = kitapYigini.Peek();
            Console.WriteLine($"Yığının en üstündeki kitap (silinmedi): {enUsttekiKitap}");
            Console.WriteLine($"Peek sonrası eleman sayısı: {kitapYigini.Count}");

            // 4. Eleman Çıkarma (Pop)
            Console.WriteLine("\n--- Kitapları Yığından Alma (Sırayla) ---");
            while (kitapYigini.Count > 0)
            {
                object alinanKitap = kitapYigini.Pop();
                Console.WriteLine($"'{alinanKitap}' yığından alındı.");
                PrintStack("Kalanlar", kitapYigini);
            }

            Console.WriteLine("\nYığında kitap kalmadı.");
            Console.WriteLine($"Son eleman sayısı: {kitapYigini.Count}");
            Console.WriteLine("---------------------------------\n");
        }

        private static void PrintStack(string message, Stack s)
        {
            Console.Write(message + ": ");
            foreach (var item in s)
            {
                Console.Write(item + " | ");
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region 5. SortedList Örneği
    public class SortedListExample //Stack mantığı vardır 
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("--- SortedList Detaylı Örneği ---");

            // 1. Oluşturma
            SortedList sinavSonuclari = new SortedList();
            Console.WriteLine("Boş bir SortedList oluşturuldu.");

            // 2. Eleman Ekleme (Karışık Sırada)
            sinavSonuclari.Add(95, "Zeynep");
            sinavSonuclari.Add(72, "Mustafa");
            sinavSonuclari.Add(88, "Elif");
            Console.WriteLine("\nSortedList'e 3 öğrenci notu karışık sırada eklendi.");
            PrintSortedList("Ekleme sonrası SortedList (Otomatik Sıralı)", sinavSonuclari);

            // 3. Elemanlara Erişim
            Console.WriteLine("\n--- Elemanlara Erişim ---");
            string ogrenci = (string)sinavSonuclari[88];
            Console.WriteLine($"88 notunu alan öğrenci: {ogrenci}");

            string enDusukNotAlan = (string)sinavSonuclari.GetByIndex(0);
            object enDusukNot = sinavSonuclari.GetKey(0);
            Console.WriteLine($"En düşük notu ({enDusukNot}) alan öğrenci: {enDusukNotAlan}");

            // 4. Eleman Silme
            Console.WriteLine("\n--- Eleman Silme ---");
            sinavSonuclari.Remove(72); // Anahtarı 72 olan elemanı sil
            Console.WriteLine("Notu 72 olan öğrenci silindi.");
            PrintSortedList("Silme sonrası SortedList", sinavSonuclari);

            Console.WriteLine("---------------------------------\n");
        }

        private static void PrintSortedList(string message, SortedList sl)
        {
            Console.WriteLine(message);
            foreach (DictionaryEntry entry in sl)
            {
                Console.WriteLine($"Anahtar (Not): {entry.Key}, Değer (Öğrenci): {entry.Value}");
            }
            Console.WriteLine();
        }
    }
    #endregion
}