using System;

namespace cistyZuby;

public class hraciPlocha
{
    public int _sirka;
    public int _vyska;
    private int _rozsahPole;
    public List<int> listBloku = new List<int>();
    public string coChciVratit = "";
    
    public hraciPlocha(int sirka, int vyska)
    {
        _sirka = sirka;
        _vyska = vyska; 
        _rozsahPole = _sirka * _vyska;
        for(int i = 0; i < _rozsahPole; i++)
        {
            listBloku.Add(0);
        }
    }
    
    public string Prepis(List<Nepritel> listNepratel)
    {
        int jakaLajna =1;
        int zaklad =0;
        int opakovani =1;
        int pocetVRade =1;
        coChciVratit = "";
        int kolikatyNepritel =0;
        int nepritelBackup =0;
        for(int i =0; i <= listBloku.Count; i++)
        {
            if(pocetVRade == _sirka+1&&opakovani<= _vyska)
            {
                kolikatyNepritel =0+nepritelBackup;
                pocetVRade = 1;
                coChciVratit += "\n";
                i = zaklad;
                jakaLajna++;
            }
            if(jakaLajna ==6)
            {
                
                jakaLajna =1;
                opakovani++;
                zaklad+=_sirka;
                i = zaklad;
            }
            
            if(opakovani <= _vyska)
            {
                switch (listBloku[i])
               {
                case 1: 
                switch(jakaLajna)
                {
                case 1:
                 coChciVratit+= "    ,,,    ";
                 break;
                 case 2:
                  coChciVratit += "   (°_°)   ";
                 break;
                 case 3: 
                  coChciVratit += "  /[-^-]\\  ";
                 break;                 
                 case 4:
                  coChciVratit+= "  ' |_| '  ";
                 break;
                 case 5: 
                  coChciVratit+= "   // \\\\   ";
                 break;
                }
                break;
                case 2:
                switch (jakaLajna)
                {
                 case 1: coChciVratit+= " _________ ";
                 break;
                 case int c when c >= 2 && c <= 3: coChciVratit += "|         |";
                 break;
                 case 4:
                 while(listNepratel[kolikatyNepritel]==null)
                 {
                     kolikatyNepritel--;
                     nepritelBackup--;
                 }
                 if(listNepratel[kolikatyNepritel].ZivotySetGet < 10)
                 {
                     coChciVratit+= "|   "+listNepratel[kolikatyNepritel].ZivotySetGet+"/";
                 }
                 else
                 {
                     coChciVratit+= "|  "+listNepratel[kolikatyNepritel].ZivotySetGet+"/";
                 }
                 if(listNepratel[kolikatyNepritel].MaxZivotySetGet<10)
                 {
                     coChciVratit += listNepratel[kolikatyNepritel].MaxZivotySetGet+"   |";
                 }
                 else
                 {
                    coChciVratit += listNepratel[kolikatyNepritel].MaxZivotySetGet+"  |";
                 } 
                 break;
                 case 5: coChciVratit+= "|_________|";
                 nepritelBackup = kolikatyNepritel+1;
                 break;
                }
                kolikatyNepritel++;
                break;
                case 3:
                switch (jakaLajna)
                {
                 case 1: coChciVratit+= " _________ ";
                 break;
                 case 2: coChciVratit+="|  \\   /  |";
                 break;
                 case 3: coChciVratit+= "|    X    |";
                 break;
                 case 4: coChciVratit+="|  /   \\  |";
                 break;
                 case 5: coChciVratit+= "|_________|";
                 break;
                }
                break;
                case 0: coChciVratit += "           ";
                 break;
                default: Console.Write("nefacha ti to");
                break;
               }
               pocetVRade++;
            }
            else
            {
              i++; 
            }
            
            
            
        }
        return coChciVratit;
    }
    
    public bool Choditelny(int indexBloku)
    {
        switch(indexBloku)
        {
         case 0:return true;
         break;
         case 3:return true;
         break;  
         default: return false; 
        }
        }
        
        public bool Utocitelny (int indexBloku)
        {
        switch(indexBloku)
        {
         case 2:return true;
         break;  
         default: return false; 
        }
    }
    
    public int HracJeVRade()
    {
     for(int i=0; i <(_vyska);i++)
     {
      for (int s =0; s <(_sirka);s++)
      {
        if(listBloku[_sirka*i+s] == 1)
        {
            return i;
        }
      }
     }
     return -1;   
    }
    
    public int NepritelJeVRade(int pozice)
    {
     for(int i=0; i <(_vyska);i++)
     {
      for (int s =0; s <(_sirka);s++)
      {
        if(listBloku[_sirka*i+s] == 2 && pozice == _sirka*i+s)
        {
            return i;
        }
      }
     }
     return -1;   
    }


  
}