using System;
using System.ComponentModel;

namespace cistyZuby;

public class Nepritel
{
    public int _cisloPohybu=1;
    private int _maxZivoty;
    
    public int MaxZivotySetGet
    {
        get => _maxZivoty;
        set => _maxZivoty = value;
    }
    
    private int _pohybZaKolo;
    
    public int PohybZaKoloSetGet
    {
        get => _pohybZaKolo;
        set => _pohybZaKolo = value;
    }
    
    private int _zivoty;
    
    public int ZivotySetGet
    {
        get => _zivoty;
        set => _zivoty = value;
    }
    
    private int _indexProKresleni;
    
    public int IndexProKresleniSetGet
    {
        get => _indexProKresleni;
        set => _indexProKresleni = value;
    }
    
    private int _pozice;

    public int PoziceSetGet
    {
        get => _pozice;
        set => _pozice = value;
    } 

    public Nepritel(int maxZivoty,int pohybZaKolo, int indexProKresleni, int pozice,hraciPlocha h)
    {
        _maxZivoty = maxZivoty;
        _zivoty = maxZivoty;
        _pohybZaKolo = pohybZaKolo;
        _indexProKresleni = indexProKresleni;
        _pozice = pozice;
        h.listBloku[_pozice] = _indexProKresleni;
    }

    public void DostanPoskozeni(int poskozeni, hraciPlocha h, List<Nepritel>listNepratel)
    {
        int jakyOdstranit=-1;
        _zivoty -= poskozeni;
        if (_zivoty <= 0)
        {
            h.listBloku[_pozice] = 0;
            foreach (Nepritel n in listNepratel.ToList())
            {
                if(n.ZivotySetGet<=0)
                {
                    jakyOdstranit = listNepratel.IndexOf(n);
                    
                }
            }
            listNepratel.Remove(listNepratel[jakyOdstranit]);
        }
    }

    public void TelegrafniAkci(Hrac hrac, hraciPlocha h)
    {
     if(!HracJeBlizko(hrac,h))
     {
         int i =0;
       while (i<_cisloPohybu)
       {
         switch(h.HracJeVRade())
         {
          case int s when s > h.NepritelJeVRade(_pozice) && h.listBloku[_pozice+h._sirka]==0:
          h.listBloku[_pozice+h._sirka] =3;
          _cisloPohybu = _pozice+h._sirka;
          break;
          case int s when s < h.NepritelJeVRade(_pozice) && h.listBloku[_pozice-h._sirka]==0:
          h.listBloku[_pozice-h._sirka] =3;
          _cisloPohybu = _pozice-h._sirka;
          break;
          case int s when s == h.NepritelJeVRade(_pozice) && h.listBloku[_pozice+1]==0&& s< _pozice&& _pozice+1%h._sirka!=0:
          h.listBloku[_pozice+1] =3;
          _cisloPohybu = _pozice+1;
          break;
          case int s when s == h.NepritelJeVRade(_pozice) && h.listBloku[_pozice-1]==0 && s> _pozice&& _pozice% h._sirka!=0:
          h.listBloku[_pozice-1] =3;
          _cisloPohybu = _pozice-1;
          break;
          default:
          break;
         }
         i++;
       }
       
     }   
    }
    public void UdelejAkci(Hrac hrac, hraciPlocha h)
    {
        int umisteni=0;
        int s=-1;
       
        foreach (int i in h.listBloku)
        {
            if(i ==3&& umisteni == _cisloPohybu)
            {
                s = umisteni;
            }
            else
            {
            umisteni++;
            }
        }
        if(s!=-1)
        {
         h.listBloku[s] = _indexProKresleni;
         h.listBloku[_pozice] = 0;
         _pozice = s;
        }
            
    }
    
    public bool HracJeBlizko(Hrac hrac, hraciPlocha h)
    {
        switch(hrac.PoziceSetGet)
        {
            case int s when s==_pozice+1:
            return true;
            break;
            case int s when s==_pozice-1:
            return true;
            break;
            case int s when s==_pozice+h._sirka:
            return true;
            break;
            case int s when s==_pozice-h._sirka:
            return true;
            break;
            default:
            return false;
            break;
        }
    }
}