using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

/// <summary>
/// Nastaveni aplikace. Ulozi se do slozky "nastaveni" vedle aplikace, takze si ho
/// kazdy pocitac pamatuje. Kdyz se ulozit neda (treba jen pro cteni), appka bezi
/// dal s vychozim nastavenim - nic nespadne.
/// </summary>
public static class AppSettings
{
    private static bool _loaded;
    private static string _path;

    // Vychozi hodnoty.
    public static bool DarkMode = false;          // tmavy rezim
    public static int FontScale = 1;              // 0 = mala, 1 = normalni, 2 = velka pisma
    public static bool Animations = true;         // animace a efekty
    public static bool Confetti = true;           // konfety na konci testu
    public static bool Sound = true;              // zvuky (pipnuti)
    public static bool RememberCount = true;      // zapamatovat pocet otazek
    public static bool StudyStepsAuto = false;    // odhalovat kroky sam
    public static bool SoundClicks = true;        // pipnuti pri prochazeni menu

    /// <summary>Velikosti pisma pro kazdou volbu (nasobek).</summary>
    public static readonly float[] FontScales = { 0.9f, 1f, 1.15f };
    public static readonly string[] FontNames = { "Mal\u00E1", "Norm\u00E1ln\u00ED", "Velk\u00E1" };

    public static float FontFactor
    {
        get { return FontScales[Math.Max(0, Math.Min(2, FontScale))]; }
    }

    public static string FontName
    {
        get { return FontNames[Math.Max(0, Math.Min(2, FontScale))]; }
    }

    /// <summary>Cesta k souboru nastaveni (ve slozce uzivatele - aplikace tak bezi i bez prava zapisovat vedle sebe).</summary>
    public static string FilePath()
    {
        if (_path == null)
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Uceni");
            _path = Path.Combine(dir, "nastaveni", "nastaveni.txt");
        }
        return _path;
    }

    /// <summary>Nacte nastaveni (jen jednou) - vola se pri startu aplikace.</summary>
    public static void Load()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            string file = FilePath();
            if (!File.Exists(file)) return;
            string[] lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();
                Apply(key, value);
            }
            Theme.Dark = DarkMode;
        }
        catch (Exception)
        {
            // Poskozeny soubor nastaveni se ignoruje - aplikace bezi dal.
        }
    }

    private static void Apply(string key, string value)
    {
        bool flag = value == "1" || value == "true" || value == "ano";
        if (key == "tmavy") DarkMode = flag;
        else if (key == "pismo") FontScale = ParseInt(value, 0, 2, 1);
        else if (key == "animace") Animations = flag;
        else if (key == "konfety") Confetti = flag;
        else if (key == "zvuk") Sound = flag;
        else if (key == "pocet") RememberCount = flag;
        else if (key == "krokySame") StudyStepsAuto = flag;
        else if (key == "klikZvuk") SoundClicks = flag;
    }

    private static int ParseInt(string value, int min, int max, int fallback)
    {
        int number;
        if (!int.TryParse(value, out number)) return fallback;
        if (number < min) number = min;
        if (number > max) number = max;
        return number;
    }

    /// <summary>Ulozi nastaveni na disk.</summary>
    public static bool Save()
    {
        try
        {
            string file = FilePath();
            string dir = Path.GetDirectoryName(file);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var lines = new string[]
            {
                "# Uceni - nastaveni (1 = zapnuto, 0 = vypnuto)",
                "tmavy=" + Flag(DarkMode),
                "pismo=" + FontScale,
                "animace=" + Flag(Animations),
                "konfety=" + Flag(Confetti),
                "zvuk=" + Flag(Sound),
                "pocet=" + Flag(RememberCount),
                "krokySame=" + Flag(StudyStepsAuto),
                "klikZvuk=" + Flag(SoundClicks),
            };
            File.WriteAllLines(file, lines);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static string Flag(bool value)
    {
        return value ? "1" : "0";
    }

    /// <summary>Vrati nastaveni do vychozich hodnot.</summary>
    public static void Reset()
    {
        DarkMode = false;
        FontScale = 1;
        Animations = true;
        Confetti = true;
        Sound = true;
        RememberCount = true;
        StudyStepsAuto = false;
        SoundClicks = true;
        Theme.Dark = false;
    }
}

/// <summary>
/// Barvy cele aplikace. Vsechny obrazovky si berou barvy odtud, takze prepnuti
/// tmaveho rezimu zmeni vzhled vsude naraz - karty, texty, tlacitka, plocha na kresleni.
/// </summary>
public static class Theme
{
    private static bool _dark;

    public static bool Dark
    {
        get { return _dark; }
        set { _dark = value; }
    }

    // ---- svetly rezim (vychozi) ----------------------------------------

    private static readonly Color LightBackgroundTop = Color.FromArgb(250, 251, 255);
    private static readonly Color LightBackgroundBottom = Color.FromArgb(232, 238, 252);
    private static readonly Color LightCard = Color.White;
    private static readonly Color LightCardBorder = Color.FromArgb(226, 232, 245);
    private static readonly Color LightTitle = Color.FromArgb(30, 44, 88);
    private static readonly Color LightBody = Color.FromArgb(74, 88, 128);
    private static readonly Color LightSubtitle = Color.FromArgb(104, 118, 158);
    private static readonly Color LightAccentSoft = Color.FromArgb(238, 244, 255);
    private static readonly Color LightSoft = Color.FromArgb(248, 249, 252);
    private static readonly Color LightSoftHover = Color.FromArgb(244, 247, 253);
    private static readonly Color LightTrack = Color.FromArgb(236, 241, 250);
    private static readonly Color LightPanel = Color.FromArgb(250, 251, 254);
    private static readonly Color LightLine = Color.FromArgb(238, 241, 248);
    private static readonly Color LightOutline = Color.FromArgb(210, 218, 236);
    private static readonly Color LightCorrectSoft = Color.FromArgb(230, 247, 238);
    private static readonly Color LightWrongSoft = Color.FromArgb(253, 236, 239);
    private static readonly Color LightButtonFill = Color.White;
    private static readonly Color LightButtonFillHover = Color.FromArgb(244, 248, 255);
    private static readonly Color LightButtonBorder = Color.FromArgb(208, 220, 245);
    private static readonly Color LightButtonBorderHover = Color.FromArgb(160, 186, 240);
    private static readonly Color LightWindowTop = Color.FromArgb(118, 162, 255);
    private static readonly Color LightWindowBottom = Color.FromArgb(72, 116, 232);

    // ---- tmavy rezim ----------------------------------------------------

    private static readonly Color DarkBackgroundTop = Color.FromArgb(22, 27, 40);
    private static readonly Color DarkBackgroundBottom = Color.FromArgb(14, 18, 28);
    private static readonly Color DarkCard = Color.FromArgb(34, 41, 58);
    private static readonly Color DarkCardBorder = Color.FromArgb(58, 68, 94);
    private static readonly Color DarkTitle = Color.FromArgb(228, 235, 250);
    private static readonly Color DarkBody = Color.FromArgb(176, 188, 214);
    private static readonly Color DarkSubtitle = Color.FromArgb(142, 156, 190);
    private static readonly Color DarkAccentSoft = Color.FromArgb(40, 54, 84);
    private static readonly Color DarkSoft = Color.FromArgb(44, 52, 72);
    private static readonly Color DarkSoftHover = Color.FromArgb(52, 62, 86);
    private static readonly Color DarkTrack = Color.FromArgb(52, 60, 80);
    private static readonly Color DarkPanel = Color.FromArgb(30, 37, 52);
    private static readonly Color DarkLine = Color.FromArgb(48, 56, 76);
    private static readonly Color DarkOutline = Color.FromArgb(72, 84, 112);
    private static readonly Color DarkCorrectSoft = Color.FromArgb(28, 62, 50);
    private static readonly Color DarkWrongSoft = Color.FromArgb(66, 32, 40);
    private static readonly Color DarkButtonFill = Color.FromArgb(42, 50, 70);
    private static readonly Color DarkButtonFillHover = Color.FromArgb(52, 62, 86);
    private static readonly Color DarkButtonBorder = Color.FromArgb(70, 82, 110);
    private static readonly Color DarkButtonBorderHover = Color.FromArgb(112, 148, 235);
    private static readonly Color DarkWindowTop = Color.FromArgb(16, 20, 30);
    private static readonly Color DarkWindowBottom = Color.FromArgb(20, 26, 40);

    // ---- vyber podle rezimu --------------------------------------------

    public static Color BackgroundTop { get { return _dark ? DarkBackgroundTop : LightBackgroundTop; } }
    public static Color BackgroundBottom { get { return _dark ? DarkBackgroundBottom : LightBackgroundBottom; } }
    public static Color Card { get { return _dark ? DarkCard : LightCard; } }
    public static Color CardBorder { get { return _dark ? DarkCardBorder : LightCardBorder; } }
    public static Color Title { get { return _dark ? DarkTitle : LightTitle; } }
    public static Color Body { get { return _dark ? DarkBody : LightBody; } }
    public static Color Subtitle { get { return _dark ? DarkSubtitle : LightSubtitle; } }
    public static Color AccentSoft { get { return _dark ? DarkAccentSoft : LightAccentSoft; } }
    public static Color Soft { get { return _dark ? DarkSoft : LightSoft; } }
    public static Color SoftHover { get { return _dark ? DarkSoftHover : LightSoftHover; } }
    public static Color Track { get { return _dark ? DarkTrack : LightTrack; } }
    public static Color Panel { get { return _dark ? DarkPanel : LightPanel; } }
    public static Color Line { get { return _dark ? DarkLine : LightLine; } }
    public static Color Outline { get { return _dark ? DarkOutline : LightOutline; } }
    public static Color CorrectSoft { get { return _dark ? DarkCorrectSoft : LightCorrectSoft; } }
    public static Color WrongSoft { get { return _dark ? DarkWrongSoft : LightWrongSoft; } }
    public static Color ButtonFill { get { return _dark ? DarkButtonFill : LightButtonFill; } }
    public static Color ButtonFillHover { get { return _dark ? DarkButtonFillHover : LightButtonFillHover; } }
    public static Color ButtonBorder { get { return _dark ? DarkButtonBorder : LightButtonBorder; } }
    public static Color ButtonBorderHover { get { return _dark ? DarkButtonBorderHover : LightButtonBorderHover; } }
    public static Color WindowTop { get { return _dark ? DarkWindowTop : LightWindowTop; } }
    public static Color WindowBottom { get { return _dark ? DarkWindowBottom : LightWindowBottom; } }

    /// <summary>Stin pod kartami - v tmavem rezimu je tmavsi a jemnejsi.</summary>
    public static Color Shadow
    {
        get { return _dark ? Color.FromArgb(120, Color.Black) : Color.FromArgb(46, 58, 84); }
    }

    /// <summary>Bila nebo tmava pruhledna barva podle rezimu (pro jemne plochy).</summary>
    public static Color Tint(int lightAlpha, int darkAlpha)
    {
        return _dark ? Color.FromArgb(darkAlpha, Color.White) : Color.FromArgb(lightAlpha, Color.White);
    }

    /// <summary>Barva textu na barevne dlazdici nebo tlacitku - vzdy bila.</summary>
    public static Color OnAccent
    {
        get { return Color.White; }
    }

    /// <summary>
    /// Zesvetli barvu okruhu pro tmavy rezim. V tmavem rezimu by tmave odstiny
    /// splivaly s pozadim, proto se pouzije svetlejsi varianta pro text a akcenty.
    /// </summary>
    public static Color Tune(Color color)
    {
        if (!_dark) return color;
        return Mix(color, Color.FromArgb(226, 234, 250), 0.28f);
    }

    /// <summary>Ztmavi barvu, aby barevna dlazdice v tmavem rezimu nebyla prazdna.</summary>
    public static Color Deep(Color color)
    {
        if (!_dark) return color;
        return Mix(color, Color.FromArgb(12, 18, 32), 0.22f);
    }

    public static Color Mix(Color a, Color b, float t)
    {
        if (t <= 0f) return a;
        if (t >= 1f) return b;
        int r = (int)(a.R + (b.R - a.R) * t);
        int g = (int)(a.G + (b.G - a.G) * t);
        int bl = (int)(a.B + (b.B - a.B) * t);
        int alpha = (int)(a.A + (b.A - a.A) * t);
        return Color.FromArgb(alpha, r, g, bl);
    }
}

/// <summary>
/// Pismo s nastavitelnou velikosti. Vsechny obrazovky pouzivaji FontAt misto
/// "new Font", takze volba "velke pismo" zvetsi vsechny texty naraz.
/// </summary>
public static class Fonts
{
    private static float _scale = -1f;

    /// <summary>Aktualni nasobek pisma (podle nastaveni).</summary>
    public static float Scale
    {
        get
        {
            if (_scale < 0f)
            {
                _scale = AppSettings.FontFactor;
            }
            return _scale;
        }
    }

    /// <summary>Obnovi nasobek po zmene nastaveni.</summary>
    public static void Refresh()
    {
        _scale = AppSettings.FontFactor;
    }

    /// <summary>Pismo dane velikosti (v pixelech) a stylu, se skalovanim podle nastaveni.</summary>
    public static Font FontAt(float size, FontStyle style)
    {
        return new Font("Segoe UI", size * Scale, style, GraphicsUnit.Pixel);
    }

    public static Font Bold(float size)
    {
        return FontAt(size, FontStyle.Bold);
    }

    public static Font Regular(float size)
    {
        return FontAt(size, FontStyle.Regular);
    }
}

/// <summary>
/// Jednoduchy zvuk bez souboru - kratke pipnuti pres funkci Windows Beep.
/// Da se vypnout v nastaveni. Nikdy nesmi zdrzovat, proto se nevoli na hlavnim vlakne
/// primo, ale jen pro kratke tonove signaly (Beep je ve Windows neblokujici).
/// </summary>
public static class SoundFx
{
    /// <summary>Pipnuti pri spravne odpovedi.</summary>
    public static void Good()
    {
        if (!AppSettings.Sound) return;
        Tone(880, 90);
    }

    /// <summary>Pipnuti pri spatne odpovedi.</summary>
    public static void Wrong()
    {
        if (!AppSettings.Sound) return;
        Tone(300, 160);
    }

    /// <summary>Kratke pipnuti pri kliknuti na obrazovku - jen v uvodnim menu.</summary>
    public static void Click()
    {
        if (!AppSettings.Sound || !AppSettings.SoundClicks) return;
        Tone(660, 40);
    }

    private static void Tone(int frequency, int duration)
    {
        try
        {
            Console.Beep(frequency, duration);
        }
        catch (Exception)
        {
            // Zvuk neni povoleny - aplikace bezi dal bez pipnuti.
        }
    }
}
