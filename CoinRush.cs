using System;
using System.Collections.Generic;
using System.Linq;
using Jypeli;

namespace CoinRush;


/// @author Saad Mohsin & Jonne Virtanen
/// @version 06.12.2025
/// <summary>
/// CoinRush-peli, jossa pelaaja kerää kolikoita vältellen vihollisia.
/// Pelissä on kolme vaikeustasoa ja tavoitteena on kerätä tietty määrä kolikoita ennen ajan loppumista.
/// </summary>
public class CoinRush : PhysicsGame
{
    // Vakiot
    private const int KentanLeveys = 1920;
    private const int KentanKorkeus = 1080;
    const int ReunanPaksuus = 60;
    const int PelaajanLeveys = 50;
    const int PelaajanKorkeus = 65;
    const int VihollisenKoko = 100;
    const int KolikonKoko = 50;
    const int UiMarginaaliX = 150;
    const int UiMarginaaliY = 50;
    private const int RuohonMaara = 300;
    private const double RuohonMinKorkeus = 8;
    private const double RuohonMaxKorkeus = 20;
    private const double RuohonMinLeveys = 3;
    private const double RuohonMaxLeveys = 6;
    private const int PuidenMaara = 15;
    private const int TalojenMaara = 8;
    private const int KolikkojenAlkuMaara = 10;
    private const double VihollisenSeurantaIntervalli = 0.1;
    private const double EtaisyysTarkistusIntervalli = 0.05;
    private const double LiikePaivitysIntervalli = 0.005;
    private const int KeskiesteenKoko = 300;
    private const int MaxSijoitusYritykset = 50;
    private const int ReunanMarginaali = 100;
    private const double VihollisenEsteMarginaali = 30;
    private const double VihollisenSiirtoEtaisyys = 8;
    private const int VaroitusAika60S = 60;
    private const int VaroitusAika30S = 30;
    private const int VaroitusAika10S = 10;
    
    /// <summary>
    /// Pelaajan kuva
    /// </summary>
    private Image _jaakonKuva;
    
    /// <summary>
    /// Vihollisen kuva
    /// </summary>
    private Image _vihollisenKuva;
    
    /// <summary>
    /// Kolikon kuva
    /// </summary>
    private Image _kolikkokuva;


    /// <summary>
    /// Lista kaikista vihollisista pelissä
    /// </summary>
    private readonly List<PhysicsObject> _viholliset = new List<PhysicsObject>();
    
    /// <summary>
    /// Kerättyjen kolikoiden määrä
    /// </summary>
    private int _kolikotKeratty;
    
    /// <summary>
    /// Näyttää kerättyjen kolikoiden määrän
    /// </summary>
    private Label _kolikkoNaytto;
    
    /// <summary>
    /// Turvallinen etäisyys vihollisesta pelaajaan
    /// </summary>
    private const double _turvaEtaisyysVihollinen = 15;
    
    /// <summary>
    /// Turvallinen etäisyys esteestä pelaajaan
    /// </summary>
    private const double _turvaEtaisyysEste = 5;
    
    /// <summary>
    /// Vaikeustason värinen tausta-overlay
    /// </summary>
    private GameObject _vaikeustasoOverlay;


    /// <summary>
    /// Näyttää jäljellä olevan ajan
    /// </summary>
    private Label _aikaNaytto;
    
    /// <summary>
    /// Ajastin joka päivittää aikaa
    /// </summary>
    private Timer _aikaAjastin;
    

    /// <summary>
    /// Pelin vaikeustasojen enum
    /// </summary>
    private enum Vaikeustaso { Helppo, Normaali, Vaikea }
    
    /// <summary>
    /// Tällä hetkellä valittu vaikeustaso
    /// </summary>
    private Vaikeustaso _valittuVaikeustaso = Vaikeustaso.Helppo;
    
    /// <summary>
    /// Vihollisen nopeus valitulla vaikeustasolla
    /// </summary>
    private double _vihollisenNopeus;
    
    /// <summary>
    /// Pelaajan nopeus valitulla vaikeustasolla
    /// </summary>
    private double _pelaajanNopeus;
    
    /// <summary>
    /// Pelin kokonaisaika sekunteina
    /// </summary>
    private double _pelinAikaSekunteina;
    
    /// <summary>
    /// Kolikoiden määrä joka pitää kerätä voittaakseen
    /// </summary>
    private int _tarvittavatKolikot;
    
    /// <summary>
    /// Esteiden määrä kentällä
    /// </summary>
    private int _esteidenMaara;
    
    /// <summary>
    /// Viholliset määrä kentällä
    /// </summary>
    private int _vihollistenMaara;
    


    /// <summary>
    /// Luo uuden vektorin annetuilla koordinaateilla
    /// </summary>
    /// <param name="x">X-koordinaatti</param>
    /// <param name="y">Y-koordinaatti</param>
    /// <returns>Uusi Vector-olio</returns>
    private static Vector Vec(double x, double y) => new Vector(x, y);


    /// <summary>
    /// Alustaa vaikeustason mukaiset parametrit pelille
    /// </summary>
    private void AlustaVaikeustaso()
    {
        _vihollisenNopeus = LaskeVihollisenNopeus(_valittuVaikeustaso);
        _pelaajanNopeus = LaskePelaajanNopeus();
        _pelinAikaSekunteina = LaskePelinAika(_valittuVaikeustaso);
        _tarvittavatKolikot = LaskeKolikkojenMaara(_valittuVaikeustaso);
        _esteidenMaara = LaskeEsteidenMaara(_valittuVaikeustaso);
        _vihollistenMaara = LaskeVihollistenMaara(_valittuVaikeustaso);
        
        LisaaVaikeustasoOverlay(_valittuVaikeustaso);
    }


    /// <summary>
    /// Laskee vihollisen nopeuden vaikeustason perusteella
    /// </summary>
    /// <param name="vaikeustaso">Pelin vaikeustaso</param>
    /// <returns>Vihollisen nopeus</returns>
    private double LaskeVihollisenNopeus(Vaikeustaso vaikeustaso)
    {
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                return 175;
            case Vaikeustaso.Normaali:
                return 195;
            case Vaikeustaso.Vaikea:
                return 210;
            default:
                return 175;
        }
    }


    /// <summary>
    /// Laskee pelaajan nopeuden vaikeustason perusteella
    /// </summary>
    /// <returns>Pelaajan nopeus</returns>
    private double LaskePelaajanNopeus()
    {
        // Kaikilla vaikeustasoilla sama nopeus tällä hetkellä
        return 200;
    }


    /// <summary>
    /// Laskee pelin kokonaisajan vaikeustason perusteella
    /// </summary>
    /// <param name="vaikeustaso">Pelin vaikeustaso</param>
    /// <returns>Pelin aika sekunteina</returns>
    private double LaskePelinAika(Vaikeustaso vaikeustaso)
    {
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                return 300;
            case Vaikeustaso.Normaali:
                return 240;
            case Vaikeustaso.Vaikea:
                return 180;
            default:
                return 300;
        }
    }


    /// <summary>
    /// Laskee tarvittavien kolikoiden määrän vaikeustason perusteella
    /// </summary>
    /// <param name="vaikeustaso">Pelin vaikeustaso</param>
    /// <returns>Tarvittavien kolikoiden määrä</returns>
    private int LaskeKolikkojenMaara(Vaikeustaso vaikeustaso)
    {
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                return 20;
            case Vaikeustaso.Normaali:
                return 15;
            case Vaikeustaso.Vaikea:
                return 10;
            default:
                return 15;
        }
    }


    /// <summary>
    /// Laskee esteiden määrän vaikeustason perusteella
    /// </summary>
    /// <param name="vaikeustaso">Pelin vaikeustaso</param>
    /// <returns>Esteiden määrä</returns>
    private int LaskeEsteidenMaara(Vaikeustaso vaikeustaso)
    {
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                return 21;
            case Vaikeustaso.Normaali:
                return 30;
            case Vaikeustaso.Vaikea:
                return 40;
            default:
                return 21;
        }
    }


    /// <summary>
    /// Laskee vihollistenmäärän vaikeustason perusteella
    /// </summary>
    /// <param name="vaikeustaso">Pelin vaikeustaso</param>
    /// <returns>Vihollistenmäärä</returns>
    private int LaskeVihollistenMaara(Vaikeustaso vaikeustaso)
    {
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                return 1;
            case Vaikeustaso.Normaali:
                return 1;
            case Vaikeustaso.Vaikea:
                return 2;
            default:
                return 1;
        }
    }

    
    /// <summary>
    /// Luo mustan viisikulmion esteen kentän keskelle
    /// </summary>
    public void LuoKeskiEste()
    {
        PhysicsObject keskiEste = new PhysicsObject(KeskiesteenKoko, KeskiesteenKoko, Shape.Pentagon);
        keskiEste.Color = Color.Black;
        keskiEste.Position = Vector.Zero;
        keskiEste.Tag = "este";
        keskiEste.MakeStatic();
        Add(keskiEste);
    }


    /// <summary>
    /// Luo satunnaisen kokoisen ja sijainnin saavan puun
    /// </summary>
    public void LuoPuu()
    {
        double koko = RandomGen.NextDouble(50, 80);
        int yritykset = 0;
        double minEtaisyys = koko / 2;
        Vector sijainti = AnnaSatunnainenSijainti(minEtaisyys, new[] { "este", "talo", "puu", "kolikko" });
        
        
        GameObject puunRunko = new GameObject(koko * 0.3, koko * 0.8, Shape.Rectangle);
        puunRunko.Color = Color.Brown;
        puunRunko.Position = sijainti + new Vector(0, -koko * 0.2);
        puunRunko.Tag = "puu";
        Add(puunRunko);

        
        GameObject puunKruunu = new GameObject(koko, koko, Shape.Circle);
        puunKruunu.Color = Color.Green;
        puunKruunu.Position = sijainti + new Vector(0, koko * 0.3);
        puunKruunu.Tag = "puu";
        Add(puunKruunu);
    }


    /// <summary>
    /// Luo satunnaisen kokoisen ja sijainnin saavan talon ikkunoilla ja ovella
    /// </summary>
    public void LuoTalo()
    {
        double koko = RandomGen.NextDouble(40, 60);
        int yritykset = 0;
        double minEtaisyys = koko;
        Vector sijainti = AnnaSatunnainenSijainti(minEtaisyys, new[] { "este", "talo", "puu", "kolikko" });
       

        GameObject talonRunko = new GameObject(koko, koko * 0.6, Shape.Rectangle);
        talonRunko.Color = Color.Brown;
        talonRunko.Position = sijainti;
        talonRunko.Tag = "talo";
        Add(talonRunko);

        GameObject talonKatto = new GameObject(koko * 1.2, koko * 0.3, Shape.Triangle);
        talonKatto.Color = Color.Red;
        talonKatto.Position = sijainti + new Vector(0, koko * 0.45);
        talonKatto.Tag = "talo";
        Add(talonKatto);

        GameObject ikkuna1 = new GameObject(koko * 0.2, koko * 0.2, Shape.Rectangle);
        ikkuna1.Color = Color.LightBlue;
        ikkuna1.Position = sijainti + new Vector(-koko * 0.3, 0);
        ikkuna1.Tag = "talo";
        Add(ikkuna1);

        GameObject ikkuna2 = new GameObject(koko * 0.2, koko * 0.2, Shape.Rectangle);
        ikkuna2.Color = Color.LightBlue;
        ikkuna2.Position = sijainti + new Vector(koko * 0.3, 0);
        ikkuna2.Tag = "talo";
        Add(ikkuna2);

        GameObject ovi = new GameObject(koko * 0.15, koko * 0.3, Shape.Rectangle);
        ovi.Color = Color.DarkBrown;
        ovi.Position = sijainti + new Vector(0, -koko * 0.15);
        ovi.Tag = "talo";
        Add(ovi);
    }


    /// <summary>
    /// Luo satunnaiseen sijaintiin mustan kolmiomaisen esteen. 
    /// </summary>
    public void TeeEsteita()
    {
        int yritykset = 0;
        const int esteenLeveys = 40;
        const int esteenKorkeus = 50;
        const int minEtaisyys = 200;
        Vector sijainti = AnnaSatunnainenSijainti(minEtaisyys, new[] { "este", "talo", "puu", "kolikko" });
        

        PhysicsObject este1 = new PhysicsObject(esteenLeveys, esteenKorkeus, Shape.Triangle);
        este1.Color = Color.Black;
        este1.Position = Vector.Zero + sijainti;
        este1.Tag = "este";
        este1.MakeStatic();
        Add(este1);
    }


    /// <summary>
    /// Luo kultaisen kolikon satunnaiseen turvalliseen sijaintiin
    /// </summary>
    public void LuoKolikkoParannettu()
    {
        const double kolikonMinEtaisyys = 30;
        const int kolikonSijaintiMarginaali = 70;
        Vector sijainti;
        int yritykset = 0;

        do
        {
            double x = RandomGen.NextDouble(Level.Left + kolikonSijaintiMarginaali, Level.Right - kolikonSijaintiMarginaali);
            double y = RandomGen.NextDouble(Level.Bottom + kolikonSijaintiMarginaali, Level.Top - kolikonSijaintiMarginaali);
            sijainti = Vec(x, y);
            yritykset++;
        }
        while (!OnkoTurvallinenSijainti(sijainti, kolikonMinEtaisyys, new[] { "talo", "puu", "kolikko", "este" }) && yritykset < MaxSijoitusYritykset);

        PhysicsObject kolikko = new PhysicsObject(KolikonKoko, KolikonKoko, Shape.Circle);
        kolikko.Color = Color.Gold;
        kolikko.Position = sijainti;
        kolikko.Tag = "kolikko";
        kolikko.Image = _kolikkokuva;
        kolikko.IgnoresCollisionResponse = true;
        Add(kolikko);
    }


    /// <summary>
    /// Luo vihreän ruohon taustan ja ruohonkorsia ympäri kenttää
    /// </summary>
    public void LuoRuoho()
    {
        Level.BackgroundColor = Color.LightGreen;
        
        for (int i = 0; i < RuohonMaara; i++)
        {
            double korkeus = RandomGen.NextDouble(RuohonMinKorkeus, RuohonMaxKorkeus);
            double leveys = RandomGen.NextDouble(RuohonMinLeveys, RuohonMaxLeveys);
            
            GameObject ruohonkorsi = new GameObject(leveys, korkeus, Shape.Rectangle);
            
            Color[] vihreatSavyt = {
                new Color(60, 180, 60, 180),
                new Color(80, 200, 80, 200),
                new Color(100, 220, 100, 220),
                new Color(70, 190, 70, 190),
                new Color(90, 210, 90, 210)
            };
            
            ruohonkorsi.Color = RandomGen.SelectOne(vihreatSavyt);
            
            ruohonkorsi.Position = new Vector(
                RandomGen.NextDouble(Level.Left, Level.Right),
                RandomGen.NextDouble(Level.Bottom, Level.Top)
            );
            
            ruohonkorsi.Angle = Angle.FromRadians(RandomGen.NextDouble(-0.5, 0.5));
            
            ruohonkorsi.Tag = "ruohonkorsi";
            Add(ruohonkorsi);
        }
    }

    
    /// <summary>
    /// Palauttaa satunnaisen sijainnin kentän reunalta
    /// </summary>
    /// <returns>Satunnainen Vector-sijainti kentän reunalta</returns>
    public Vector SatunnainenSijaintiReunalta()
    {
        const int reunojenMaara = 4;
        int reuna = RandomGen.NextInt(0, reunojenMaara);
        double x, y;

        switch (reuna)
        {
            case 0:
                x = Level.Left + ReunanMarginaali;
                y = RandomGen.NextDouble(Level.Bottom + ReunanMarginaali, Level.Top - ReunanMarginaali);
                break;
            case 1:
                x = Level.Right - ReunanMarginaali;
                y = RandomGen.NextDouble(Level.Bottom + ReunanMarginaali, Level.Top - ReunanMarginaali);
                break;
            case 2:
                x = RandomGen.NextDouble(Level.Left + ReunanMarginaali, Level.Right - ReunanMarginaali);
                y = Level.Top - ReunanMarginaali;
                break;
            default:
                x = RandomGen.NextDouble(Level.Left + ReunanMarginaali, Level.Right - ReunanMarginaali);
                y = Level.Bottom + ReunanMarginaali;
                break;
        }

        return Vec(x, y);
    }


    /// <summary>
    /// Palauttaa satunnaisen turvallisen sijainnin joka on kaukana vihollisista
    /// </summary>
    /// <returns>Turvallinen Vector-sijainti</returns>
    public Vector SatunnainenTurvallinenSijainti()
    {
        Vector sijainti;
        int yritykset = 0;
        const int maxYritykset = 10;
        const int turvaEtaisyys = 300;

        do
        {
            sijainti = SatunnainenSijaintiReunalta();
            yritykset++;

            double etaisyysViholliseen = Vector.Distance(sijainti, Vec(Level.Left + ReunanMarginaali, Level.Bottom + ReunanMarginaali));

            if (etaisyysViholliseen > turvaEtaisyys || yritykset > maxYritykset) break;

        } while (true);

        return sijainti;
    }

    
    /// <summary>
    /// Tarkistaa onko annettu sijainti turvallisen etäisyyden päässä muista objekteista
    /// </summary>
    /// <param name="sijainti">Tarkistettava sijainti</param>
    /// <param name="minEtaisyys">Vaadittu minimietäisyys</param>
    /// <param name="tagit">Lista tageista joista etäisyys tarkistetaan</param>
    /// <returns>True jos sijainti on turvallinen, muuten false</returns>
    private bool OnkoTurvallinenSijainti(Vector sijainti, double minEtaisyys, string[] tagit)
    {
        foreach (IGameObject objekti in GetAllObjects())
        {
            if (objekti.IsDestroyed) continue;

            string tag = objekti.Tag != null ? objekti.Tag.ToString() : "";
            if (tagit.Contains(tag))
            {
                double objRadius = 0;
                if (objekti is PhysicsObject po)
                    objRadius = Math.Max(po.Width, po.Height) / 2;
                else if (objekti is GameObject go)
                    objRadius = Math.Max(go.Width, go.Height) / 2;

                double dist = Vector.Distance(sijainti, objekti.Position);
                if (dist < minEtaisyys / 2 + objRadius)
                    return false;
            }
        }
        return true;
    }

    
    /// <summary>
    /// Luo vihollisen annettuun sijaintiin
    /// </summary>
    /// <param name="sijainti">Vihollisen aloitussijainti</param>
    public void LuoVihollinen(Vector sijainti)
    {
        PhysicsObject uusiVihollinen = new PhysicsObject(VihollisenKoko, VihollisenKoko, Shape.Rectangle);
        uusiVihollinen.Color = Color.Gray;
        uusiVihollinen.Image = _vihollisenKuva;
        uusiVihollinen.IgnoresGravity = true;
        uusiVihollinen.IgnoresCollisionResponse = true;
        uusiVihollinen.Tag = "vihollinen";
        uusiVihollinen.Position = sijainti;
        Add(uusiVihollinen);
        _viholliset.Add(uusiVihollinen);
    }


    /// <summary>
    /// Saa viholliset seuraamaan pelaajaa ja väistelemään esteitä
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    private void SeuraaJaakkoa(PhysicsObject jaakko)
    {
        if (jaakko.IsDestroyed) return;
        
        foreach (PhysicsObject vihollinen in _viholliset)
        {
            if (vihollinen.IsDestroyed) continue;

            Vector suunta = jaakko.Position - vihollinen.Position;

            PhysicsObject lahinEste = null;
            double etaisyys = double.MaxValue;

            foreach (IGameObject obj in GetAllObjects())
            {
                if (obj is PhysicsObject physObj && physObj.Tag != null && physObj.Tag.ToString() == "este" && !physObj.IsDestroyed)
                {
                    double obstacleRadius = Math.Max(physObj.Width, physObj.Height) / 2;
                    double avoidanceDistance = obstacleRadius + VihollisenEsteMarginaali;

                    double d = Vector.Distance(vihollinen.Position, physObj.Position);
                    if (d < etaisyys && d < avoidanceDistance)
                    {
                        lahinEste = physObj;
                        etaisyys = d;
                    }
                }
            }

            if (lahinEste != null)
            {
                Vector poisEsteesta = (vihollinen.Position - lahinEste.Position).Normalize();
                suunta = (suunta.Normalize() + poisEsteesta * 0.7).Normalize();
            }
            else
            {
                suunta = suunta.Normalize();
            }

            vihollinen.Velocity = suunta * _vihollisenNopeus;
        }
    }

    
    /// <summary>
    /// Käynnistää pelin ja alustaa kaikki tarvittavat komponentit
    /// </summary>
    public override void Begin()
    {
        ClearAll();
        Level.Width = KentanLeveys;
        Level.Height = KentanKorkeus;
        Level.CreateBorders(ReunanPaksuus, true);
        Camera.ZoomToLevel();
        _viholliset.Clear();

        _jaakonKuva = LoadImage("JaakkoKuva");
        _vihollisenKuva = LoadImage("vihollinen");
        _kolikkokuva = LoadImage("kolikkokuva");

        IsPaused = true;
        MultiSelectWindow vaikeustasoValikko = new MultiSelectWindow("Valitse vaikeustaso", "Helppo", "Normaali", "Vaikea");
        Add(vaikeustasoValikko);
        
        vaikeustasoValikko.Closed += delegate
        {  
            int valittuIndeksi = vaikeustasoValikko.SelectedIndex;
            if (valittuIndeksi == 0) _valittuVaikeustaso = Vaikeustaso.Helppo;
            else if (valittuIndeksi == 1) _valittuVaikeustaso = Vaikeustaso.Normaali;
            else if (valittuIndeksi == 2) _valittuVaikeustaso = Vaikeustaso.Vaikea;
            
            AlustaVaikeustaso();
            AloitaPeli();
        };
    }

    
    /// <summary>
    /// Aloittaa varsinaisen pelaamisen kun vaikeustaso on valittu
    /// </summary>
    private void AloitaPeli()
    {
        _viholliset.Clear();
        bool ylos = false, alas = false, vasen = false, oikea = false;
        
        PhysicsObject jaakko = new PhysicsObject(PelaajanLeveys, PelaajanKorkeus, Shape.FromImage(_jaakonKuva));
        jaakko.Image = _jaakonKuva;
        jaakko.IgnoresGravity = true;
        jaakko.IgnoresCollisionResponse = false;
        jaakko.CanRotate = false; 
        jaakko.Tag = "Pelaaja";
        jaakko.Position = SatunnainenTurvallinenSijainti();
        Add(jaakko);

        LuoKeskiEste();

        for (int i = 0; i < _esteidenMaara; i++) TeeEsteita();
        for (int i = 0; i < KolikkojenAlkuMaara; i++) LuoKolikkoParannettu();

        for (int i = 0; i < PuidenMaara; i++) LuoPuu();
        for (int i = 0; i < TalojenMaara; i++) LuoTalo();

        _kolikotKeratty = 0;
        _kolikkoNaytto = new Label("Kolikot: 0/" + _tarvittavatKolikot);
        _kolikkoNaytto.Position = Vec(Level.Left + UiMarginaaliX, Level.Top - UiMarginaaliY);
        _kolikkoNaytto.TextColor = Color.Yellow;
        _kolikkoNaytto.BorderColor = Color.Black;
        Add(_kolikkoNaytto);

        _aikaNaytto = new Label("Aikaa: " + FormatTime(_pelinAikaSekunteina));
        _aikaNaytto.Position = Vec(Level.Right - 200, Level.Top - UiMarginaaliY);
        _aikaNaytto.TextColor = Color.White;
        _aikaNaytto.BorderColor = Color.Black;
        Add(_aikaNaytto);

        if (_vihollistenMaara >= 1)
        {
            LuoVihollinen(Vec(Level.Left + UiMarginaaliX, Level.Bottom + UiMarginaaliX));
        }

        if (_vihollistenMaara >= 2)
        {
            LuoVihollinen(Vec(Level.Right - UiMarginaaliX, Level.Top - UiMarginaaliX));
        }

        foreach (PhysicsObject vihollinen in _viholliset)
        {
            AddCollisionHandler(vihollinen, "este", VihollinenOsuuEsteeseen);
            AddCollisionHandler(jaakko, vihollinen, PelaajaOsuuViholliseen);
        }

        AddCollisionHandler(jaakko, "este", PelaajaOsuuEsteeseen);
        AddCollisionHandler(jaakko, "kolikko", PelaajaKerasKolikon);

        Timer.CreateAndStart(EtaisyysTarkistusIntervalli, () => TarkistaEtaisyydet(jaakko));
        Timer.CreateAndStart(VihollisenSeurantaIntervalli, () => SeuraaJaakkoa(jaakko));

        jaakko.KineticFriction = 1.0;
        jaakko.IgnoresCollisionResponse = false;

        Keyboard.Listen(Key.W, ButtonState.Down, () => ylos = true, null);
        Keyboard.Listen(Key.W, ButtonState.Released, () => ylos = false, null);
        Keyboard.Listen(Key.S, ButtonState.Down, () => alas = true, null);
        Keyboard.Listen(Key.S, ButtonState.Released, () => alas = false, null);
        Keyboard.Listen(Key.A, ButtonState.Down, () => vasen = true, null);
        Keyboard.Listen(Key.A, ButtonState.Released, () => vasen = false, null);
        Keyboard.Listen(Key.D, ButtonState.Down, () => oikea = true, null);
        Keyboard.Listen(Key.D, ButtonState.Released, () => oikea = false, null);

        Timer t = new Timer();
        t.Interval = LiikePaivitysIntervalli;
        t.Timeout += delegate {
            double vx = 0, vy = 0;
            if (ylos) vy += _pelaajanNopeus;
            if (alas) vy -= _pelaajanNopeus;
            if (vasen) vx -= _pelaajanNopeus;
            if (oikea) vx += _pelaajanNopeus;

            if (jaakko.Left <= Level.Left && vx < 0) vx = 0;
            if (jaakko.Right >= Level.Right && vx > 0) vx = 0;
            if (jaakko.Top >= Level.Top && vy > 0) vy = 0;
            if (jaakko.Bottom <= Level.Bottom && vy < 0) vy = 0;

            jaakko.Velocity = new Vector(vx, vy);
        };
        t.Start();

        IsPaused = true;

        MultiSelectWindow alkuvalikko = new MultiSelectWindow("Pelin alkuvalikko", "Aloita peli", "Lopeta");
        Add(alkuvalikko);

        string vaikeustasoInfo = "Vaikeustaso: " + _valittuVaikeustaso;

        MessageDisplay.Add(vaikeustasoInfo);
        MessageDisplay.Add("Kerää " + _tarvittavatKolikot + " kolikkoa voittaaksesi pelin! Varo metsästäjiä!");
        MessageDisplay.Add("Hyödynnä esteitä suojana!");
        MessageDisplay.BackgroundColor = Color.Transparent;
        MessageDisplay.BorderColor = Color.Transparent;
        MessageDisplay.TextColor = Color.Black;

        alkuvalikko.Closed += delegate
        {
            if (alkuvalikko.SelectedIndex == 0)
            {
                IsPaused = false;
                AloitaAikajastin(jaakko);
            }
            else
            {
                Begin();
            }
        };

        MessageDisplay.Add("Sinulla on " + (_pelinAikaSekunteina / 60) + " minuuttia aikaa kerätä " + _tarvittavatKolikot + " kolikkoa.");

        Camera.ZoomToLevel();
        Level.Background.Color = Color.LightGreen;

        Keyboard.Listen(Key.P, ButtonState.Pressed, () =>
        {
            IsPaused = !IsPaused;
            if (IsPaused && _aikaAjastin != null) _aikaAjastin.Stop();
            else if (!IsPaused && _aikaAjastin != null) _aikaAjastin.Start();
        }, "Peli pauselle");

        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    
    /// <summary>
    /// Muotoilee sekunnit minuutti:sekunti-muotoon
    /// </summary>
    /// <param name="seconds">Aika sekunteina</param>
    /// <returns>Muotoiltu aikastring</returns>
    private string FormatTime(double seconds)
    {
        int minuutit = (int)(seconds / 60);
        int sekunnit = (int)(seconds % 60);
        return $"{minuutit}:{sekunnit:00}";
    }
    
    
    /// <summary>
    /// Lisää värikäs overlay vaikeustason perusteella
    /// </summary>
    /// <param name="vaikeustaso">Valittu vaikeustaso</param>
    private void LisaaVaikeustasoOverlay(Vaikeustaso vaikeustaso)
    {
        if (_vaikeustasoOverlay != null && !_vaikeustasoOverlay.IsDestroyed)
            _vaikeustasoOverlay.Destroy();

        Color overlayColor;
        double alpha = 0.47;
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                overlayColor = Color.Green;
                break;
            case Vaikeustaso.Normaali:
                overlayColor = Color.DarkYellowGreen;
                break;
            case Vaikeustaso.Vaikea:
                overlayColor = Color.DarkRed;
                break;
            default:
                overlayColor = Color.Gray;
                break;
        }

        GameObject overlay = new GameObject(Screen.Width, Screen.Height);
        overlay.Position = Level.Center;
        overlay.Color = new Color(overlayColor.RedComponent, overlayColor.GreenComponent, overlayColor.BlueComponent, alpha);

        Add(overlay, 4);

        _vaikeustasoOverlay = overlay;
    }


    /// <summary>
    /// Aloittaa ajastimen joka alkaa laskemaan pelin käynnistäessä
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    private void AloitaAikajastin(PhysicsObject jaakko)
    {

        double aikaSekunteina;
        aikaSekunteina = _pelinAikaSekunteina;
        const double ajastinIntervalli = 1.0;

        if (_aikaAjastin != null) _aikaAjastin.Stop();

        _aikaAjastin = Timer.CreateAndStart(ajastinIntervalli, () =>
        {
            if (IsPaused) return;

            aikaSekunteina -= 1;
            _aikaNaytto.Text = $"Aikaa: {FormatTime(aikaSekunteina)}";

            if (Math.Abs(aikaSekunteina - VaroitusAika60S) < 0.001) MessageDisplay.Add("VAROITUS: Aikaa jäljellä vain 1 minuutti!");
            else if (Math.Abs(aikaSekunteina - VaroitusAika30S) < 0.001) MessageDisplay.Add("Aikaa jäljellä vain 30 sekuntia!");
            else if (aikaSekunteina <= VaroitusAika10S && aikaSekunteina > 0) MessageDisplay.Add($"Aikaa: {aikaSekunteina} sekuntia!");

            if (aikaSekunteina <= 0)
            {
                MessageDisplay.Add("Aikasi loppui! Paina R aloittaaksesi uudelleen.");
                jaakko.Destroy();
                foreach (PhysicsObject vihollinen in _viholliset)
                {
                    if (!vihollinen.IsDestroyed) vihollinen.Destroy();
                }
                IsPaused = true;
                if (_aikaAjastin != null) _aikaAjastin.Stop();
                Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
            }
        });
    }


    /// <summary>
    /// Käsittelee vihollisen törmäyksen esteeseen ja saa sen "kimpoamaan"
    /// , jotta ei jää jumiin esteisiin. 
    /// </summary>
    /// <param name="vihollinen">Vihollisen objekti</param>
    /// <param name="este">Esteen objekti</param>
    private static void VihollinenOsuuEsteeseen(PhysicsObject vihollinen, PhysicsObject este)
    {
        var vektori = vihollinen.Velocity;
        var nektori = (vihollinen.Position - este.Position).Normalize();

        vihollinen.Position += nektori * VihollisenSiirtoEtaisyys;
        RandomGen.NextDouble(-Math.PI / 3, Math.PI / 3);

        double dot = vektori.X * nektori.X + vektori.Y * nektori.Y;
        var heijastus = new Vector(
            vektori.X - 2 * dot * nektori.X,
            vektori.Y - 2 * dot * nektori.Y
        );
        vihollinen.Velocity = heijastus;
    }

    
    /// <summary>
    /// Käsittelee pelaajan kolikon keräämisen
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    /// <param name="kolikko">Kolikon objekti</param>
    private void PelaajaKerasKolikon(PhysicsObject jaakko, PhysicsObject kolikko)
    {
        if (kolikko.IsDestroyed) return;

        kolikko.Destroy();
        _kolikotKeratty += 1;
        _kolikkoNaytto.Text = "Kolikot: " + _kolikotKeratty + "/" + _tarvittavatKolikot;

        MessageDisplay.Add("Kolikko kerätty! Yhteensä: " + _kolikotKeratty + "/" + _tarvittavatKolikot);

        if (_kolikotKeratty >= _tarvittavatKolikot) VoitaPeli(jaakko);
        else LuoKolikkoParannettu();
    }


    /// <summary>
    /// Käsittelee pelinvoiton ja näyttää voittoruudun
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    private void VoitaPeli(PhysicsObject jaakko)
    {
        IsPaused = true;
        if (_aikaAjastin != null) _aikaAjastin.Stop();
        foreach (PhysicsObject vihollinen in _viholliset)
        {
            if (!vihollinen.IsDestroyed) vihollinen.Velocity = Vector.Zero;
        }
        jaakko.Velocity = Vector.Zero;

        MessageDisplay.Clear();
        MessageDisplay.Add("ONNEKSI OLKOON! Keräsit " + _tarvittavatKolikot + " kolikkoa ja voitit pelin!");
        MessageDisplay.Add("Paina R aloittaaksesi uudelleen.");

        Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
    }


    /// <summary>
    /// Käsittelee pelaajan törmäyksen esteeseen siten,
    /// että ruutu jähmettyy ja antaa mahdollisuuden aloittaa pelin alusta. 
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    /// <param name="este">Esteen objekti</param>
    private void PelaajaOsuuEsteeseen(PhysicsObject jaakko, PhysicsObject este)
    {
        MessageDisplay.Add("Kuolit! Paina R aloittaaksesi uudelleen.");
        jaakko.Destroy();
        foreach (PhysicsObject vihollinen in _viholliset)
        {
            if (!vihollinen.IsDestroyed) vihollinen.Destroy();
        }
        if (_aikaAjastin != null) _aikaAjastin.Stop();
        IsPaused = true;
        Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
    }


    /// <summary>
    /// Käsittelee pelaajan törmäyksen viholliseen siten,
    /// että peli loppuu ja viesti "kuolit" ilmestyy
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    /// <param name="vihollinen">Vihollisen objekti</param>
    private void PelaajaOsuuViholliseen(PhysicsObject jaakko, PhysicsObject vihollinen)
    {
        MessageDisplay.Add("Vihollinen sai sinut kiinni! Paina R aloittaaksesi uudelleen.");
        jaakko.Destroy();
        foreach (PhysicsObject vihollinenObj in _viholliset)
        {
            if (!vihollinenObj.IsDestroyed) vihollinenObj.Destroy();
        }
        if (_aikaAjastin != null) _aikaAjastin.Stop();
        IsPaused = true;
        Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
    }


    /// <summary>
    /// Tarkistaa etäisyydet pelaajan ja vihollisten/esteiden välillä
    /// Ideana, että pelaaja ei pääse liian lähelle esteitä tai vihollisia. 
    /// </summary>
    /// <param name="jaakko">Pelaajan objekti</param>
    private void TarkistaEtaisyydet(PhysicsObject jaakko)
    {
        if (jaakko.IsDestroyed) return;

        foreach (PhysicsObject vihollinen in _viholliset)
        {
            if (!vihollinen.IsDestroyed)
            {
                double etaisyysViholliseen = Vector.Distance(jaakko.Position, vihollinen.Position);
                if (etaisyysViholliseen < _turvaEtaisyysVihollinen)
                {
                    PelaajaOsuuViholliseen(jaakko, vihollinen);
                    return;
                }
            }
        }

        foreach (IGameObject obj in GetAllObjects())
        {
            PhysicsObject physObj = obj as PhysicsObject;
            if (physObj != null && physObj.Tag?.ToString() == "este" && !physObj.IsDestroyed)
            {
                double etaisyysEsteeseen = Vector.Distance(jaakko.Position, physObj.Position);
                if (etaisyysEsteeseen < _turvaEtaisyysEste)
                {
                    PelaajaOsuuEsteeseen(jaakko, physObj);
                    return;
                }
            }
        }
    }


    public Vector AnnaSatunnainenSijainti(double minEtaisyys, string[] tagit, int marginVasen = 70,
        int marginOikea = 70, int marginYla = 70, int marginAla = 70)
    {
        Vector satunnainenSijainti;
        int yritykset = 0;

        do
        {
            double xSijainti = RandomGen.NextDouble(Level.Left + marginVasen, Level.Right - marginOikea);
            double ySijainti = RandomGen.NextDouble(Level.Bottom + marginAla, Level.Top - marginYla);
            satunnainenSijainti = Vec(xSijainti, ySijainti);
            yritykset++;
        } while (!OnkoTurvallinenSijainti(satunnainenSijainti, minEtaisyys, tagit) && yritykset < MaxSijoitusYritykset);

        return satunnainenSijainti; 
    }

}
