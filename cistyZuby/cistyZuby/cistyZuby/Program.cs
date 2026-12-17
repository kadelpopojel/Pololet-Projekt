using System;
using System.Drawing;

namespace cistyZuby;

class Program
{
    static void Main(string[] args)
    {
        hraciPlocha plocha = new hraciPlocha(5, 3);
        List<Nepritel>listNepratel=new List<Nepritel>();
        bool hraZkoncila = false;
        Console.Clear();
        Console.CursorVisible = false;
        Hrac hrac = new Hrac(8,"Martin",20,5,0,plocha);
        //nepritele musim pridavat vzestupne jinak nefunguji hp
        Nepritel n = new Nepritel(10,1,2,1,plocha);
        Nepritel h = new Nepritel(10,1,2,6,plocha);
        listNepratel.Add(n);
        listNepratel.Add(h);
        
        while(!hraZkoncila)
        {
            foreach(Nepritel nepritel in listNepratel)
            {
             nepritel.TelegrafniAkci(hrac, plocha);
            }
            hrac.VypisDoKonzole(listNepratel,plocha);
            hrac.Pohyb(plocha,listNepratel);
            hrac.Zautoc(plocha,listNepratel);
            foreach(Nepritel nepritel in listNepratel)
            { 
             nepritel.UdelejAkci(hrac, plocha);
            }
        }


    }
}