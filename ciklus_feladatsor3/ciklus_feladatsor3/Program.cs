using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ciklus_feladatsor3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> szamok = new List<int>();
            Random rnd = new Random();
            for (int i = 0; i < 50; i++)
            {
                szamok.Add(rnd.Next(1, 101));
            }
            foreach (var item in szamok)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine(" ");
            Console.WriteLine("---------------------------------------");
            int osszeg = 0;
            foreach (var item in szamok)
            {
                osszeg += item;
            }
            Console.WriteLine("A számok összege: " + osszeg);
            Console.WriteLine("----------------------------------------");
            double atlag = osszeg / szamok.Count;
            Console.WriteLine("A számok átlaga: " + atlag);
            Console.WriteLine("----------------------------------------");
            int min = szamok[0];
            int max = szamok[0];
            foreach (var item in szamok)
            {
                if (item < min)
                {
                    min = item;
                }
                if (item > max)
                {
                    max = item;
                }
            }
            Console.WriteLine("A legkisebb szám: " + min);
            Console.WriteLine("A legnagyobb szám: " + max);
            Console.WriteLine("----------------------------------------");
            //vizsgáld meg hogy van-e 5-nél kisebb szám a listában
            bool vanKisebb = false;
            foreach (var item in szamok)
            {
                if (item < 5)
                {
                    vanKisebb = true;
                    break;
                }
            }
            if (vanKisebb)
            {
                Console.WriteLine("Van 5-nél kisebb szám a listában.");
            }
            else
            {
                Console.WriteLine("Nincs 5-nél kisebb szám a listában.");
            }
            Console.WriteLine("----------------------------------------");
            //számold meg hogy hány 90-nél nagyobb szám van a listában és írd ki őket
            int db = 0;
            Console.Write("A 90-nél nagyobb számok: ");
            foreach (var item in szamok)
            {
                if (item > 90)
                {
                    db++;
                    Console.Write(item + " ");
                }
            }



        }
    }
}
