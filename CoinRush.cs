using System;
using System.Collections.Generic;
using System.Linq;
using Jypeli;

namespace CoinRush;

/// @author AP
/// @version 12.11.2025
/// <summary>
/// Tekijät: Saad Mohsin & Jonne Virtanen
/// </summary>
public class CoinRush : PhysicsGame
{
    // --- KENTÄT JA OMINAISUUDET ---

    // Kuvat
    private Image jaakonKuva;
    private Image vihollisenKuva;
    private Image kolikkokuva;

    // Pelioliot
    private readonly List<PhysicsObject> viholliset = new List<PhysicsObject>();
    private int kolikotKeratty;
    private Label kolikkoNaytto;
    private readonly double turvaEtaisyysVihollinen = 15;
    private readonly double turvaEtaisyysEste = 5;
    private GameObject vaikeustasoOverlay;

    // UI & Timer
    private Label aikaNaytto;
    private Timer aikaAjastin;
    private double aikaSekunteina;

    // Vaikeustaso
    private enum Vaikeustaso { Helppo, Normaali, Vaikea }
    private Vaikeustaso valittuVaikeustaso = Vaikeustaso.Helppo;
    
    // Vaikeustaso asetukset
    private double vihollisenNopeus;
    private double pelaajanNopeus;
    private double pelinAikaSekunteina;
    private int tarvittavatKolikot;
    private int esteidenMaara;
    private int vihollistenMaara;
    private double vihollisenKoko;

    // Aloitusviestit
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "CollectionNeverUpdated.Local")]
    private readonly List<string> aloitusViestit = new List<string>();
   

    // --- NÄPPÄINMÄÄRITYKSET ---
    public static class Core
    {
        public readonly static Key KeyUp = Key.W;
        public readonly static Key KeyDown = Key.S;
        public readonly static Key KeyLeft = Key.A;
        public readonly static Key KeyRight = Key.D;
    }

    // --- APUMETODIT ---
    private static Vector Vec(double x, double y) => new Vector(x, y);

    // --- VAIKEUSTASON KÄSITTELY ---

    private void AlustaVaikeustaso()
    {
        switch (valittuVaikeustaso)
        {
            case Vaikeustaso.Helppo:
                vihollisenNopeus = 175;
                pelaajanNopeus = 200;
                pelinAikaSekunteina = 300;
                tarvittavatKolikot = 20;
                esteidenMaara = 21;
                vihollistenMaara = 1;
                vihollisenKoko = 100;
                break;
            case Vaikeustaso.Normaali:
                vihollisenNopeus = 195;
                pelaajanNopeus = 200;
                pelinAikaSekunteina = 240;
                tarvittavatKolikot = 15;
                esteidenMaara = 30;
                vihollistenMaara = 1;
                vihollisenKoko = 100;
                break;
            case Vaikeustaso.Vaikea:
                vihollisenNopeus = 210;
                pelaajanNopeus = 200;
                pelinAikaSekunteina = 180;
                tarvittavatKolikot = 10;
                esteidenMaara = 40;
                vihollistenMaara = 2;
                vihollisenKoko = 100;
                break;
        }
        LisaaVaikeustasoOverlay(valittuVaikeustaso);

    }

    // --- PELIMAAILMAN LUONTI ---
    
    public void LuoKeskiEste()
    {
        PhysicsObject keskiEste = new PhysicsObject(300, 300, Shape.Pentagon);
        keskiEste.Color = Color.Black;
        keskiEste.Position = Vector.Zero;
        keskiEste.Tag = "este";
        keskiEste.MakeStatic();
        Add(keskiEste);
    }

    

    public void LuoPuu()
    {
        double koko = RandomGen.NextDouble(50, 80);
        Vector sijainti;
        int yritykset = 0;
        double minEtaisyys = koko / 2;
        do
        {
            double x = RandomGen.NextDouble(Level.Left + 200, Level.Right - 200);
            double y = RandomGen.NextDouble(Level.Bottom + 200, Level.Top - 200);
            sijainti = Vec(x, y);
            yritykset++;
        } while (!OnkoTurvallinenSijainti(sijainti, minEtaisyys, new[] { "este", "talo", "puu", "kolikko" }) && yritykset < 50);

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

    public void LuoTalo()
    {
        double koko = RandomGen.NextDouble(40, 60);
        Vector sijainti;
        int yritykset = 0;
        double minEtaisyys = koko;
        do
        {
            double x = RandomGen.NextDouble(Level.Left + 250, Level.Right - 250);
            double y = RandomGen.NextDouble(Level.Bottom + 250, Level.Top - 250);
            sijainti = Vec(x, y);
            yritykset++;
        } while (!OnkoTurvallinenSijainti(sijainti, minEtaisyys, new[] { "este", "talo", "puu", "kolikko" }) && yritykset < 50);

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

    public void TeeEsteita()
    {
        int yritykset = 0;
        Vector sijainti;
        do
        {
            double esteX = RandomGen.NextDouble(Level.Left + 100, Level.Right - 100);
            double esteY = RandomGen.NextDouble(Level.Bottom + 100, Level.Top - 100);
            sijainti = Vec(esteX, esteY);
            yritykset++;
        } while (!OnkoTurvallinenSijainti(sijainti, 200, new[] { "este", "talo", "puu", "kolikko" }) && yritykset < 50);

        PhysicsObject este1 = new PhysicsObject(40, 50, Shape.Triangle);
        este1.Color = Color.Black;
        este1.Position = Vector.Zero + sijainti;
        este1.Tag = "este";
        este1.MakeStatic();
        Add(este1);
    }

    public void LuoKolikkoParannettu()
    {
        double koko = 30;
        Vector sijainti;
        int yritykset = 0;
        double minEtaisyys = koko;

        do
        {
            double x = RandomGen.NextDouble(Level.Left + 70, Level.Right - 70);
            double y = RandomGen.NextDouble(Level.Bottom + 70, Level.Top - 70);
            sijainti = Vec(x, y);
            yritykset++;
        }
        while (!OnkoTurvallinenSijainti(sijainti, minEtaisyys, new[] { "talo", "puu", "kolikko", "este" }) && yritykset < 50);

        PhysicsObject kolikko = new PhysicsObject(50, 50, Shape.Circle);
        kolikko.Color = Color.Gold;
        kolikko.Position = sijainti;
        kolikko.Tag = "kolikko";
        kolikko.Image = kolikkokuva;
        kolikko.IgnoresCollisionResponse = true;
        Add(kolikko);
    }
    
    
    
// --- RUOHON LUONTI ---

    public void LuoRuoho()
    {
        // ASETETAAN TAUSTAVÄRI
        Level.BackgroundColor = Color.LightGreen;
        
        // LUODAAN YKSITYISKOHTAISET RUOHONKORSAT
        for (int i = 0; i < 300; i++) // Vähemmän ruohonkorsia suorituskyvyn parantamiseksi
        {
            double korkeus = RandomGen.NextDouble(8, 20);
            double leveys = RandomGen.NextDouble(3, 6);
            
            GameObject ruohonkorsi = new GameObject(leveys, korkeus, Shape.Rectangle);
            
            // Eri vihreitä sävyjä luonnollisempaa efektiä varten
            Color[] vihreatSavyt = {
                new Color(60, 180, 60, 180),    // Tummanvihreä
                new Color(80, 200, 80, 200),    // Keski-vihreä
                new Color(100, 220, 100, 220),  // Vaaleanvihreä
                new Color(70, 190, 70, 190),    // Tummanvihreä 2
                new Color(90, 210, 90, 210)     // Vaaleanvihreä 2
            };
            
            ruohonkorsi.Color = RandomGen.SelectOne(vihreatSavyt);
            
            // Sijainti koko kentälle
            ruohonkorsi.Position = new Vector(
                RandomGen.NextDouble(Level.Left, Level.Right),
                RandomGen.NextDouble(Level.Bottom, Level.Top)
            );
            
            // Kierto luonnollisen näköistä ruohoa varten - KÄYTETÄÄN ANGLE.RAD-funktiota
            ruohonkorsi.Angle = Angle.FromRadians(RandomGen.NextDouble(-0.5, 0.5));
            
            ruohonkorsi.Tag = "ruohonkorsi";
            Add(ruohonkorsi);
        }
    }

    
    
    public Vector SatunnainenSijaintiReunalta()
    {
        int reuna = RandomGen.NextInt(0, 4);
        double x, y;

        switch (reuna)
        {
            case 0:
                x = Level.Left + 100;
                y = RandomGen.NextDouble(Level.Bottom + 100, Level.Top - 100);
                break;
            case 1:
                x = Level.Right - 100;
                y = RandomGen.NextDouble(Level.Bottom + 100, Level.Top - 100);
                break;
            case 2:
                x = RandomGen.NextDouble(Level.Left + 100, Level.Right - 100);
                y = Level.Top - 100;
                break;
            default:
                x = RandomGen.NextDouble(Level.Left + 100, Level.Right - 100);
                y = Level.Bottom + 100;
                break;
        }

        return Vec(x, y);
    }

    public Vector SatunnainenTurvallinenSijainti()
    {
        Vector sijainti;
        int yritykset = 0;

        do
        {
            sijainti = SatunnainenSijaintiReunalta();
            yritykset++;

            double etaisyysViholliseen = Vector.Distance(sijainti, Vec(Level.Left + 100, Level.Bottom + 100));

            if (etaisyysViholliseen > 300 || yritykset > 10) break;

        } while (true);

        return sijainti;
    }

    // --- SIJAINTIEN JA ETÄISYYKSIEN APUMETODIT ---
    private bool OnkoTurvallinenSijainti(Vector sijainti, double minEtaisyys, string[] tagit)
    {
        foreach (IGameObject obj in GetAllObjects())
        {
            if (obj.IsDestroyed) continue;

            string tag = obj.Tag != null ? obj.Tag.ToString() : "";
            if (tagit.Contains(tag))
            {
                double objRadius = 0;
                if (obj is PhysicsObject po)
                    objRadius = Math.Max(po.Width, po.Height) / 2;
                else if (obj is GameObject go)
                    objRadius = Math.Max(go.Width, go.Height) / 2;

                double dist = Vector.Distance(sijainti, obj.Position);
                if (dist < minEtaisyys / 2 + objRadius)
                    return false;
            }
        }
        return true;
    }

    // --- PELIOLIOIDEN LUONTIMETODIT ---
    public void LuoVihollinen(Vector sijainti)
    {
        PhysicsObject uusiVihollinen = new PhysicsObject(vihollisenKoko, vihollisenKoko, Shape.Rectangle);
        uusiVihollinen.Color = Color.Gray;
        uusiVihollinen.Image = vihollisenKuva;
        uusiVihollinen.IgnoresGravity = true;
        uusiVihollinen.IgnoresCollisionResponse = true;
        uusiVihollinen.Tag = "vihollinen";
        uusiVihollinen.Position = sijainti;
        Add(uusiVihollinen);
        viholliset.Add(uusiVihollinen);
    }

    // --- PELILOGIIKKA ---
    void SeuraaJaakkoa(PhysicsObject jaakko)
    {
        if (jaakko.IsDestroyed) return;
        
        foreach (PhysicsObject vihollinen in viholliset)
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
                    double avoidanceMargin = 30;
                    double avoidanceDistance = obstacleRadius + avoidanceMargin;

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

            vihollinen.Velocity = suunta * vihollisenNopeus;
        }
    }

    // --- PÄÄSILMUKKA ---
    public override void Begin()
    {
        ClearAll();
        Level.Width = 1920;
        Level.Height = 1080;
        Level.CreateBorders(60, true);
        Camera.ZoomToLevel();
        viholliset.Clear();
        aloitusViestit.Clear();

        jaakonKuva = LoadImage("JaakkoKuva");
        vihollisenKuva = LoadImage("vihollinen");
        kolikkokuva = LoadImage("kolikkokuva");

        IsPaused = true;
        MultiSelectWindow vaikeustasoValikko = new MultiSelectWindow("Valitse vaikeustaso", "Helppo", "Normaali", "Vaikea");
        Add(vaikeustasoValikko);
        
        
        
        vaikeustasoValikko.Closed += delegate
        {  
            int valittuIndeksi = vaikeustasoValikko.SelectedIndex;
            if (valittuIndeksi == 0) valittuVaikeustaso = Vaikeustaso.Helppo;
            else if (valittuIndeksi == 1) valittuVaikeustaso = Vaikeustaso.Normaali;
            else if (valittuIndeksi == 2) valittuVaikeustaso = Vaikeustaso.Vaikea;
            
            AlustaVaikeustaso();
            AloitaPeli();
        };
        
    }

    // --- KONTROLLIT ---
    bool ylos, alas, vasen, oikea;
    

    // --- PELIN KÄYNNISTYS ---
    private void AloitaPeli()
    {
        viholliset.Clear();
        
        
        PhysicsObject jaakko = new PhysicsObject(50, 65, Shape.FromImage(jaakonKuva));
        jaakko.Image = jaakonKuva;
        jaakko.IgnoresGravity = true;
        jaakko.IgnoresCollisionResponse = false;
        jaakko.CanRotate = false; 
        jaakko.Tag = "Pelaaja";
        jaakko.Position = SatunnainenTurvallinenSijainti();
        Add(jaakko);

        LuoKeskiEste();

        for (int i = 0; i < esteidenMaara; i++) TeeEsteita();
        for (int i = 0; i < 10; i++) LuoKolikkoParannettu();

        for (int i = 0; i < 15; i++) LuoPuu();
        for (int i = 0; i < 8; i++) LuoTalo();

        kolikotKeratty = 0;
        kolikkoNaytto = new Label("Kolikot: 0/" + tarvittavatKolikot);
        kolikkoNaytto.Position = Vec(Level.Left + 150, Level.Top - 50);
        kolikkoNaytto.TextColor = Color.Yellow;
        kolikkoNaytto.BorderColor = Color.Black;
        Add(kolikkoNaytto);

        aikaNaytto = new Label("Aikaa: " + FormatTime(pelinAikaSekunteina));
        aikaNaytto.Position = Vec(Level.Right - 200, Level.Top - 50);
        aikaNaytto.TextColor = Color.White;
        aikaNaytto.BorderColor = Color.Black;
        Add(aikaNaytto);

        if (vihollistenMaara >= 1)
        {
            LuoVihollinen(Vec(Level.Left + 150, Level.Bottom + 150));
        }

        if (vihollistenMaara >= 2)
        {
            LuoVihollinen(Vec(Level.Right - 150, Level.Top - 150));
        }

        foreach (var viesti in aloitusViestit)
        {
            MessageDisplay.Add(viesti);
        }

        foreach (PhysicsObject vihollinen in viholliset)
        {
            AddCollisionHandler(vihollinen, "este", VihollinenOsuuEsteeseen);
            AddCollisionHandler(jaakko, vihollinen, PelaajaOsuuViholliseen);
        }

        AddCollisionHandler(jaakko, "este", PelaajaOsuuEsteeseen);
        AddCollisionHandler(jaakko, "kolikko", PelaajaKerasKolikon);

        Timer.CreateAndStart(0.05, () => TarkistaEtaisyydet(jaakko));
        Timer.CreateAndStart(0.1, () => SeuraaJaakkoa(jaakko));

        jaakko.KineticFriction = 1.0;
        jaakko.IgnoresCollisionResponse = false;

        ylos = alas = vasen = oikea = false;
        Keyboard.Listen(Key.W, ButtonState.Down, () => ylos = true, null);
        Keyboard.Listen(Key.W, ButtonState.Released, () => ylos = false, null);
        Keyboard.Listen(Key.S, ButtonState.Down, () => alas = true, null);
        Keyboard.Listen(Key.S, ButtonState.Released, () => alas = false, null);
        Keyboard.Listen(Key.A, ButtonState.Down, () => vasen = true, null);
        Keyboard.Listen(Key.A, ButtonState.Released, () => vasen = false, null);
        Keyboard.Listen(Key.D, ButtonState.Down, () => oikea = true, null);
        Keyboard.Listen(Key.D, ButtonState.Released, () => oikea = false, null);

        Timer t = new Timer();
        t.Interval = 0.005;
        t.Timeout += delegate {
            double vx = 0, vy = 0;
            if (ylos) vy += pelaajanNopeus;
            if (alas) vy -= pelaajanNopeus;
            if (vasen) vx -= pelaajanNopeus;
            if (oikea) vx += pelaajanNopeus;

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

        string vaikeustasoInfo = "Vaikeustaso:" + valittuVaikeustaso;

        MessageDisplay.Add(vaikeustasoInfo);
        MessageDisplay.Add("Kerää " + tarvittavatKolikot + " kolikkoa voittaaksesi pelin! Varo metsästäjiä!");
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

        MessageDisplay.Add("Sinulla on " + (pelinAikaSekunteina / 60) + " minuuttia aikaa kerätä " + tarvittavatKolikot + " kolikkoa.");

        Camera.ZoomToLevel();
        Level.Background.Color = Color.LightGreen;

        Keyboard.Listen(Key.P, ButtonState.Pressed, () =>
        {
            IsPaused = !IsPaused;
            if (IsPaused && aikaAjastin != null) aikaAjastin.Stop();
            else if (!IsPaused && aikaAjastin != null) aikaAjastin.Start();
        }, "Peli pauselle");

        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    // --- UI-APU ---
    private string FormatTime(double seconds)
    {
        int minuutit = (int)(seconds / 60);
        int sekunnit = (int)(seconds % 60);
        return $"{minuutit}:{sekunnit:00}";
    }
    private void LisaaVaikeustasoOverlay(Vaikeustaso vaikeustaso)
    {
        if (vaikeustasoOverlay != null && !vaikeustasoOverlay.IsDestroyed)
            vaikeustasoOverlay.Destroy();

        Color overlayColor;
        double alpha = 0.2;
        switch (vaikeustaso)
        {
            case Vaikeustaso.Helppo:
                overlayColor = Color.Green;
                break;
            case Vaikeustaso.Normaali:
                overlayColor = Color.Yellow;
                break;
            case Vaikeustaso.Vaikea:
                overlayColor = Color.Red;
                break;
            default:
                overlayColor = Color.Gray;
                break;
        }

        GameObject overlay = new GameObject(Screen.Width, Screen.Height);
        overlay.Position = Level.Center;
        overlay.Color = new Color(overlayColor.RedComponent, overlayColor.GreenComponent, overlayColor.BlueComponent, alpha);

        Add(overlay, 4);

        vaikeustasoOverlay = overlay;
    }

    

    // --- AJASTINLOGIIKKA ---
    void AloitaAikajastin(PhysicsObject jaakko)
    {
        aikaSekunteina = pelinAikaSekunteina;

        if (aikaAjastin != null) aikaAjastin.Stop();

        aikaAjastin = Timer.CreateAndStart(1.0, () =>
        {
            if (IsPaused) return;

            aikaSekunteina -= 1;
            aikaNaytto.Text = $"Aikaa: {FormatTime(aikaSekunteina)}";

            if (Math.Abs(aikaSekunteina - 60.0) < 0.001) MessageDisplay.Add("VAROITUS: Aikaa jäljellä vain 1 minuutti!");
            else if (Math.Abs(aikaSekunteina - 30.0) < 0.001) MessageDisplay.Add("Aikaa jäljellä vain 30 sekuntia!");
            else if (aikaSekunteina <= 10 && aikaSekunteina > 0) MessageDisplay.Add($"Aikaa: {aikaSekunteina} sekuntia!");

            if (aikaSekunteina <= 0)
            {
                MessageDisplay.Add("Aikasi loppui! Paina R aloittaaksesi uudelleen.");
                jaakko.Destroy();
                foreach (PhysicsObject vihollinen in viholliset)
                {
                    if (!vihollinen.IsDestroyed) vihollinen.Destroy();
                }
                IsPaused = true;
                if (aikaAjastin != null) aikaAjastin.Stop();
                Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
            }
        });
    }

    // --- TÖRMÄYKSET ---
    private static void VihollinenOsuuEsteeseen(PhysicsObject vihollinen, PhysicsObject este)
    {
        var v = vihollinen.Velocity;
        var n = (vihollinen.Position - este.Position).Normalize();

        vihollinen.Position += n * 8;
        RandomGen.NextDouble(-Math.PI / 3, Math.PI / 3);

        double dot = v.X * n.X + v.Y * n.Y;
        var heijastus = new Vector(
            v.X - 2 * dot * n.X,
            v.Y - 2 * dot * n.Y
        );
        vihollinen.Velocity = heijastus;
    }

    // --- PELITAPAHTUMAT ---
    void PelaajaKerasKolikon(PhysicsObject jaakko, PhysicsObject kolikko)
    {
        if (kolikko.IsDestroyed) return;

        kolikko.Destroy();
        kolikotKeratty += 1;
        kolikkoNaytto.Text = "Kolikot: " + kolikotKeratty + "/" + tarvittavatKolikot;

        MessageDisplay.Add("Kolikko kerätty! Yhteensä: " + kolikotKeratty + "/" + tarvittavatKolikot);

        if (kolikotKeratty >= tarvittavatKolikot) VoitaPeli(jaakko);
        else LuoKolikkoParannettu();
    }

    void VoitaPeli(PhysicsObject jaakko)
    {
        IsPaused = true;
        if (aikaAjastin != null) aikaAjastin.Stop();
        foreach (PhysicsObject vihollinen in viholliset)
        {
            if (!vihollinen.IsDestroyed) vihollinen.Velocity = Vector.Zero;
        }
        jaakko.Velocity = Vector.Zero;

        MessageDisplay.Clear();
        MessageDisplay.Add("ONNEKSI OLKOON! Keräsit " + tarvittavatKolikot + " kolikkoa ja voitit pelin!");
        MessageDisplay.Add("Paina R aloittaaksesi uudelleen.");

        Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
    }

    void PelaajaOsuuEsteeseen(PhysicsObject jaakko, PhysicsObject este)
    {
        MessageDisplay.Add("Kuolit! Paina R aloittaaksesi uudelleen.");
        jaakko.Destroy();
        foreach (PhysicsObject vihollinen in viholliset)
        {
            if (!vihollinen.IsDestroyed) vihollinen.Destroy();
        }
        if (aikaAjastin != null) aikaAjastin.Stop();
        IsPaused = true;
        Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
    }

    void PelaajaOsuuViholliseen(PhysicsObject jaakko, PhysicsObject vihollinen)
    {
        MessageDisplay.Add("Vihollinen sai sinut kiinni! Paina R aloittaaksesi uudelleen.");
        jaakko.Destroy();
        foreach (PhysicsObject vihollinenObj in viholliset)
        {
            if (!vihollinenObj.IsDestroyed) vihollinenObj.Destroy();
        }
        if (aikaAjastin != null) aikaAjastin.Stop();
        IsPaused = true;
        Keyboard.Listen(Key.R, ButtonState.Pressed, () => Begin(), "Uudelleenaloita peli");
    }

    void TarkistaEtaisyydet(PhysicsObject jaakko)
    {
        if (jaakko.IsDestroyed) return;

        foreach (PhysicsObject vihollinen in viholliset)
        {
            if (!vihollinen.IsDestroyed)
            {
                double etaisyysViholliseen = Vector.Distance(jaakko.Position, vihollinen.Position);
                if (etaisyysViholliseen < turvaEtaisyysVihollinen)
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
                if (etaisyysEsteeseen < turvaEtaisyysEste)
                {
                    PelaajaOsuuEsteeseen(jaakko, physObj);
                    return;
                }
            }
        }
    }

}