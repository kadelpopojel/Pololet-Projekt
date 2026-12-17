namespace cistyZuby;

public class Hrac
{
    private string _jmeno;
    
    public string akceDebug ="";

    public Hrac(int pozice,string jmeno, int maxZivoty, int utok, int redukcePoskozeni, hraciPlocha h)
    {
        _pozice = pozice;
        _jmeno = jmeno;
        _maxZivoty = maxZivoty;
        _utok = utok;
        _redukcePoskozeni = redukcePoskozeni;
        _pohnutiZaKolo =1;
        _utokyZaKolo =1;
        h.listBloku[_pozice] = 1;
    }

    public string JmenoSetGet
    {
        get => _jmeno;
        set => _jmeno = value ?? throw new ArgumentNullException(nameof(value));
    }
    
    private int _pozice;

    public int PoziceSetGet
    {
        get => _pozice;
       
        set => _pozice = value;
    }

    private int _maxZivoty;

    public int MaxZivotySetGet
    {
        get => _maxZivoty;
       
        set => _maxZivoty = value;
    }
    
    private int _zivoty;

    public int ZivotySetGet
    {
        get => _zivoty;
       
        set => _zivoty = value;
    }

    private int _utok;

    public int UtokSetGet
    {
        get => _utok;
        set => _utok = value;
    }
    
    private int _pohnutiZaKolo;

    public int PohnutiZaKoloSetGet
    {
        get => _pohnutiZaKolo;
        set => _pohnutiZaKolo = value;
    }
    
    private int _utokyZaKolo;

    public int UtokyZaKoloSetGet
    {
        get => _utokyZaKolo;
        set => _utokyZaKolo = value;
    }

    private int _redukcePoskozeni;

    public int RedukcePoskozeniSetGet
    {
        get => _redukcePoskozeni;
        set => _redukcePoskozeni = value;
    }
    
    private bool _spatnyInput = false;

    public void PoskodHrace(int poskozeni)
    {
        _zivoty -= (poskozeni - _redukcePoskozeni);
    }

    public void Pohyb(hraciPlocha hraciPlocha,List<Nepritel> listNepratel)
    {
        int a=1;
        while(a<=_pohnutiZaKolo)
        {
            
            ConsoleKey input = Console.ReadKey(true).Key;
            _spatnyInput = false;
            switch (input)
            {
                case ConsoleKey.D:
                     if (_pozice < hraciPlocha.listBloku.Count && (_pozice + 1) % hraciPlocha._sirka != 0
                                                             && hraciPlocha.Choditelny(
                                                                 hraciPlocha.listBloku[_pozice + 1]))
                    {
                        _pozice++;
                        hraciPlocha.listBloku[_pozice] = 1;
                        hraciPlocha.listBloku[_pozice - 1] = 0;
                        akceDebug="utoceni";
                        a++;
                    }

                    break;
                case ConsoleKey.A:
                    if (_pozice <= hraciPlocha.listBloku.Count && (_pozice) % hraciPlocha._sirka != 0
                                                              && hraciPlocha.Choditelny(
                                                                  hraciPlocha.listBloku[_pozice - 1]))
                    {
                        _pozice--;
                        hraciPlocha.listBloku[_pozice] = 1;
                        hraciPlocha.listBloku[_pozice + 1] = 0;
                        akceDebug = "utoceni";
                        a++;
                    }

                    break;
                case ConsoleKey.S:
                {
                    if (_pozice + hraciPlocha._sirka! < hraciPlocha.listBloku.Count
                        && hraciPlocha.Choditelny(hraciPlocha.listBloku[_pozice + hraciPlocha._sirka]))
                    {
                       int i = _pozice;
                       hraciPlocha.listBloku[_pozice + hraciPlocha._sirka] = 1;
                       _pozice += hraciPlocha._sirka;
                       hraciPlocha.listBloku[i] = 0;
                       akceDebug = "utoceni";
                       a++;
                    }
                }
                    break;
                case ConsoleKey.W:
                {
                    if (_pozice - hraciPlocha._sirka! >= 0
                        && hraciPlocha.Choditelny(hraciPlocha.listBloku[_pozice - hraciPlocha._sirka]))
                    {
                        int i = _pozice;
                        hraciPlocha.listBloku[_pozice - hraciPlocha._sirka] = 1;
                        _pozice -= hraciPlocha._sirka;
                        hraciPlocha.listBloku[i] = 0;
                        akceDebug = "utoceni";
                        i++;
                    }
                }
                    break;
                case ConsoleKey.E:
                  a=Int32.MaxValue;
                  akceDebug = "utoceni";
                    break;   
                default:
                    _spatnyInput = true;
                    break;
            }

            Console.SetCursorPosition(0, 0);
            Console.Write(hraciPlocha.Prepis(listNepratel));
            Console.SetCursorPosition(0, hraciPlocha._vyska * 5);
            if(_spatnyInput)
            {
                Console.Write("\rSpatny input;" + " " + akceDebug+ "                    ");
            }
            else
            {
            Console.Write("\r" + _pozice +" " + akceDebug +"                 ");
            }
        }
    }
    
    public void Zautoc(hraciPlocha hraciPlocha, List<Nepritel> listNepratel)
    {
        int a=1;
        while(a<=_utokyZaKolo)
        {
            ConsoleKey input = Console.ReadKey(true).Key;
            _spatnyInput = false;
            switch (input)
            {
                case ConsoleKey.D:
                    if ((_pozice + 1) % hraciPlocha._sirka != 0 && hraciPlocha.Utocitelny(hraciPlocha.listBloku[_pozice + 1]))
                    {
                        foreach(Nepritel nepritel in listNepratel.ToList())
                        {
                         if(nepritel.PoziceSetGet == _pozice + 1)  
                         {
                         nepritel.DostanPoskozeni(_utok,hraciPlocha,listNepratel);
                         }
                        }
                        akceDebug = "pohyb";
                        a++;
                    }

                    break;
                case ConsoleKey.A:
                    if ((_pozice) % hraciPlocha._sirka != 0 && hraciPlocha.Utocitelny(hraciPlocha.listBloku[_pozice - 1]))
                    {
                        foreach(Nepritel nepritel in listNepratel.ToList())
                        {
                         if(nepritel.PoziceSetGet == _pozice - 1)  
                         {
                         nepritel.DostanPoskozeni(_utok,hraciPlocha,listNepratel);
                         }
                        }
                        akceDebug = "pohyb";
                        a++;
                    }

                    break;
                case ConsoleKey.S:
                {
                    if (_pozice + hraciPlocha._sirka!< hraciPlocha.listBloku.Count
                        && hraciPlocha.Utocitelny(hraciPlocha.listBloku[_pozice + hraciPlocha._sirka]))
                    {
                        foreach(Nepritel nepritel in listNepratel.ToList()) 
                        {
                         if(nepritel.PoziceSetGet == _pozice+hraciPlocha._sirka)  
                         {
                         nepritel.DostanPoskozeni(_utok,hraciPlocha,listNepratel);
                         }
                        }
                        akceDebug = "pohyb";
                        a++;
                    }
                }
                     break;
                case ConsoleKey.W:
                {
                    if (_pozice - hraciPlocha._sirka! >= 0
                        && hraciPlocha.Utocitelny(hraciPlocha.listBloku[_pozice - hraciPlocha._sirka]))
                    {
                        foreach(Nepritel nepritel in listNepratel.ToList())
                        {
                         if(nepritel.PoziceSetGet == _pozice-hraciPlocha._sirka)  
                         {
                         nepritel.DostanPoskozeni(_utok,hraciPlocha,listNepratel);
                         }
                        }
                        akceDebug = "pohyb";
                        a++;
                    }
                }
                    break;
                case ConsoleKey.E:
                  a=Int32.MaxValue;
                  akceDebug = "pohyb";
                    break;   
                default:
                    _spatnyInput = true;
                    break;
            }
            VypisDoKonzole(listNepratel,hraciPlocha);
        }
    }
    
    public void VypisDoKonzole(List<Nepritel> listNepratel, hraciPlocha hraciPlocha)
    {
        Console.SetCursorPosition(0, 0);
            Console.Write(hraciPlocha.Prepis(listNepratel));
            Console.SetCursorPosition(0, hraciPlocha._vyska * 5);
            if(_spatnyInput)
            {
                Console.Write("\rSpatny input;" + " " + akceDebug+ "                    ");
            }
            else
            {
            Console.Write("\r" + _pozice +" " + akceDebug +"                 ");
            }
    }
    
    
}
   