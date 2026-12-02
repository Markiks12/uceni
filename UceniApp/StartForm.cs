using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Data;

/// <summary>
/// Hlavni okno aplikace. Jednotlive obrazovky (vyber predmetu, okruhy cestiny,
/// slovesne tridy, ucebni stranka a test) se neoteviraji v novych oknech - obsah
/// se vymeni v tomto okne. Tlacitko "\u2190 Zp\u011Bt" vlevo nahore vraci na
/// predchozi obrazovku (funguje i tlacitko Zpet na mysi a Alt+\u2190).
/// Tlacitko se zobrazuje jen tam, kde je se kam vracet.
/// Trida je zamerne psana bez lambd a "using var", aby se dala skladat
/// pres PowerShell Add-Type - aplikace tak bezi i na PC se Smart App Control.
/// </summary>
public class StartForm : Form
{
    // Historie obrazovek pro tlacitko Zpet (ulozena jako nazvy obrazovek).
    private readonly List<string> _stack = new List<string>();
    private AppScreen _screen;           // obrazovka, ktera je prave videt
    private bool _navigating;            // ochrana proti dvojimu kliknuti pri prepnuti
    private ThemeSettingsOverlay _settings; // otevreny panel nastaveni (jinak null)

    /// <summary>Kolik otazek si uzivatel zvolil (0 = jeste nezvolil).</summary>
    public static int ChosenQuestionCount = 0;

    public StartForm()
    {
        Text = "U\u010Den\u00ED";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1080, 760);
        MinimumSize = new Size(760, 600);
        BackColor = Theme.BackgroundTop;
        DoubleBuffered = true;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        // Pri prvnim zobrazeni se ukaze uvodni obrazovka s predmety.
        Shown += delegate
        {
            if (_screen == null)
            {
                Swap(new StartScreen());
            }
        };
    }

    /// <summary>
    /// Vymeni obsah okna za danou obrazovku. Tlacitko Zpet se ukaze, kdyz je na
    /// zasobniku obrazovka, na kterou se muze vratit.
    /// </summary>
    private void Swap(AppScreen screen)
    {
        // Ochrana proti dvojimu kliknuti: behem vymeny obsahu se druhy klik ignoruje.
        if (_navigating) return;
        _navigating = true;
        var oldScreens = new List<Control>();
        try
        {
            SuspendLayout();
            foreach (Control c in Controls)
            {
                oldScreens.Add(c);
            }
            foreach (Control c in oldScreens)
            {
                Controls.Remove(c);
            }

            // Stara obrazovka se zlikviduje jeste pred zobrazenim nove, aby po nem
            // nezustal zadny casovac ani animace a nove obrazovce nic neprekazelo
            // v ovladani (napr. kdyz nova obrazovka hned zpracuje kliknuti Zpet).
            foreach (Control c in oldScreens)
            {
                AppScreen gone = c as AppScreen;
                if (gone != null)
                {
                    gone.LeaveScreen();
                }
                c.Dispose();
            }

            // Tlacitko Zpet se ukazuje vzdy, kdyz je kam se vracet.
            bool showBack = _stack.Count > 0;
            if (screen != null)
            {
                screen.Dock = DockStyle.Fill;
                Controls.Add(screen);
                screen.ShowInWindow(this, showBack);
                screen.SetSettingsPanel(_settings);
            }
            ResumeLayout(true);
            Invalidate(true);

            _screen = screen;
        }
        finally
        {
            // Ochrana proti dvojimu kliknuti plati jen behem samotne vymeny.
            _navigating = false;
            if (screen != null && screen.IsHandleCreated)
            {
                screen.Invalidate(true);
            }
        }
    }

    /// <summary>Prijde na obrazovku a zapamatuje si, odkud se ma Zpet vracet.</summary>
    public void Push(AppScreen next)
    {
        if (_screen != null)
        {
            _stack.Add(ScreenKey(_screen));
        }
        Swap(next);
    }

    /// <summary>
    /// Vratit se na predchozi obrazovku (tlacitko Zpet / mys / Alt+\u2190).
    /// Ze zasobniku se jen cte - Zpet tak vzdy vraci tam, odkud uzivatel prisel.
    /// </summary>
    public void GoBack()
    {
        if (_navigating || _stack.Count == 0) return;
        string name = _stack[_stack.Count - 1];
        _stack.RemoveAt(_stack.Count - 1);
        Swap(CreateScreen(name));
    }

    /// <summary>Nazev obrazovky pro zasobnik Zpet (test si pamatuje i svuj obsah).</summary>
    private static string ScreenKey(AppScreen screen)
    {
        if (screen is StartScreen) return "start";
        if (screen is CzechTopicsForm) return "cesky";
        if (screen is ChemistryTopicsForm) return "chemie";
        if (screen is MathTopicsForm) return "matika";
        if (screen is PhysicsTopicsForm) return "fyzika";
        if (screen is HistoryTopicsForm) return "dejepis";
        if (screen is GeographyTopicsForm) return "zemepis";
        if (screen is SlovesneTridyScreen) return "tridy";
        if (screen is PravopisInfoScreen) return "pravopis";
        if (screen is PravopisQuizScreen) return "pravopis-test";

        // Ucebni stranky a testy vsech okruhu.
        LessonInfoScreen info = screen as LessonInfoScreen;
        if (info != null) return "info:" + info.Topic.Title;
        StepStudyScreen step = screen as StepStudyScreen;
        if (step != null) return "step:" + step.Topic.Title;
        LessonQuizScreen quiz = screen as LessonQuizScreen;
        if (quiz != null) return "quiz:" + quiz.Topic.Title;
        return "start";
    }

    /// <summary>Vymeni obrazovku bez pridani do historie (napr. novy test z vysledku).</summary>
    public void SwapExternal(AppScreen screen)
    {
        Swap(screen);
    }

    /// <summary>
    /// Po zmene vzhledu (svetly/tmavy rezim, velikost pisma) prekresli okno
    /// i vsechny obrazovky, ktere v nem jsou.
    /// </summary>
    public void RefreshTheme()
    {
        BackColor = Theme.BackgroundTop;
        Invalidate(true);
        Update();
        foreach (Control c in Controls)
        {
            if (c != null && !c.IsDisposed && !(c is ThemeSettingsOverlay))
            {
                c.Invalidate(true);
            }
        }
    }

    /// <summary>Je otevrene nastaveni? Panel si okno zapamatuje pri otevreni.</summary>
    public bool SettingsOpen
    {
        get { return _settings != null && !_settings.IsDisposed; }
    }

    /// <summary>Panel nastaveni se zaregistruje do okna (a pri zavreni odregistruje).</summary>
    public void RegisterSettings(ThemeSettingsOverlay overlay)
    {
        _settings = overlay;
        if (_screen != null)
        {
            _screen.SetSettingsPanel(overlay);
        }
    }

    /// <summary>Zapise obrazovce, jestli je otevrene nastaveni - obrazovky pak neprijimaji kliknuti.</summary>
    public void MarkSettingsShown(bool shown)
    {
        if (_screen != null)
        {
            _screen.SetSettingsShown(shown);
            if (!shown)
            {
                _screen.SetSettingsPanel(null);
            }
        }
    }

    /// <summary>Otevre panel nastaveni nad aktualni obrazovkou.</summary>
    public bool OpenSettings()
    {
        return ThemeSettingsOverlay.OpenIn(this);
    }

    /// <summary>Zavre panel nastaveni.</summary>
    public bool CloseSettings()
    {
        ThemeSettingsOverlay overlay = _settings;
        if (overlay == null || overlay.IsDisposed) return false;
        overlay.ClosePanel();
        return true;
    }

    /// <summary>Vytvori obrazovku podle nazvu (pro tlacitko Zpet).</summary>
    private static AppScreen CreateScreen(string name)
    {
        if (name == "cesky") return new CzechTopicsForm();
        if (name == "chemie") return new ChemistryTopicsForm();
        if (name == "matika") return new MathTopicsForm();
        if (name == "fyzika") return new PhysicsTopicsForm();
        if (name == "dejepis") return new HistoryTopicsForm();
        if (name == "zemepis") return new GeographyTopicsForm();
        if (name == "tridy") return new SlovesneTridyScreen();
        if (name == "pravopis") return new PravopisInfoScreen();
        if (name == "pravopis-test") return new PravopisQuizScreen();
        if (name != null && name.StartsWith("info:", StringComparison.Ordinal))
        {
            LessonTopic topic = LessonCatalog.Find(name.Substring(5));
            if (topic != null) return new LessonInfoScreen(topic);
        }
        if (name != null && name.StartsWith("quiz:", StringComparison.Ordinal))
        {
            LessonTopic topic = LessonCatalog.Find(name.Substring(5));
            if (topic != null) return new LessonQuizScreen(topic);
        }
        if (name == "start") return new StartScreen();
        if ((name != null && name.StartsWith("study:", StringComparison.Ordinal)) ||
            (name != null && name.StartsWith("step:", StringComparison.Ordinal)))
        {
            int cut = name.StartsWith("study:", StringComparison.Ordinal) ? 6 : 5;
            LessonTopic topic = LessonCatalog.Find(name.Substring(cut));
            if (topic != null) return new StepStudyScreen(topic);
        }
        if (name != null && name.StartsWith("salt:", StringComparison.Ordinal))
        {
            LessonTopic topic = LessonCatalog.Find(name.Substring(5));
            // Soli jsou taky krok za krokem - otevrou se stejnou obrazovkou.
            if (topic != null) return new StepStudyScreen(topic);
        }
        return new StartScreen();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.XButton1)
        {
            GoBack();
        }
    }

    // Panel nastaveni je kresleny obrazovkou, proto mys obsluhuje okno a predava ji panelu.
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        ThemeSettingsOverlay overlay = _settings;
        if (overlay != null && !overlay.IsDisposed)
        {
            bool inside = ClientRectangle.Contains(e.Location);
            overlay.MouseAt(e.Location, inside);
            Cursor = inside && overlay.HitClickableAt(e.Location) ? Cursors.Hand : Cursors.Default;
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        ThemeSettingsOverlay overlay = _settings;
        if (overlay != null && !overlay.IsDisposed)
        {
            overlay.MouseAt(Point.Empty, false);
            Cursor = Cursors.Default;
        }
    }

    // Obrazovka dostava kliknuti jen tehdy, kdyz panel nastaveni neni otevreny.
    // Otevreny panel je nad ni, proto klik zpracuje okno primo.
    protected override void OnMouseUp(MouseEventArgs e)
    {
        ThemeSettingsOverlay overlay = _settings;
        if (overlay != null && !overlay.IsDisposed)
        {
            if (e.Button == MouseButtons.Left)
            {
                overlay.ClickAt(e.Location);
            }
            return;
        }
        base.OnMouseUp(e);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Alt | Keys.Left))
        {
            GoBack();
            return true;
        }
        // Ctrl+, otevre (nebo zavre) nastaveni jako v jinych aplikacich.
        if (keyData == (Keys.Control | Keys.Oemcomma) || keyData == (Keys.Control | Keys.Decimal))
        {
            if (SettingsOpen)
            {
                CloseSettings();
            }
            else
            {
                OpenSettings();
            }
            return true;
        }
        if (keyData == (Keys.Control | Keys.K))
        {
            if (SettingsOpen)
            {
                CloseSettings();
            }
            else
            {
                OpenSettings();
            }
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using (var brush = new LinearGradientBrush(
            ClientRectangle, Theme.WindowTop, Theme.WindowBottom, LinearGradientMode.Vertical))
        {
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
    }

    public static GraphicsPath RoundedRectF(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        float d = radius * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static GraphicsPath RoundedRect(Rectangle r, float radius)
    {
        var p = new GraphicsPath();
        float d = radius * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    /// <summary>
    /// Vzdalenost bodu od stredu plochy - pomocna pro kresleni kulateho okna.
    /// </summary>
    private static double Distance(PointF p)
    {
        return Math.Sqrt(p.X * p.X + p.Y * p.Y);
    }
}

/// <summary>Barvy, ktere pouzivaji vsechny obrazovky.</summary>
public static class AppColors
{
    public static Color BackgroundTop { get { return Theme.BackgroundTop; } }
    public static Color BackgroundBottom { get { return Theme.BackgroundBottom; } }
    public static readonly Color AccentTop = Color.FromArgb(118, 162, 255);
    public static readonly Color AccentBottom = Color.FromArgb(70, 116, 236);
    public static Color AccentSoft { get { return Theme.AccentSoft; } }
    public static Color Card { get { return Theme.Card; } }
    public static Color CardBorder { get { return Theme.CardBorder; } }
    public static Color Title { get { return Theme.Title; } }
    public static Color Subtitle { get { return Theme.Subtitle; } }
    public static Color Body { get { return Theme.Body; } }
    public static readonly Color GreenTop = Color.FromArgb(86, 214, 158);
    public static readonly Color GreenBottom = Color.FromArgb(28, 168, 113);
    public static readonly Color OrangeTop = Color.FromArgb(255, 190, 96);
    public static readonly Color OrangeBottom = Color.FromArgb(236, 143, 40);
    public static readonly Color VioletTop = Color.FromArgb(164, 140, 250);
    public static readonly Color VioletBottom = Color.FromArgb(112, 80, 214);
    public static readonly Color RoseTop = Color.FromArgb(250, 150, 190);
    public static readonly Color RoseBottom = Color.FromArgb(214, 70, 140);
    public static readonly Color TurquoiseTop = Color.FromArgb(100, 210, 220);
    public static readonly Color TurquoiseBottom = Color.FromArgb(30, 148, 178);
    public static readonly Color Correct = Color.FromArgb(22, 150, 98);
    public static readonly Color Wrong = Color.FromArgb(214, 70, 86);
    public static Color CorrectSoft { get { return Theme.CorrectSoft; } }
    public static Color WrongSoft { get { return Theme.WrongSoft; } }
    public static Color SoftHover { get { return Theme.SoftHover; } }
    public static Color Shadow { get { return Theme.Shadow; } }
}

/// <summary>
/// Male pomocne vypocty pro plynule animace. Vsechny prechody (hover, tlacitka,
/// karty) pouzivaji stejne "ease-out", takze pohyb je pohodlny a nerazantny.
/// </summary>
public static class Ease
{
    /// <summary>Zpomaleny konec: rychly rozjezd, jemne dojeti. Vstup i vystup 0..1.</summary>
    public static float Out(float t)
    {
        if (t <= 0f) return 0f;
        if (t >= 1f) return 1f;
        float inv = 1f - t;
        return 1f - inv * inv * inv;
    }

    /// <summary>Posun jedne hodnoty smerem k cilove o dany krok; nikdy neprekroci cil.</summary>
    public static float Approach(float value, float target, float step)
    {
        if (value < target)
        {
            value += step;
            return value > target ? target : value;
        }
        value -= step;
        return value < target ? target : value;
    }

    /// <summary>Jemny "nabit" efekt: krivka 0..1 s kratkym rozkmitem na zacatku.</summary>
    public static float Bounce(float t)
    {
        if (t <= 0f) return 0f;
        if (t >= 1f) return 1f;
        float c = 1.70158f;
        float u = t - 1f;
        return u * u * ((c + 1f) * u + c) + 1f;
    }

    /// <summary>Plynule prolnuti dvou barev (0 = prvni, 1 = druha).</summary>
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
/// Zaklad kazde obrazovky. Kresli pozadi, hlavicku a - jen kdyz je kam se vracet -
/// tlacitko Zpet vlevo nahore. Tlacitko je soucasti obrazovky, takze se da
/// obrazovka vyfotografovat i mimo okno.
/// </summary>
public abstract class AppScreen : Control
{
    // Rychle a bezpecne zjisteni otevreneho panelu nastaveni. Sesity ovladacich
    // prvku okna se v PowerShellu nemaji prochazet - zacyklily by se a spadly.
    private bool _settingsShown;
    private ThemeSettingsOverlay _panelOverlay;

    /// <summary>Okno si sem zapise otevreny panel nastaveni (nebo null, kdyz neni).</summary>
    public void SetSettingsPanel(ThemeSettingsOverlay overlay)
    {
        _panelOverlay = overlay;
        _settingsShown = overlay != null && !overlay.IsDisposed;
    }

    /// <summary>Okno si sem zapise, jestli je otevrene nastaveni (nebo null, kdyz neni).</summary>
    public void SetSettingsShown(bool shown)
    {
        _settingsShown = shown;
    }

    // Plynule hodnoty pro vsechny "jede se pres to mysi" efekty (0 = klid, 1 = plny efekt).
    private bool _backHover;
    private float _backGlow;
    private bool _settingsHover;
    private float _settingsGlow;

    /// <summary>Tlacitko Zpet ma plynule rozsviceni i stin misto skoku.</summary>
    protected float BackGlow
    {
        get { return _backGlow; }
    }

    protected bool BackVisible;      // tlacitko je na obrazovce videt
    private StartForm _host;         // okno, ve kterem obrazovka je (nastavi ShowInWindow)

    protected AppScreen()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = AppColors.BackgroundTop;
    }

    /// <summary>Okno, ve kterem obrazovka je - zjisti se vzdy z rodice.</summary>
    public StartForm Host
    {
        get
        {
            return _host;
        }
    }

    /// <summary>Okno, ve kterem obrazovka je (nastavi se pri vlozeni do okna).</summary>
    public void ShowInWindow(StartForm host, bool showBackButton)
    {
        _host = host;
        BackVisible = showBackButton;
        OnShownInWindow();
    }

    /// <summary>Volano po vlozeni do okna - obrazovka si tu pripravi svuj obsah.</summary>
    protected virtual void OnShownInWindow()
    {
    }

    /// <summary>Volano pred zlikvidovanim obrazovky - tu se zastavi casovace a animace.</summary>
    protected virtual void OnLeavingScreen()
    {
    }

    /// <summary>Zastavi casovace a animace, aby po vymene obrazovky nic nebezelo naprazdno.</summary>
    public void LeaveScreen()
    {
        OnLeavingScreen();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            OnLeavingScreen();
        }
        base.Dispose(disposing);
    }

    public static readonly Rectangle BackRect = new Rectangle(18, 18, 128, 44);

    /// <summary>Tlacitko nastaveni (ozubene kolecko) vpravo nahore - je na kazde obrazovce.</summary>
    public static readonly Rectangle SettingsRect = new Rectangle(0, 18, 44, 44);

    /// <summary>Poloha tlacitka nastaveni podle sirky obrazovky.</summary>
    public static Rectangle SettingsButtonRect(int width)
    {
        return new Rectangle(Math.Max(16, width - 26 - 44), 18, 44, 44);
    }

    /// <summary>Tlacitko Zpet se kresli i prijima kliknuti jen kdyz ho obrazovka ma.</summary>
    protected bool BackShown
    {
        get { return BackVisible && Host != null; }
    }

    /// <summary>Je otevrene nastaveni? Obrazovka pak kresli jen sebe (nastaveni je zvedeno nad ni).</summary>
    protected bool SettingsOverlayOpen
    {
        get { return SettingsOpen; }
    }

    protected abstract string HeaderTitle { get; }
    protected abstract string HeaderSubtitle { get; }

    /// <summary>Zacatek obsahu pod hlavickou - potomci si podle nej rozvrzi prvky.</summary>
    protected int ContentTop
    {
        get { return 136; }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // Jemny svisly prechod pres celou plochu obrazovky.
        using (var brush = new LinearGradientBrush(
            ClientRectangle, AppColors.BackgroundTop, AppColors.BackgroundBottom, LinearGradientMode.Vertical))
        {
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        if (BackShown)
        {
            PaintBackButton(g);
        }
        if (!SettingsOpen)
        {
            PaintSettingsButton(g, SettingsButtonRect(Width));
        }
        PaintHeader(g);
        // Obsah obrazovky kresleny obrazovkou samou (karty, okruhy...) musi byt
        // nad hlavickou, jinak by se pri prekresleni ztratil.
        OnPaintContent(g);
    }

    /// <summary>
    /// Kresleni obrazovky vcetne panelu nastaveni. Panel se kresli az po obsahu
    /// obrazovky, takze je vzdy nad nim (snimek okna ho taky zachyti).
    /// </summary>
    public static void PaintComplete(AppScreen screen, Graphics g, Rectangle bounds)
    {
        var args = new PaintEventArgs(g, bounds);
        screen.OnPaintBackground(args);
        screen.OnPaint(args);
        ThemeSettingsOverlay overlay = screen.Overlay;
        if (overlay != null)
        {
            overlay.PaintOnto(g, bounds);
        }
    }

    /// <summary>Obsah obrazovky kresleny nad hlavickou (volitelne).</summary>
    protected virtual void OnPaintContent(Graphics g)
    {
    }

    /// <summary>Kresleni panelu nastaveni pres obrazovku (s pruhlednym pozadim).</summary>
    public void PaintOverlayOnto(Graphics g, Rectangle bounds)
    {
        ThemeSettingsOverlay overlay = Overlay;
        if (overlay != null)
        {
            overlay.PaintOnto(g, bounds);
        }
    }

    internal ThemeSettingsOverlay Overlay
    {
        get { return _panelOverlay; }
    }

    protected virtual void PaintHeader(Graphics g)
    {
        // Hlavicka se nikdy nesmi vlezt do tlacitka nastaveni vpravo nahore.
        float maxTitle = Math.Max(160f, Width - SettingsButtonRect(Width).Left - 60);
        using (var titleFont = Fonts.Bold(28f))
        using (var subFont = Fonts.Regular(15f))
        using (var titleBrush = new SolidBrush(AppColors.Title))
        using (var subBrush = new SolidBrush(AppColors.Subtitle))
        {
            string title = TileGridScreen.WrapText(g, HeaderTitle, titleFont, maxTitle);
            string[] titleLines = title.Split('\n');
            float lineHeight = titleFont.GetHeight(g);
            // Dlouhy nazev obrazovky se vejde na dva radky, podtitulek se posune pod nej.
            int shown = Math.Min(2, titleLines.Length);
            string titleText = string.Join("\n", titleLines, 0, shown);
            float titleHeight = lineHeight * shown;
            float titleTop = shown == 1 ? 74f : 62f;
            g.DrawString(titleText, titleFont, titleBrush, new RectangleF(42f, titleTop, maxTitle, titleHeight + 4f));
            g.DrawString(HeaderSubtitle, subFont, subBrush,
                new PointF(42f, titleTop + titleHeight - lineHeight + 38f));
        }
    }

    /// <summary>Klikatelne ozubene kolecko vpravo nahore - otevira nastaveni.</summary>
    private void PaintSettingsButton(Graphics g, Rectangle rect)
    {
        float glow = _settingsGlow;
        int shadowAlpha = (int)(18 + 10 * glow);
        int borderAlpha = (int)(210 + 20 * glow);
        using (var shadow = new SolidBrush(Color.FromArgb(shadowAlpha, AppColors.Shadow)))
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(rect.X, rect.Y + 3 + (int)(glow * 2f), rect.Width, rect.Height), 22f))
        {
            g.FillPath(shadow, shadowPath);
        }
        using (var fill = new SolidBrush(Ease.Mix(Theme.ButtonFill, Theme.ButtonFillHover, glow)))
        using (var border = new Pen(Ease.Mix(Theme.ButtonBorder, Theme.ButtonBorderHover, glow), 1f))
        using (var path = StartForm.RoundedRect(rect, 22f))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }
        PaintGear(g, new RectangleF(rect.X + rect.Width / 2f - 11f, rect.Y + rect.Height / 2f - 11f, 22f, 22f),
            Ease.Mix(AppColors.Subtitle, AppColors.AccentBottom, glow));
    }

    /// <summary>Jednoducha ozubena ikona - osm zoubku kolem kolecka.</summary>
    public static void PaintGear(Graphics g, RectangleF r, Color color)
    {
        float cx = r.X + r.Width / 2f;
        float cy = r.Y + r.Height / 2f;
        float outer = r.Width * 0.48f;
        float inner = r.Width * 0.36f;
        float tooth = r.Width * 0.16f;
        using (var brush = new SolidBrush(color))
        using (var path = new GraphicsPath())
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = (float)(i * Math.PI / 4.0);
                float x = cx + (float)Math.Cos(angle) * outer;
                float y = cy + (float)Math.Sin(angle) * outer;
                path.AddEllipse(x - tooth / 2f, y - tooth / 2f, tooth, tooth);
            }
            g.FillPath(brush, path);
            g.FillEllipse(brush, cx - inner / 2f, cy - inner / 2f, inner, inner);
        }
        using (var hole = new SolidBrush(Theme.Card))
        {
            g.FillEllipse(hole, cx - r.Width * 0.11f, cy - r.Width * 0.11f, r.Width * 0.22f, r.Width * 0.22f);
        }
    }

    // Panel nastaveni je kresleny obrazovkou, ne ovladacim prvkem v okne, protoze
    // tak je vzdy nad obrazovkou a snimek okna ho zachyti i v testech.
    // Zvyrazneni: tlacitko je videt vzdy; pri otevrenem nastaveni uz ne.
    public static Rectangle VisibleSettingsRect(int width)
    {
        return SettingsButtonRect(width);
    }

    /// <summary>Poloha tlacitka Zpet - je stejna na vsech obrazovkach.</summary>
    public static Rectangle BackButtonRect()
    {
        return BackRect;
    }

    /// <summary>Otevre nastaveni (nebo ho zavre, kdyz je otevrene) - zkratka pro obrazovky.</summary>
    public void ToggleSettings()
    {
        ThemeSettingsOverlay.ToggleIn(Host);
    }

    public bool SettingsOpen
    {
        get { return _settingsShown; }
    }

    private void PaintBackButton(Graphics g)
    {
        var rect = BackRect;
        float glow = _backGlow;
        int shadowAlpha = (int)(18 + 10 * glow);
        int borderAlpha = (int)(210 + 20 * glow);
        using (var shadow = new SolidBrush(Color.FromArgb(shadowAlpha, AppColors.Shadow)))
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(rect.X, rect.Y + 3 + (int)(glow * 2f), rect.Width, rect.Height), 22f))
        {
            g.FillPath(shadow, shadowPath);
        }
        using (var fill = new SolidBrush(Ease.Mix(Theme.ButtonFill, Theme.ButtonFillHover, glow)))
        using (var border = new Pen(Ease.Mix(Theme.ButtonBorder, Theme.ButtonBorderHover, glow), 1f))
        using (var font = Fonts.Bold(16f))
        using (var arrowFont = Fonts.Regular(17f))
        using (var textBrush = new SolidBrush(AppColors.AccentBottom))
        {
            using (var path = StartForm.RoundedRect(rect, 22f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            float dx = glow * 1.5f;
            g.DrawString("\u2190", arrowFont, textBrush, new PointF(32f + dx, 21f));
            g.DrawString("Zp\u011Bt", font, textBrush, new PointF(60f + dx, 22f));
        }
    }

    /// <summary>Jemna karta se stinem - zakladni stavebni prvek noveho vzhledu.</summary>
    public static void PaintCard(Graphics g, Rectangle rect, float radius, Color fill, Color border, int shadowAlpha)
    {
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(rect.X + 2, rect.Y + 6, rect.Width - 4, rect.Height), radius))
        using (var shadowBrush = new SolidBrush(Color.FromArgb(shadowAlpha, AppColors.Shadow)))
        using (var path = StartForm.RoundedRect(rect, radius))
        using (var fillBrush = new SolidBrush(fill))
        using (var borderPen = new Pen(border, 1.2f))
        {
            g.FillPath(shadowBrush, shadowPath);
            g.FillPath(fillBrush, path);
            g.DrawPath(borderPen, path);
        }
    }

    /// <summary>
    /// Jednotne tlastitko: modre s bilym textem (primary) nebo bile s modrym textem
    /// a jemnym okrajem. Stin dava tlacitku hloubku.
    /// </summary>
    public static void PaintActionButton(Graphics g, Rectangle rect, string text, bool primary)
    {
        PaintActionButton(g, rect, text, primary, 0f);
    }

    /// <summary>
    /// Stejne tlacitko s plynulym "nadvzdusenim" pri prejeti mysi (hover 0..1).
    /// Tlacitko se jemne zvedne, stin ztmavne a text se posune nahoru - zadny skok.
    /// </summary>
    public static void PaintActionButton(Graphics g, Rectangle rect, string text, bool primary, float hover)
    {
        if (hover < 0f) hover = 0f;
        if (hover > 1f) hover = 1f;
        int lift = (int)(hover * 3f);
        var body = new Rectangle(rect.X, rect.Y - lift, rect.Width, rect.Height);
        float radius = rect.Height / 2f;
        int shadowDrop = 8 + (int)(hover * 3f);
        int shadowAlpha = (primary ? 62 : 16) + (int)(hover * (primary ? 30 : 16));
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(body.X + 2, body.Y + shadowDrop, body.Width - 4, body.Height), radius))
        using (var shadow = new SolidBrush(Color.FromArgb(shadowAlpha, primary ? AppColors.AccentBottom : AppColors.Shadow)))
        {
            g.FillPath(shadow, shadowPath);
        }
        using (var path = StartForm.RoundedRect(body, radius))
        {
            if (primary)
            {
                Color topColor = Ease.Mix(AppColors.AccentTop, Color.FromArgb(134, 172, 255), hover);
                Color bottomColor = Ease.Mix(AppColors.AccentBottom, Color.FromArgb(84, 128, 246), hover);
                using (var fill = new LinearGradientBrush(body, topColor, bottomColor, LinearGradientMode.Vertical))
                {
                    g.FillPath(fill, path);
                }
                using (var edge = new Pen(Color.FromArgb(90, Color.White), 1.4f))
                {
                    g.DrawPath(edge, path);
                }
            }
            else
            {
                using (var fill = new SolidBrush(Ease.Mix(Theme.ButtonFill, Theme.ButtonFillHover, hover)))
                using (var border = new Pen(Ease.Mix(Theme.ButtonBorder, Theme.ButtonBorderHover, hover), 1.4f))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(border, path);
                }
            }
        }
        using (var font = Fonts.Bold(17f))
        using (var brush = new SolidBrush(primary ? Color.White : AppColors.AccentBottom))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString(text, font, brush, body, format);
        }
    }

    /// <summary>
    /// Segmentovy pruh pokroku: tolik dilku, kolik je otazek. Zodpovezene jsou
    /// vyplnene, aktualni je zvyraznena, ostatni zustavaji svetle.
    /// </summary>
    public static void PaintProgressBar(Graphics g, Rectangle rect, int count, int current, int[] answers)
    {
        PaintProgressBar(g, rect, count, current, answers, AppColors.AccentTop, AppColors.AccentBottom);
    }

    /// <summary>Stejny pruh pokroku, ale v barvach daneho okruhu.</summary>
    public static void PaintProgressBar(Graphics g, Rectangle rect, int count, int current, int[] answers, Color top, Color bottom)
    {
        if (count <= 0) return;
        float gap = 4f;
        float width = (rect.Width - gap * (count - 1)) / count;
        for (int i = 0; i < count; i++)
        {
            var segment = new RectangleF(rect.X + i * (width + gap), rect.Y, width, rect.Height);
            Color fill;
            if (i == current)
            {
                fill = bottom;
            }
            else if (answers != null && i < answers.Length && answers[i] >= 0)
            {
                fill = Color.FromArgb(150, top);
            }
            else
            {
                fill = Theme.Track;
            }
            using (var path = StartForm.RoundedRectF(segment, rect.Height / 2f))
            using (var brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }
        }
    }

    /// <summary>Kreslene "kolecko" s ikonou (tuzka, spravne, spatne).</summary>
    public static void PaintBadge(Graphics g, Rectangle rect, Color fill, string mark, Color markColor, float fontSize)
    {
        using (var brush = new SolidBrush(fill))
        {
            g.FillEllipse(brush, rect);
        }
        using (var font = Fonts.Bold(fontSize))
        using (var textBrush = new SolidBrush(markColor))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString(mark, font, textBrush, rect, format);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.Button == MouseButtons.None)
        {
            bool hover = BackShown && BackRect.Contains(e.Location);
            if (hover != _backHover)
            {
                _backHover = hover;
            }
            bool gear = SettingsButtonRect(Width).Contains(e.Location);
            if (gear != _settingsHover)
            {
                _settingsHover = gear;
            }
        }
        Cursor = IsHot(e.Location) ? Cursors.Hand : Cursors.Default;
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _backHover = false;
        _settingsHover = false;
        Cursor = Cursors.Default;
    }

    /// <summary>
    /// Jemny casovac pro vsechny obrazovky: plynule posouva hover efekty k cili.
    /// Kdyz se nic nehybe, casovac prestane kreslit, aby nic nebezelo naprazdno.
    /// </summary>
    protected void AnimateBaseHover()
    {
        bool moved = false;
        float target = (_backHover && BackShown) ? 1f : 0f;
        if (Math.Abs(_backGlow - target) >= 0.01f)
        {
            _backGlow = Ease.Approach(_backGlow, target, 0.16f);
            moved = true;
            Invalidate(BackRect);
        }
        else
        {
            _backGlow = target;
        }
        float gearTarget = _settingsHover ? 1f : 0f;
        if (Math.Abs(_settingsGlow - gearTarget) >= 0.01f)
        {
            _settingsGlow = Ease.Approach(_settingsGlow, gearTarget, 0.18f);
            moved = true;
            Invalidate(SettingsButtonRect(Width));
        }
        else
        {
            _settingsGlow = gearTarget;
        }
        if (moved)
        {
            // Uzitkovy casovac obrazovky se spusti znovu, aby efekt plynule dobehl.
            StartHoverTimer();
        }
    }

    /// <summary>
    /// Obrazovky maji vlastni casovac. Zaklad ho najde podle nazvu pole
    /// "timer", "animTimer" nebo "hoverTimer" a znovu ho spusti, kdyz se hover meni.
    /// </summary>
    private void StartHoverTimer()
    {
        string[] names = { "timer", "animTimer", "hoverTimer", "introTimer" };
        for (int i = 0; i < names.Length; i++)
        {
            System.Reflection.FieldInfo field = GetType().GetField(names[i],
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field == null) continue;
            Timer timer = field.GetValue(this) as Timer;
            if (timer != null)
            {
                timer.Start();
                return;
            }
        }
    }

    /// <summary>Je nad klikatelnym prvkem (tlacitko Zpet, karta, dlazdice)?</summary>
    protected virtual bool IsHot(Point p)
    {
        return SettingsButtonRect(Width).Contains(p) || (BackShown && BackRect.Contains(p));
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        if (SettingsButtonRect(Width).Contains(e.Location))
        {
            ToggleSettings();
            return;
        }
        if (SettingsOpen) return;
        if (BackShown && BackRect.Contains(e.Location))
        {
            StartForm form = Host;
            if (form != null)
            {
                form.GoBack();
            }
        }
    }
}

/// <summary>Obrazky moznosti - obrazek predmetu kresleny v GDI+.</summary>
public enum SubjectIcon
{
    Czech,
    Chemistry,
    Math,
    Physics,
    Biology,
    Geography,
    History,
    Settings,
    Pencil
}

/// <summary>Jedna dlazdice: nazev, popis, obrazek a barvy.</summary>
public sealed class TileOption
{
    private readonly string _title;
    private readonly string _description;
    private readonly SubjectIcon _icon;
    private readonly Color _top;
    private readonly Color _bottom;

    public TileOption(string title, string description, SubjectIcon icon, Color top, Color bottom)
    {
        _title = title;
        _description = description;
        _icon = icon;
        _top = top;
        _bottom = bottom;
    }

    public string Title { get { return _title; } }
    public string Description { get { return _description; } }
    public SubjectIcon Icon { get { return _icon; } }
    public Color Top { get { return _top; } }
    public Color Bottom { get { return _bottom; } }
}

/// <summary>
/// Obrazovka s mrizkou dlazdic. Dlazdice jsou male zaoblene ctverce s obrazkem,
/// nazvem a kratkym popisem. Kliknuti na dlazdici muze podtrida prepsat
/// (napr. otevrit ucebni stranku).
/// </summary>
public class TileGridScreen : AppScreen
{
    private readonly TileOption[] _items;
    private readonly int _columns;
    private readonly int _tileSize;
    private readonly int _gap;
    private readonly string _title;
    private readonly string _subtitle;
    private readonly float[] _hover;
    private int _hoverIndex = -1;
    private Timer _hoverTimer;
    private float _gearGlow;
    private bool _gearHover;
    private Point _lastPoint;
    private bool _hasLastPoint;

    public TileGridScreen(string title, string subtitle, TileOption[] items,
                          int columns, int tileSize, int gap)
    {
        _title = title;
        _subtitle = subtitle;
        _items = items;
        _columns = columns;
        _tileSize = tileSize;
        _gap = gap;
        _hover = new float[items.Length];
    }

    protected override void OnShownInWindow()
    {
        _hoverTimer = new Timer();
        _hoverTimer.Interval = 16;
        _hoverTimer.Tick += delegate { HoverTick(); };
        _hoverTimer.Start();
    }

    protected override void OnLeavingScreen()
    {
        if (_hoverTimer != null)
        {
            _hoverTimer.Stop();
            _hoverTimer.Dispose();
            _hoverTimer = null;
        }
    }

    /// <summary>Plynule zvedani dlazdice pri prejeti mysi.</summary>
    private void HoverTick()
    {
        bool busy = false;
        bool gearMoved = AnimateGearGlow();
        for (int i = 0; i < _hover.Length; i++)
        {
            float target = (_hoverIndex == i) ? 1f : 0f;
            if (Math.Abs(_hover[i] - target) >= 0.01f)
            {
                _hover[i] = Ease.Approach(_hover[i], target, 0.15f);
                busy = true;
            }
            else if (_hover[i] != target)
            {
                _hover[i] = target;
            }
        }
        int before = (int)(BackGlow * 100f);
        AnimateBaseHover();
        if ((int)(BackGlow * 100f) != before) busy = true;
        if (busy || gearMoved)
        {
            Invalidate();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        _lastPoint = e.Location;
        _hasLastPoint = true;
        int hover = -1;
        for (int i = 0; i < _items.Length; i++)
        {
            if (TileBounds(i).Contains(e.Location))
            {
                hover = i;
                break;
            }
        }
        if (hover != _hoverIndex)
        {
            _hoverIndex = hover;
            Invalidate();
        }
        bool gear = SettingsButtonRect(Width).Contains(e.Location);
        if (gear != _gearHover)
        {
            _gearHover = gear;
            _gearGlow = 0f;
            _hoverTimer.Start();
        }
    }

    /// <summary>Jemne rozsviceni ozubeneho kolecka; vrati true, kdyz se jeste meni.</summary>
    private bool AnimateGearGlow()
    {
        if (!_hasLastPoint)
        {
            return false;
        }
        bool over = SettingsButtonRect(Width).Contains(_lastPoint);
        float target = over ? 1f : 0f;
        if (_gearGlow == target) return false;
        _gearGlow = Ease.Approach(_gearGlow, target, 0.18f);
        return true;
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (_hoverIndex != -1)
        {
            _hoverIndex = -1;
            Invalidate();
        }
        base.OnMouseLeave(e);
    }

    /// <summary>Otevres nastaveni z dlazdice "Nastaven\u00ED".</summary>
    public void OpenSettingsTile()
    {
        StartForm form = Host;
        if (form != null)
        {
            ThemeSettingsOverlay.OpenIn(form);
        }
    }

    public TileOption[] Items
    {
        get { return _items; }
    }

    protected override string HeaderTitle
    {
        get { return _title; }
    }

    protected override string HeaderSubtitle
    {
        get { return _subtitle; }
    }

    /// <summary>Kliknuti na dlazdici - zaklad nic nedela, podtrida tu muze neco otevrit.</summary>
    protected virtual void OnTileClick(int index)
    {
    }

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        for (int i = 0; i < _items.Length; i++)
        {
            if (TileBounds(i).Contains(p)) return true;
        }
        return false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        if (BackShown && BackRect.Contains(e.Location)) return;
        if (SettingsOpen) return;
        for (int i = 0; i < _items.Length; i++)
        {
            if (TileBounds(i).Contains(e.Location))
            {
                OnTileClick(i);
                return;
            }
        }
    }

    /// <summary>
    /// Vypocet polohy vsech dlazdic. Pocita se vzdy z aktualni velikosti okna,
    /// kazda rada se vycentruje a cela mrizka je uprostred volneho mista.
    /// </summary>
    public Rectangle[] AllTileBounds()
    {
        int count = _items.Length;
        var result = new Rectangle[count];
        if (count == 0 || Width <= 0 || Height <= 0) return result;

        int rows = (count + _columns - 1) / _columns;
        int topStart = ContentTop + 18;
        int freeHeight = Height - topStart - 24;
        int maxTileByHeight = (freeHeight - (rows - 1) * _gap) / rows;
        int size = Math.Max(80, Math.Min(_tileSize, maxTileByHeight));
        int gapV = rows > 1 ? Math.Max(12, Math.Min(_gap, Math.Max(12, (freeHeight - rows * size) / (rows - 1)))) : _gap;

        int totalHeight = rows * size + (rows - 1) * gapV;
        int top = topStart + Math.Max(0, (freeHeight - totalHeight) / 2);

        for (int i = 0; i < count; i++)
        {
            int row = i / _columns;
            int column = i % _columns;
            // Kazda rada stoji na stejne mrizce - sloupce jsou proto zarovnane
            // i kdyz ma posledni rada mene dlazdic.
            int rowLeft = (Width - (_columns * size + (_columns - 1) * _gap)) / 2;
            result[i] = new Rectangle(rowLeft + column * (size + _gap), top + row * (size + gapV), size, size);
        }
        return result;
    }

    /// <summary>Poloha jedne dlazdice.</summary>
    public Rectangle TileBounds(int index)
    {
        Rectangle[] all = AllTileBounds();
        if (index < 0 || index >= all.Length) return Rectangle.Empty;
        return all[index];
    }

    protected override void OnPaintContent(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        Rectangle[] all = AllTileBounds();
        for (int i = 0; i < all.Length; i++)
        {
            float hover = i < _hover.Length ? Ease.Out(_hover[i]) : 0f;
            PaintTile(g, _items[i], all[i], hover);
        }
    }

    protected virtual void PaintTile(Graphics g, TileOption item, Rectangle tile)
    {
        PaintTile(g, item, tile, 0f);
    }

    protected virtual void PaintTile(Graphics g, TileOption item, Rectangle tile, float hover)
    {
        int inner = Math.Min(tile.Width, tile.Height) - 16;
        float grow = 1f + 0.03f * hover;
        int side = (int)(inner * grow);
        int left = tile.X + (tile.Width - side) / 2;
        int top = tile.Y + (tile.Height - side) / 2 - 4 - (int)(hover * 7f);
        var rect = new Rectangle(left, top, side, side);
        float radius = side * 0.20f;

        int shadowAlpha = 30 + (int)(hover * 24f);
        int shadowDrop = 10 + (int)(hover * 8f);
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(rect.X + 2, rect.Y + shadowDrop, rect.Width - 4, rect.Height), radius))
        using (var shadowBrush = new SolidBrush(Color.FromArgb(shadowAlpha, AppColors.Shadow)))
        using (var path = StartForm.RoundedRect(rect, radius))
        using (var fill = new LinearGradientBrush(rect, item.Top, item.Bottom, LinearGradientMode.Vertical))
        using (var edge = new Pen(Color.FromArgb(90, Color.White), 1.4f))
        {
            g.FillPath(shadowBrush, shadowPath);
            g.FillPath(fill, path);
            g.DrawPath(edge, path);
        }

        // Jemny "lesk" nahore - svetlejsi pruh.
        using (var glossPath = StartForm.RoundedRect(new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height / 2), radius))
        using (var gloss = new LinearGradientBrush(
            new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2),
            Color.FromArgb(46, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.Vertical))
        {
            g.FillPath(gloss, glossPath);
        }

        var iconRect = new RectangleF(rect.X + 10, rect.Y + rect.Height * 0.08f, rect.Width - 20, rect.Height * 0.44f);
        SubjectIconPainter.Paint(g, item.Icon, iconRect);

        // Ikona, nazev i popis tvor\u00ED jeden svisle vycentrovany celek, takze
        // vsechny dlazdice maj\u00ED stejny rytmus i kdy\u017E maj\u00ED ruzne dlouhe nazvy.
        float titleSize = Math.Max(13f, Math.Min(22f, side * 0.115f));
        using (var titleFont = Fonts.FontAt(titleSize, FontStyle.Bold))
        using (var titleBrush = new SolidBrush(Color.White))
        using (var descFont = Fonts.FontAt(Math.Max(10f, Math.Min(14f, rect.Width * 0.075f)), FontStyle.Regular))
        {
            string wrapped = WrapText(g, item.Title, titleFont, rect.Width - 16);
            int lineCount = wrapped.Split('\n').Length;
            float oneLine = titleFont.GetHeight(g);
            // Kazda dlazdice ma rezervovane misto pro dva radky nazvu, takze popisy
            // pod nimi zacinaji ve vsech dlazdicich stejne vysoko.
            float titleHeight = oneLine * Math.Max(2, lineCount);

            float descHeight = 0f;
            string desc = "";
            if (item.Description.Length > 0)
            {
                desc = WrapText(g, item.Description, descFont, rect.Width - 20);
                descHeight = descFont.GetHeight(g) * desc.Split('\n').Length;
            }

            float textTop = rect.Y + rect.Height * 0.56f;
            float textHeight = titleHeight + (descHeight > 0f ? 4f + descHeight : 0f);
            float bottomRoom = rect.Bottom - 14f;
            if (textTop + textHeight > bottomRoom)
            {
                textTop = Math.Max(rect.Y + rect.Height * 0.48f, bottomRoom - textHeight);
            }

            using (var titleFormat = new StringFormat())
            {
                titleFormat.Alignment = StringAlignment.Center;
                titleFormat.LineAlignment = StringAlignment.Near;
                g.DrawString(wrapped, titleFont, titleBrush,
                    new RectangleF(rect.X + 8, textTop, rect.Width - 16, titleHeight + 4f), titleFormat);
            }

            if (desc.Length > 0)
            {
                using (var descBrush = new SolidBrush(Color.FromArgb(245, Color.White)))
                using (var format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Near;
                    g.DrawString(desc, descFont, descBrush,
                        new RectangleF(rect.X + 10, textTop + titleHeight + 4f, rect.Width - 20, descHeight + 4f), format);
                }
            }
        }
    }

    /// <summary>Popis karty se kresli od zadaneho bodu dolu (pod nazvem).</summary>
    public static void DrawCardDescription(Graphics g, string text, Rectangle rect, float top)
    {
        float available = rect.Bottom - 12f - top;
        if (available < 10f) return;

        float descSize = Math.Max(10f, Math.Min(14f, rect.Width * 0.075f));
        using (var descFont = Fonts.FontAt(descSize, FontStyle.Regular))
        {
            float lineHeight = descFont.GetHeight(g);
            int maxLines = Math.Max(1, (int)(available / lineHeight));
            string[] lines = WrapText(g, text, descFont, rect.Width - 20).Split('\n');
            if (lines.Length > maxLines)
            {
                lines[maxLines - 1] += "\u2026";
            }

            using (var descBrush = new SolidBrush(Color.FromArgb(245, Color.White)))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Near;
                var descRect = new RectangleF(rect.X + 10, top, rect.Width - 20, maxLines * lineHeight);
                g.DrawString(string.Join("\n", lines, 0, Math.Min(maxLines, lines.Length)),
                    descFont, descBrush, descRect, format);
            }
        }
    }

    /// <summary>Zalomit text po slovech na radky, ktere se vejdou do sirky.</summary>
    public static string WrapText(Graphics g, string text, Font font, float width)
    {
        string[] words = text.Split(' ');
        string line = "";
        var lines = new List<string>();
        for (int i = 0; i < words.Length; i++)
        {
            string candidate = line.Length == 0 ? words[i] : line + " " + words[i];
            if (g.MeasureString(candidate, font).Width > width && line.Length > 0)
            {
                lines.Add(line);
                line = words[i];
            }
            else
            {
                line = candidate;
            }
        }
        if (line.Length > 0)
        {
            lines.Add(line);
        }
        return string.Join("\n", lines.ToArray());
    }

    /// <summary>
    /// Zalomi i velmi dlouhe slovo, ktere se do karty nevejde cele - rozsekne ho
    /// na kousky, aby text nikdy nevytekl z karty (napr. v uzke karte).
    /// </summary>
    public static string WrapTextSafe(Graphics g, string text, Font font, float width)
    {
        string wrapped = WrapText(g, text, font, width);
        string[] lines = wrapped.Split('\n');
        var result = new List<string>();
        foreach (string source in lines)
        {
            string rest = source;
            while (rest.Length > 0 && g.MeasureString(rest, font).Width > width)
            {
                int cut = rest.Length - 1;
                while (cut > 1 && g.MeasureString(rest.Substring(0, cut), font).Width > width)
                {
                    cut--;
                }
                result.Add(rest.Substring(0, cut));
                rest = rest.Substring(cut).TrimStart();
            }
            if (rest.Length > 0)
            {
                result.Add(rest);
            }
        }
        return string.Join("\n", result.ToArray());
    }
}

/// <summary>
/// Obrazovka pro vyber uciva ceskeho jazyka pro devatou tridu.
/// Dlazdice jednotlivych okruhu vcetne slovesnych trid.
/// </summary>
public class CzechTopicsForm : TileGridScreen
{
    public const string SlovesneTridyTitle = "Slovesn\u00E9 t\u0159\u00EDdy";
    public const string PravopisTitle = "Pravopis i/y";

    public CzechTopicsForm()
        : base("\u010Cesk\u00FD jazyk",
               "U\u010Divo 9. t\u0159\u00EDdy \u2013 vyber si okruh a procvi\u010D si ho",
               CreateOptions(), 6, 210, 24)
    {
    }

    /// <summary>Dlazdice vsech okruhu cestiny v barvach svych lekci.</summary>
    public static TileOption[] CreateOptions()
    {
        LessonTopic[] topics = LessonCatalog.CzechTopics();
        var items = new TileOption[topics.Length];
        for (int i = 0; i < topics.Length; i++)
        {
            LessonTopic t = topics[i];
            items[i] = new TileOption(t.Title, ShortDescription(t.Title), SubjectIcon.Czech, t.Top, t.Bottom);
        }
        return items;
    }

    /// <summary>Kratky popis pod nazvem dlazdice.</summary>
    private static string ShortDescription(string title)
    {
        if (title == PravopisTitle) return "i/y, vyzkou\u0161et se a vysv\u011Btlen\u00ED";
        if (title == "Slovn\u00ED druhy") return "10 druh\u016F, ohebn\u00E9 a neohebn\u00E9";
        if (title == "V\u011Btn\u00E1 skladba") return "Podm\u011Bt, p\u0159\u00EDsudek, p\u0159edm\u011Bt";
        if (title == "Slovn\u00ED z\u00E1soba") return "Synonyma, antonyma, homonyma";
        if (title == "Tvaroslov\u00ED") return "Rod, \u010D\u00EDslo, p\u00E1d, vzory";
        if (title == "Souv\u011Bt\u00ED") return "Sou\u0159adn\u00E9, pod\u0159adn\u00E9, pom\u011Bry";
        if (title == "Pravidla pravopisu") return "Velk\u00E1 p\u00EDsmena, \u010D\u00E1rky, \u011B";
        if (title == "Liter\u00E1rn\u00ED teorie") return "\u017D\u00E1nry, tropy a figury";
        if (title == SlovesneTridyTitle) return "5 t\u0159\u00EDd a jejich vzory";
        if (title == "V\u011Btn\u00E9 \u010Dleny") return "Ot\u00E1zky v\u011Btn\u00FDch \u010Dlen\u016F";
        if (title == "Pravopisn\u00E1 cvi\u010Den\u00ED") return "Dopl\u0148ov\u00E1n\u00ED i/y a \u011B";
        if (title == "Podstatn\u00E1 jm\u00E9na") return "Druhy a sklo\u0148ov\u00E1n\u00ED";
        return "";
    }

    protected override void OnTileClick(int index)
    {
        string title = Items[index].Title;
        if (Host == null) return;
        LessonTopic topic = LessonCatalog.Find(title);
        if (topic != null)
        {
            Host.Push(new LessonInfoScreen(topic));
        }
    }
}

/// <summary>
/// Obrazovka pro vyber uciva chemie pro 9. tridu.
/// </summary>
public class ChemistryTopicsForm : TileGridScreen
{
    public ChemistryTopicsForm()
        : base("Chemie",
               "U\u010Divo 8. a 9. t\u0159\u00EDdy \u2013 vyber si okruh a procvi\u010D si ho",
               CreateOptions(), 5, 210, 24)
    {
    }

    public static TileOption[] CreateOptions()
    {
        LessonTopic[] topics = LessonCatalog.ChemistryTopics();
        var items = new TileOption[topics.Length];
        for (int i = 0; i < topics.Length; i++)
        {
            LessonTopic t = topics[i];
            items[i] = new TileOption(t.Title, ShortDescription(t.Title), SubjectIcon.Chemistry, t.Top, t.Bottom);
        }
        return items;
    }

    private static string ShortDescription(string title)
    {
        if (title == "Chemie \u2013 \u00FAvod") return "Co chemie zkoum\u00E1 a bezpe\u010Dnost";
        if (title == "Slo\u017Een\u00ED l\u00E1tky") return "Atomy, molekuly, prvky";
        if (title == "Prvky") return "Zna\u010Dky prvk\u016F a periodick\u00E1 tabulka";
        if (title == "Slou\u010Deniny") return "Oxidy, halovod\u00EDky";
        if (title == "N\u00E1zvoslov\u00ED") return "Oxidy, hydroxidy, kyseliny";
        if (title == "N\u00E1zvoslov\u00ED sol\u00ED") return "Chloridy, dusi\u010Dnany, s\u00EDrany";
        if (title == "Chemick\u00E9 reakce") return "Rovnice, slou\u010Den\u00ED, rozklad";
        if (title == "Kyseliny a z\u00E1sady") return "pH a indik\u00E1tory";
        if (title == "Sm\u011Bsi a roztoky") return "Homogenn\u00ED, heterogenn\u00ED";
        if (title == "Organick\u00E9 l\u00E1tky") return "Uhlovod\u00EDky, alkoholy, tuky";
        return "";
    }

    protected override void OnTileClick(int index)
    {
        string title = Items[index].Title;
        if (Host == null) return;
        LessonTopic topic = LessonCatalog.Find(title);
        if (topic != null)
        {
            Host.Push(new LessonInfoScreen(topic));
        }
    }
}

/// <summary>
/// Obrazovka pro vyber uciva matematiky pro 9. tridu.
/// </summary>
public class MathTopicsForm : TileGridScreen
{
    public MathTopicsForm()
        : base("Matematika",
               "U\u010Divo 9. t\u0159\u00EDdy \u2013 vyber si okruh a procvi\u010D si ho",
               CreateOptions(), 5, 210, 24)
    {
    }

    public static TileOption[] CreateOptions()
    {
        LessonTopic[] topics = LessonCatalog.MathTopics();
        var items = new TileOption[topics.Length];
        for (int i = 0; i < topics.Length; i++)
        {
            LessonTopic t = topics[i];
            items[i] = new TileOption(t.Title, ShortDescription(t.Title), SubjectIcon.Math, t.Top, t.Bottom);
        }
        return items;
    }

    private static string ShortDescription(string title)
    {
        if (title == "Line\u00E1rn\u00ED rovnice") return "Nezn\u00E1m\u00E1 x a \u00FApravy";
        if (title == "Procenta") return "Slevy, \u00FAroky, v\u00FDpo\u010Dty";
        if (title == "V\u00FDrazy a vzorce") return "Vzorce a rozklad";
        if (title == "Mocniny a odmocniny") return "Mocniny, odmocniny";
        if (title == "Funkce") return "P\u0159edpis, tabulka, graf";
        if (title == "Geometrie") return "Obvody a obsahy";
        if (title == "Pythagorova v\u011Bta") return "Pravo\u00FAhl\u00FD troj\u00FAheln\u00EDk";
        if (title == "Podobnost") return "Pom\u011Bry a m\u011B\u0159\u00EDtko";
        if (title == "Statistika") return "Pr\u016Fm\u011Br, medi\u00E1n, grafy";
        return "";
    }

    protected override void OnTileClick(int index)
    {
        string title = Items[index].Title;
        if (Host == null) return;
        LessonTopic topic = LessonCatalog.Find(title);
        if (topic != null)
        {
            Host.Push(new LessonInfoScreen(topic));
        }
    }
}

/// <summary>
/// Obrazovka pro vyber uciva fyziky pro 8. a 9. tridu.
/// </summary>
public class PhysicsTopicsForm : TileGridScreen
{
    public PhysicsTopicsForm()
        : base("Fyzika",
               "U\u010Divo 8. a 9. t\u0159\u00EDdy \u2013 vyber si okruh a procvi\u010D si ho",
               CreateOptions(), 5, 210, 24)
    {
    }

    public static TileOption[] CreateOptions()
    {
        LessonTopic[] topics = LessonCatalog.PhysicsTopics();
        var items = new TileOption[topics.Length];
        for (int i = 0; i < topics.Length; i++)
        {
            LessonTopic t = topics[i];
            items[i] = new TileOption(t.Title, ShortDescription(t.Title), SubjectIcon.Physics, t.Top, t.Bottom);
        }
        return items;
    }

    private static string ShortDescription(string title)
    {
        if (title == "Pohyb a s\u00EDla") return "Rychlost, dr\u00E1ha a Newtonovy z\u00E1kony";
        if (title == "Tlak a vztlak") return "Tlak, hydrostatika, Archim\u00E9des";
        if (title == "Pr\u00E1ce a energie") return "Pr\u00E1ce, v\u00FDkon, energie";
        if (title == "Elekt\u0159ina") return "N\u00E1boj, proud, nap\u011Bt\u00ED";
        if (title == "Elektrick\u00E9 obvody") return "S\u00E9rie, paraleln\u011B, pojistky";
        if (title == "Magnetismus") return "Magnety, pole, elektromagnet";
        if (title == "Vln\u011Bn\u00ED a zvuk") return "Frekvence, zvuk, echo";
        if (title == "Sv\u011Btlo a optika") return "Odraz, lom, \u010Do\u010Dky";
        if (title == "Astronomie") return "Planety, M\u011Bs\u00EDc, ro\u010Dn\u00ED obdob\u00ED";
        return "";
    }

    protected override void OnTileClick(int index)
    {
        string title = Items[index].Title;
        if (Host == null) return;
        LessonTopic topic = LessonCatalog.Find(title);
        if (topic != null)
        {
            Host.Push(new LessonInfoScreen(topic));
        }
    }
}

/// <summary>
/// Obrazovka pro vyber uciva dejepisu.
/// </summary>
public class HistoryTopicsForm : TileGridScreen
{
    public HistoryTopicsForm()
        : base("D\u011Bjepis",
               "Vyber si okruh d\u011Bjepisu a procvi\u010D si ho",
               CreateOptions(), 5, 210, 24)
    {
    }

    public static TileOption[] CreateOptions()
    {
        LessonTopic[] topics = LessonCatalog.HistoryTopics();
        var items = new TileOption[topics.Length];
        for (int i = 0; i < topics.Length; i++)
        {
            LessonTopic t = topics[i];
            items[i] = new TileOption(t.Title, ShortDescription(t.Title), SubjectIcon.History, t.Top, t.Bottom);
        }
        return items;
    }

    private static string ShortDescription(string title)
    {
        if (title == "Prav\u011Bk") return "Lovci, zem\u011Bd\u011Blci, doba kov\u016F";
        if (title == "Starov\u011Bk") return "Egypt, \u0159ecko, \u0159\u00EDm";
        if (title == "St\u0159edov\u011Bk") return "Ryt\u00ED\u0159i, hrady, husit\u00E9";
        if (title == "Novov\u011Bk") return "Z\u00E1mo\u0159sk\u00E9 plavby, revoluce";
        if (title == "1. sv\u011Btov\u00E1 v\u00E1lka") return "Z\u00E1kopy, 1918";
        if (title == "2. sv\u011Btov\u00E1 v\u00E1lka") return "Hitler, okupace, v\u00EDt\u011Bzstv\u00ED";
        if (title == "Studen\u00E1 v\u00E1lka") return "Atom, vesm\u00EDr, \u017Eelezn\u00E1 opona";
        if (title == "\u010Cesko 1918\u20131993") return "Republika, komunismus, d\u011Blen\u00ED";
        if (title == "Kultura a vyn\u00E1lezy") return "P\u00EDsmo, knihy, stroje";
        return "";
    }

    protected override void OnTileClick(int index)
    {
        string title = Items[index].Title;
        if (Host == null) return;
        LessonTopic topic = LessonCatalog.Find(title);
        if (topic != null)
        {
            Host.Push(new LessonInfoScreen(topic));
        }
    }
}

/// <summary>
/// Obrazovka pro vyber uciva zemepisu.
/// </summary>
public class GeographyTopicsForm : TileGridScreen
{
    public GeographyTopicsForm()
        : base("Zem\u011Bpis",
               "Vyber si okruh zem\u011Bpisu a procvi\u010D si ho",
               CreateOptions(), 5, 210, 24)
    {
    }

    public static TileOption[] CreateOptions()
    {
        LessonTopic[] topics = LessonCatalog.GeographyTopics();
        var items = new TileOption[topics.Length];
        for (int i = 0; i < topics.Length; i++)
        {
            LessonTopic t = topics[i];
            items[i] = new TileOption(t.Title, ShortDescription(t.Title), SubjectIcon.Geography, t.Top, t.Bottom);
        }
        return items;
    }

    private static string ShortDescription(string title)
    {
        if (title == "Planeta Zem\u011B") return "Tvar, pohyby, ro\u010Dn\u00ED obdob\u00ED";
        if (title == "Mapy a m\u011B\u0159\u00EDtko") return "M\u011B\u0159\u00EDtko, sou\u0159adnice, vrstevnice";
        if (title == "Atmosf\u00E9ra") return "Podneb\u00ED, po\u010Das\u00ED, v\u011Btru";
        if (title == "Hydrosf\u00E9ra") return "Oce\u00E1ny, \u0159eky, ledovce";
        if (title == "Litosf\u00E9ra") return "Vrstvy Zem\u011B, sopky, zem\u011Bt\u0159esen\u00ED";
        if (title == "Biosf\u00E9ra") return "Biomy, de\u0161tn\u00E9 pralesy, p\u016Fdy";
        if (title == "Sv\u011Btad\u00EDly") return "Kontinenty a oce\u00E1ny";
        if (title == "\u010Cesko") return "Kraje, \u0159eky, hory";
        if (title == "Hospod\u00E1\u0159stv\u00ED") return "Pr\u016Fmysl, doprava, slu\u017Eby";
        return "";
    }

    protected override void OnTileClick(int index)
    {
        string title = Items[index].Title;
        if (Host == null) return;
        LessonTopic topic = LessonCatalog.Find(title);
        if (topic != null)
        {
            Host.Push(new LessonInfoScreen(topic));
        }
    }
}

/// <summary>Jedna slovesna trida: nazev, zakonceni, vzory a priklady.</summary>
public sealed class VerbClass
{
    private readonly string _name;
    private readonly string _endings;

    public VerbClass(string name, string endings)
    {
        _name = name;
        _endings = endings;
    }

    public string Name { get { return _name; } }
    public string Endings { get { return _endings; } }
}

/// <summary>
/// Obrazovka se slovesnymi tridami - dlazdice 1. az 5. tridy.
/// Dlazdice nic nedelaji, jsou jen prehledem.
/// </summary>
public class SlovesneTridyScreen : TileGridScreen
{
    /// <summary>Pet slovesnych trid a jejich vzory (cesky).</summary>
    public static VerbClass[] Classes()
    {
        return new VerbClass[]
        {
            new VerbClass("1. t\u0159\u00EDda", "\u2013e, \u2013ne, \u2013je, \u2013pe, \u2013me"),
            new VerbClass("2. t\u0159\u00EDda", "\u2013ne, \u2013neme, \u2013nou"),
            new VerbClass("3. t\u0159\u00EDda", "\u2013e, \u2013eme, \u2013je (\u2013uj\u00ED)"),
            new VerbClass("4. t\u0159\u00EDda", "\u2013\u00ED, \u2013\u00EDme, \u2013\u00ED"),
            new VerbClass("5. t\u0159\u00EDda", "\u2013\u00E1, \u2013\u00E1me, \u2013\u00E1"),
        };
    }

    public SlovesneTridyScreen()
        : base("Slovesn\u00E9 t\u0159\u00EDdy",
               "P\u011Bt t\u0159\u00EDd sloves podle zakon\u010Den\u00ED a vzor\u016F",
               CreateItems(), 5, 220, 30)
    {
    }

    private static TileOption[] CreateItems()
    {
        Color[] tops = { AppColors.AccentTop, AppColors.GreenTop, AppColors.OrangeTop, AppColors.AccentTop, AppColors.GreenTop };
        Color[] bottoms = { AppColors.AccentBottom, AppColors.GreenBottom, AppColors.OrangeBottom, AppColors.AccentBottom, AppColors.GreenBottom };
        VerbClass[] classes = Classes();
        var items = new TileOption[classes.Length];
        for (int i = 0; i < classes.Length; i++)
        {
            items[i] = new TileOption(classes[i].Name, classes[i].Endings, SubjectIcon.Czech, tops[i], bottoms[i]);
        }
        return items;
    }

    /// <summary>Dlazdice slovesnych trid nic nedelaji - jsou jen prehledem.</summary>
    protected override void OnTileClick(int index)
    {
    }
}

/// <summary>
/// Uvodni obrazovka - ctyri predmety jako zaoblene karty: Cesky jazyk, Chemie, Matematika, Fyzika.
/// Kazda karta otevre vyber okruhu ve stejnem okne.
/// </summary>
public class StartScreen : AppScreen
{
    private readonly string[] _titles = { "\u010Cesk\u00FD jazyk", "Chemie", "Matematika", "Fyzika", "D\u011Bjepis", "Zem\u011Bpis" };
    private readonly string[] _descriptions = { "12 okruh\u016F \u2013 pravopis, skladba, literatura", "10 okruh\u016F \u2013 n\u00E1zvoslov\u00ED, soli, reakce", "9 okruh\u016F \u2013 rovnice, procenta, geometrie", "9 okruh\u016F \u2013 s\u00EDly, elekt\u0159ina, optika", "9 okruh\u016F \u2013 prav\u011Bk, st\u0159edov\u011Bk, v\u00E1lky", "9 okruh\u016F \u2013 planety, mapy, podneb\u00ED" };
    private readonly SubjectIcon[] _icons = { SubjectIcon.Czech, SubjectIcon.Chemistry, SubjectIcon.Math, SubjectIcon.Physics, SubjectIcon.History, SubjectIcon.Geography };
    private readonly Color[] _tops = { AppColors.AccentTop, AppColors.GreenTop, AppColors.OrangeTop, AppColors.VioletTop, AppColors.RoseTop, AppColors.TurquoiseTop };
    private readonly Color[] _bottoms = { AppColors.AccentBottom, AppColors.GreenBottom, AppColors.OrangeBottom, AppColors.VioletBottom, AppColors.RoseBottom, AppColors.TurquoiseBottom };
    private readonly float[] _progress = { 0f, 0f, 0f, 0f, 0f, 0f };
    private readonly float[] _hover = { 0f, 0f, 0f, 0f, 0f, 0f };
    private int _hoverIndex = -1;
    private readonly Timer _introTimer;
    private int _introTick;
    private float _gearGlow;
    private Point _lastPoint;
    private bool _hasLastPoint;

    private const int Gap = 24;

    public StartScreen()
    {
        _introTimer = new Timer();
        _introTimer.Interval = 16;
        _introTimer.Tick += delegate { IntroTick(); };
    }

    protected override void OnLeavingScreen()
    {
        _introTimer.Stop();
    }

    protected override string HeaderTitle
    {
        get { return "\u010Cemu se chce\u0161 u\u010Dit?"; }
    }

    protected override string HeaderSubtitle
    {
        get { return "Vyber si p\u0159edm\u011Bt a za\u010Dni se u\u010Dit"; }
    }

    protected override void OnShownInWindow()
    {
        _introTick = 0;
        _introTimer.Start();
    }

    private void IntroTick()
    {
        _introTick++;
        bool allDone = true;
        for (int i = 0; i < _progress.Length; i++)
        {
            // Karta zacne rust az po svem poradi (i * 6 snimku).
            if (_introTick > i * 6)
            {
                _progress[i] = Math.Min(1f, _progress[i] + 0.07f);
                if (_progress[i] < 1f) allDone = false;
            }
            else
            {
                allDone = false;
            }
        }

        // Plynule zvedani karty pri prejeti mysi.
        bool hoverRunning = false;
        for (int i = 0; i < _hover.Length; i++)
        {
            float target = (_hoverIndex == i) ? 1f : 0f;
            if (Math.Abs(_hover[i] - target) >= 0.01f)
            {
                _hover[i] = Ease.Approach(_hover[i], target, 0.14f);
                hoverRunning = true;
            }
            else if (_hover[i] != target)
            {
                _hover[i] = target;
            }
        }

        // Tlacitko nastaveni se take plynule rozsviti.
        bool gearRunning = false;
        if (_hasLastPoint)
        {
            float gearTarget = SettingsButtonRect(Width).Contains(_lastPoint) ? 1f : 0f;
            if (Math.Abs(_gearGlow - gearTarget) >= 0.01f)
            {
                _gearGlow = Ease.Approach(_gearGlow, gearTarget, 0.16f);
                gearRunning = true;
            }
            else if (_gearGlow != gearTarget)
            {
                _gearGlow = gearTarget;
            }
        }

        int before = (int)(BackGlow * 100f);
        AnimateBaseHover();
        if ((int)(BackGlow * 100f) != before) hoverRunning = true;

        Invalidate();
        if (allDone && !hoverRunning && !gearRunning) _introTimer.Stop();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        _lastPoint = e.Location;
        _hasLastPoint = true;
        int hover = -1;
        for (int i = 0; i < _titles.Length; i++)
        {
            if (CardBounds(i).Contains(e.Location))
            {
                hover = i;
                break;
            }
        }
        if (hover != _hoverIndex)
        {
            _hoverIndex = hover;
            _introTimer.Start();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (_hoverIndex != -1)
        {
            _hoverIndex = -1;
            _introTimer.Start();
        }
        base.OnMouseLeave(e);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    /// <summary>Poloha karty: 6 karet ve dvou radach po trech (3 + 3).</summary>
    public Rectangle CardBounds(int index)
    {
        int count = _titles.Length;
        int columns = count <= 4 ? count : 3;
        int rows = (count + columns - 1) / columns;
        int topStart = ContentTop + 14;
        int freeHeight = Height - topStart - 20;
        int rowGap = Gap;
        int sideByWidth = (Width - Gap * (columns - 1) - 120) / columns;
        int sideByHeight = (freeHeight - rowGap * (rows - 1)) / rows;
        int side = Math.Min(sideByWidth, sideByHeight);
        side = Math.Max(120, Math.Min(side, 500));
        int totalHeight = side * rows + rowGap * (rows - 1);
        int top = topStart + Math.Max(0, (freeHeight - totalHeight) / 2);
        if (top + totalHeight > Height - 16)
        {
            top = Height - 16 - totalHeight;
        }
        int row = index / columns;
        int column = index % columns;
        // Kazda rada je vycentrovana stejne, sloupce na sebe licuji.
        int totalWidth = side * columns + Gap * (columns - 1);
        int left = (Width - totalWidth) / 2;
        return new Rectangle(left + column * (side + Gap), top + row * (side + rowGap), side, side);
    }

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        for (int i = 0; i < _titles.Length; i++)
        {
            if (CardBounds(i).Contains(p)) return true;
        }
        return false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        if (BackShown && BackRect.Contains(e.Location)) return;
        if (SettingsOpen) return;
        for (int i = 0; i < _titles.Length; i++)
        {
            if (!CardBounds(i).Contains(e.Location)) continue;
            if (_icons[i] == SubjectIcon.Czech)
            {
                Host.Push(new CzechTopicsForm());
            }
            else if (_icons[i] == SubjectIcon.Chemistry)
            {
                Host.Push(new ChemistryTopicsForm());
            }
            else if (_icons[i] == SubjectIcon.Math)
            {
                Host.Push(new MathTopicsForm());
            }
            else if (_icons[i] == SubjectIcon.Physics)
            {
                Host.Push(new PhysicsTopicsForm());
            }
            else if (_icons[i] == SubjectIcon.History)
            {
                Host.Push(new HistoryTopicsForm());
            }
            else if (_icons[i] == SubjectIcon.Geography)
            {
                Host.Push(new GeographyTopicsForm());
            }
            else
            {
                MessageBox.Show(this,
                    "P\u0159edm\u011Bt \u201E" + _titles[i] + "\u201C bude brzy k dispozici.",
                    "U\u010Den\u00ED",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        for (int i = 0; i < _titles.Length; i++)
        {
            PaintCard(g, i, CardBounds(i));
        }
        PaintPointsStrip(g);
    }

    /// <summary>Prouzek s nasbiranymi body a poctem dokoncenych test\u016F.</summary>
    private void PaintPointsStrip(Graphics g)
    {
        if (RewardSystem.TotalPoints <= 0) return;
        string text = "Z\u00EDsk\u00E1no " + RewardSystem.TotalPoints + " bod\u016F \u2013 dokon\u010Deno test\u016F: " + RewardSystem.FinishedTests;
        using (var font = Fonts.FontAt(13f, FontStyle.Bold))
        using (var brush = new SolidBrush(AppColors.Subtitle))
        {
            float width = g.MeasureString(text, font).Width;
            g.DrawString(text, font, brush, new PointF((Width - width) / 2f, 44f));
        }
    }

    private void PaintCard(Graphics g, int index, Rectangle area)
    {
        float t = EaseOut(_progress[index]);
        float hover = Ease.Out(_hover[index]);
        int inner = Math.Min(area.Width, area.Height) - 20;
        float grow = 0.92f + 0.08f * t + 0.035f * hover;
        int size = (int)(inner * grow);
        if (size <= 0) return;
        int left = area.X + (area.Width - size) / 2;
        int top = area.Y + (area.Height - size) / 2 - 4 - (int)(hover * 8f);
        var rect = new Rectangle(left, top, size, size);
        float radius = size * 0.16f;

        int shadowAlpha = (int)(34 + 26 * hover);
        int shadowDrop = 14 + (int)(hover * 10f);
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(rect.X + 2, rect.Y + shadowDrop, rect.Width - 4, rect.Height), radius))
        using (var shadowBrush = new SolidBrush(Color.FromArgb(shadowAlpha, AppColors.Shadow)))
        using (var path = StartForm.RoundedRect(rect, radius))
        using (var fill = new LinearGradientBrush(rect, _tops[index], _bottoms[index], LinearGradientMode.Vertical))
        using (var edge = new Pen(Color.FromArgb(90, Color.White), 1.6f))
        {
            g.FillPath(shadowBrush, shadowPath);
            g.FillPath(fill, path);
            g.DrawPath(edge, path);
        }

        // Jemny lesk nahore.
        using (var glossPath = StartForm.RoundedRect(new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height / 2), radius))
        using (var gloss = new LinearGradientBrush(
            new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2),
            Color.FromArgb(52, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.Vertical))
        {
            g.FillPath(gloss, glossPath);
        }

        var iconRect = new RectangleF(rect.X + 10, rect.Y + rect.Height * 0.07f, rect.Width - 20, rect.Height * 0.30f);
        SubjectIconPainter.Paint(g, _icons[index], iconRect);

        float titleSize = Math.Max(15f, Math.Min(30f, size * 0.095f));
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        float y = rect.Y + rect.Height * 0.46f;
        using (var font = Fonts.FontAt(titleSize, FontStyle.Bold))
        using (var textBrush = new SolidBrush(Color.White))
        using (var titleFormat = new StringFormat())
        {
            titleFormat.Alignment = StringAlignment.Center;
            titleFormat.LineAlignment = StringAlignment.Near;
            float lineHeight = font.GetHeight(g);
            string wrapped = TileGridScreen.WrapText(g, _titles[index], font, rect.Width - 24);
            int lineCount = wrapped.Split('\n').Length;
            g.DrawString(wrapped, font, textBrush,
                new RectangleF(rect.X + 12, y, rect.Width - 24, lineHeight * lineCount + 4f), titleFormat);
            y += lineHeight * lineCount;
        }

        if (_descriptions[index].Length > 0)
        {
            // Popis se vejde pod nazev; kdyz je karta mala, radek se orizne teckami.
            float descSize = Math.Max(10f, Math.Min(14f, rect.Width * 0.062f));
            using (var descFont = Fonts.FontAt(descSize, FontStyle.Regular))
            {
                float lineHeight = descFont.GetHeight(g);
                float bottomRoom = rect.Bottom - 12f;
                float descTop = y + 4f;
                int maxLines = Math.Max(1, (int)((bottomRoom - descTop) / lineHeight));
                string[] lines = TileGridScreen.WrapText(g, _descriptions[index], descFont, rect.Width - 24).Split('\n');
                if (lines.Length > maxLines)
                {
                    lines[maxLines - 1] += "\u2026";
                }
                using (var descBrush = new SolidBrush(Color.FromArgb(243, Color.White)))
                using (var format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Near;
                    g.DrawString(string.Join("\n", lines, 0, Math.Min(maxLines, lines.Length)),
                        descFont, descBrush,
                        new RectangleF(rect.X + 12, descTop, rect.Width - 24, lineHeight * maxLines + 4f), format);
                }
            }
        }
    }

    private static float EaseOut(float t)
    {
        float inv = 1f - t;
        return 1f - inv * inv * inv;
    }
}

/// <summary>
/// Ucebna stranka okruhu pravopis i/y: vysvetleni, co to je, tlacitko Vyzkouset
/// a volba poctu otazek (5, 10 nebo 15).
/// </summary>
public class PravopisInfoScreen : AppScreen
{
    /// <summary>Kratke vysvetleni okruhu pravopis i/y - kazdy bod ma svuj nazev a text.</summary>
    public static readonly string[] RuleTitles =
    {
        "O co jde",
        "Tvrd\u00E9 souhl\u00E1sky",
        "M\u011Bkk\u00E9 souhl\u00E1sky",
        "Koncovky podstatn\u00FDch jmen",
        "Shoda podm\u011Btu s p\u0159\u00EDsudkem",
        "Vyjmenovan\u00E1 slova",
    };

    public static readonly string[] Rules =
    {
        "i/y se p\u00ED\u0161e podle toho, kde ve slov\u011B stoj\u00ED a o jak\u00FD slovn\u00ED druh jde.",
        "Po tvrd\u00FDch souhl\u00E1sk\u00E1ch h, ch, k, r, d, t, n se p\u00ED\u0161e y (nap\u0159. hrad, chytat, ruka, d\u016Fm).",
        "Po m\u011Bkk\u00FDch souhl\u00E1sk\u00E1ch \u017E, \u0161, \u010D, \u0159, c, j, \u010F, \u0165, \u0148 se p\u00ED\u0161e i (nap\u0159. \u017Eidle, \u0161\u00EDt, \u010Dty\u0159i).",
        "V koncovk\u00E1ch podstatn\u00FDch jmen se i/y \u0159\u00EDd\u00ED koncovkou vzoru (p\u00E1ni, stroje, r\u016F\u017Ee).",
        "Shoda podm\u011Btu s p\u0159\u00EDsudkem: jeden podm\u011Bt = i, v\u00EDce podm\u011Bt\u016F a mu\u017Esk\u00FD rod = y.",
        "U vyjmenovan\u00FDch slov po b, f, l, m, p, s, v, z se p\u00ED\u0161e y (nap\u0159. byt, fyzika, lyska).",
    };

    private const string Tip =
        "Tip: pravopis i/y je o tom, co stoj\u00ED p\u0159ed i/y a o tvaru slova. " +
        "V testu ti ka\u017Ed\u00E1 odpov\u011Bd \u0159ekne, pro\u010D je spr\u00E1vn\u011B \u010Di ne.";

    private const int PanelTopGap = 24;
    private int _hoverStart = -1;

    public PravopisInfoScreen()
    {
        if (StartForm.ChosenQuestionCount == 0)
        {
            StartForm.ChosenQuestionCount = 15;
        }
    }

    protected override string HeaderTitle
    {
        get { return "Pravopis i/y"; }
    }

    protected override string HeaderSubtitle
    {
        get { return "Pravidla i/y a kr\u00E1tk\u00FD test s vysv\u011Btlen\u00EDm ka\u017Ed\u00E9 odpov\u011Bdi"; }
    }

    // ---- rozvrzeni -------------------------------------------------------

    /// <summary>Hlavni obsahova sirka - vsechno se srovnava na stejne stredove ose.</summary>
    public int ContentWidth()
    {
        return Math.Min(Width - 96, 960);
    }

    /// <summary>Mrizka sesti karticek s pravidly (3 sloupce, 2 radky).</summary>
    public Rectangle[] RuleCardRects()
    {
        int w = ContentWidth();
        int left = (Width - w) / 2;
        int gap = 20;
        int columns = 3;
        int cardWidth = (w - gap * (columns - 1)) / columns;
        int top = ContentTop + 16;
        int bottomLimit = StartButtonRect().Top - 30;
        int rows = 2;
        int cardHeight = Math.Min(150, Math.Max(96, (bottomLimit - top - gap * (rows - 1)) / rows));
        int totalHeight = cardHeight * rows + gap * (rows - 1);
        int startTop = Math.Max(top, top + (bottomLimit - top - totalHeight) / 2);
        var result = new Rectangle[Rules.Length];
        for (int i = 0; i < Rules.Length; i++)
        {
            int row = i / columns;
            int column = i % columns;
            result[i] = new Rectangle(left + column * (cardWidth + gap), startTop + row * (cardHeight + gap), cardWidth, cardHeight);
        }
        return result;
    }

    /// <summary>Tlacitko "Vyzkouset".</summary>
    public Rectangle StartButtonRect()
    {
        int width = 300;
        int height = 58;
        return new Rectangle((Width - width) / 2, Height - 104, width, height);
    }

    /// <summary>Volby poctu otazek (5, 10 nebo 15) v jednom pruhu pod kartickami.</summary>
    public Rectangle[] CountButtonRects()
    {
        int w = 84;
        int h = 40;
        int gap = 10;
        int total = CountChoices().Length * w + (CountChoices().Length - 1) * gap;
        int left = (Width - total) / 2;
        int top = Height - 104 - h - 26;
        var result = new Rectangle[CountChoices().Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new Rectangle(left + i * (w + gap), top, w, h);
        }
        return result;
    }

    public static int[] CountChoices()
    {
        return new int[] { 5, 10, 15 };
    }

    // ---- ovladani -------------------------------------------------------

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int hover = StartButtonRect().Contains(e.Location) ? 0 : -1;
        if (hover != _hoverStart)
        {
            _hoverStart = hover;
            Invalidate(StartButtonRect());
        }
    }

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        if (StartButtonRect().Contains(p)) return true;
        Rectangle[] counts = CountButtonRects();
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i].Contains(p)) return true;
        }
        return false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        if (BackShown && BackRect.Contains(e.Location)) return;

        Rectangle[] counts = CountButtonRects();
        int[] values = CountChoices();
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i].Contains(e.Location))
            {
                StartForm.ChosenQuestionCount = values[i];
                Invalidate(true);
                return;
            }
        }

        if (StartButtonRect().Contains(e.Location) && Host != null)
        {
            Host.Push(new PravopisQuizScreen());
        }
    }

    // ---- kresleni -------------------------------------------------------

    protected override void OnPaintContent(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        PaintRuleCards(g);
        PaintTip(g);
        PaintCountChoices(g);
        PaintActionButton(g, StartButtonRect(), "Vyzkou\u0161et", true);
    }

    private void PaintRuleCards(Graphics g)
    {
        Rectangle[] cards = RuleCardRects();
        int[] accents = { 0, 1, 2, 0, 1, 2 };
        for (int i = 0; i < cards.Length; i++)
        {
            Rectangle card = cards[i];
            PaintCard(g, card, 20f, AppColors.Card, AppColors.CardBorder, 22);

            // Barevny prouzek nahore jako jemny akcent.
            Rectangle stripe = new Rectangle(card.X + 18, card.Y + 16, 30, 4);
            using (var brush = new SolidBrush(AccentFor(accents[i])))
            using (var path = StartForm.RoundedRect(stripe, 2f))
            {
                g.FillPath(brush, path);
            }

            using (var titleFont = Fonts.FontAt(15f, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(AppColors.Title))
            {
                g.DrawString(RuleTitles[i], titleFont, titleBrush, new PointF(card.X + 18, card.Y + 28));
            }

            using (var bodyFont = Fonts.FontAt(13.5f, FontStyle.Regular))
            using (var bodyBrush = new SolidBrush(AppColors.Body))
            {
                string text = TileGridScreen.WrapText(g, Rules[i], bodyFont, card.Width - 36);
                float lineHeight = bodyFont.GetHeight(g);
                int maxLines = Math.Max(1, (int)((card.Height - 60) / lineHeight));
                string[] lines = text.Split('\n');
                if (lines.Length > maxLines)
                {
                    lines[maxLines - 1] += "\u2026";
                }
                g.DrawString(string.Join("\n", lines, 0, Math.Min(maxLines, lines.Length)), bodyFont, bodyBrush,
                    new RectangleF(card.X + 18, card.Y + 52, card.Width - 36, maxLines * lineHeight));
            }
        }
    }

    private static Color AccentFor(int index)
    {
        if (index == 1) return AppColors.GreenBottom;
        if (index == 2) return AppColors.OrangeBottom;
        return AppColors.AccentBottom;
    }

    private void PaintTip(Graphics g)
    {
        Rectangle[] counts = CountButtonRects();
        var tip = new Rectangle((Width - ContentWidth()) / 2, counts[0].Top - 54, ContentWidth(), 38);
        using (var fill = new SolidBrush(AppColors.AccentSoft))
        using (var path = StartForm.RoundedRect(tip, 12f))
        {
            g.FillPath(fill, path);
        }
        using (var badge = new SolidBrush(AppColors.AccentBottom))
        {
            g.FillEllipse(badge, new Rectangle(tip.X + 12, tip.Y + 10, 18, 18));
        }
        using (var markFont = Fonts.FontAt(12f, FontStyle.Bold))
        using (var markBrush = new SolidBrush(Color.White))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString("i", markFont, markBrush, new RectangleF(tip.X + 12, tip.Y + 9, 18, 18), format);
        }
        using (var tipFont = Fonts.FontAt(13f, FontStyle.Regular))
        using (var tipBrush = new SolidBrush(AppColors.Body))
        {
            string text = TileGridScreen.WrapText(g, Tip, tipFont, tip.Width - 50);
            string single = text.Replace("\n", " ");
            g.DrawString(single, tipFont, tipBrush, new RectangleF(tip.X + 40, tip.Y + 9, tip.Width - 50, 22f));
        }
    }

    private void PaintCountChoices(Graphics g)
    {
        Rectangle[] counts = CountButtonRects();
        int[] values = CountChoices();
        using (var labelFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var labelBrush = new SolidBrush(AppColors.Subtitle))
        using (var numFont = Fonts.FontAt(15f, FontStyle.Bold))
        {
            string label = "Po\u010Det ot\u00E1zek v testu";
            float labelWidth = g.MeasureString(label, labelFont).Width;
            float labelY = counts[0].Top + (counts[0].Height - labelFont.GetHeight(g)) / 2f;
            float labelX = counts[0].Left - labelWidth - 18f;

            // Pruh kolem voleb, aby drzely pohromade.
            var track = new Rectangle((int)labelX - 12, counts[0].Top - 7, (int)(labelWidth + totalOfCounts() + 48), counts[0].Height + 14);
            using (var fill = new SolidBrush(Theme.Soft))
            using (var border = new Pen(Theme.Line, 1f))
            using (var path = StartForm.RoundedRect(track, track.Height / 2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            g.DrawString(label, labelFont, labelBrush, new PointF(labelX, labelY));

            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                for (int i = 0; i < counts.Length; i++)
                {
                    bool selected = StartForm.ChosenQuestionCount == values[i];
                    using (var path = StartForm.RoundedRect(counts[i], 20f))
                    {
                        if (selected)
                        {
                            using (var fill = new LinearGradientBrush(counts[i], AppColors.AccentTop, AppColors.AccentBottom, LinearGradientMode.Vertical))
                            {
                                g.FillPath(fill, path);
                            }
                        }
                        else
                        {
                            using (var fill = new SolidBrush(Theme.ButtonFill))
                            using (var border = new Pen(Theme.ButtonBorder, 1.2f))
                            {
                                g.FillPath(fill, path);
                                g.DrawPath(border, path);
                            }
                        }
                    }
                    using (var textBrush = new SolidBrush(selected ? Color.White : AppColors.Body))
                    {
                        g.DrawString(values[i].ToString(), numFont, textBrush, counts[i], format);
                    }
                }
            }
        }
    }

    private int totalOfCounts()
    {
        Rectangle[] counts = CountButtonRects();
        return counts[counts.Length - 1].Right - counts[0].Left;
    }
}
public sealed class QuizQuestion
{
    private readonly string _prompt;
    private readonly string[] _options;
    private readonly int _correct;
    private readonly string _explain;

    public QuizQuestion(string prompt, string[] options, int correct, string explain)
    {
        _prompt = prompt;
        _options = options;
        _correct = correct;
        _explain = explain;
    }

    public string Prompt { get { return _prompt; } }
    public string[] Options { get { return _options; } }
    public int Correct { get { return _correct; } }
    public string Explain { get { return _explain; } }
}

/// <summary>
/// Test pravopisu i/y. Kazde spusteni vybere jine otazky (podle volby pocet otazek).
/// Ucebna stranka okruhu pravopis i/y: vysvetleni, co to je, tlacitko Vyzkouset
/// Na konci se zobrazi vysledek a presnost v procentech.
/// </summary>
public class PravopisQuizScreen : AppScreen
{
    /// <summary>Vsechny otazky - pri kazdem spusteni se vybere jina sada.</summary>
    public static QuizQuestion[] Bank()
    {
        return new QuizQuestion[]
        {
            new QuizQuestion("Ve slov\u011B \u201Ehrad\u201C se p\u00ED\u0161e tvrd\u00E9 y. Pro\u010D?",
                new string[] { "Po souhl\u00E1sce h se p\u00ED\u0161e y", "Jde o v\u00FDjimku", "Je to sloveso" }, 0,
                "Po tvrd\u00FDch souhl\u00E1sk\u00E1ch (h, ch, k, r, d, t, n) se p\u00ED\u0161e y. Hrad je nav\u00EDc mu\u017Esk\u00FD rod a 1. p\u00E1d."),
            new QuizQuestion("Ve slov\u011B \u201E\u017Eidle\u201C je m\u011Bkk\u00E9 i. Pro\u010D?",
                new string[] { "Po \u017E se p\u00ED\u0161e i", "Po \u017E se p\u00ED\u0161e y", "Je to podstatn\u00E9 jm\u00E9no \u017Eensk\u00E9ho rodu" }, 0,
                "Po m\u011Bkk\u00FDch souhl\u00E1sk\u00E1ch (\u017E, \u0161, \u010D, \u0159, c, j) se p\u00ED\u0161e i. \u017Eidle je tedy s i."),
            new QuizQuestion("Ve v\u011Bt\u011B \u201EP\u00E1ni \u0161li dom\u016F\u201C je i. Pro\u010D?",
                new string[] { "Podm\u011Bt je \u017Eivotn\u00FD mu\u017Esk\u00FD rod a koncovka vzoru p\u00E1n", "Jde o v\u00FDjimku", "Proto\u017Ee je to \u010D\u00EDslovka" }, 0,
                "Podstatn\u00E9 jm\u00E9no p\u00E1n m\u00E1 v 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla koncovku \u2013i (p\u00E1ni). P\u0159\u00EDsudek \u0161li se s n\u00EDm shoduje."),
            new QuizQuestion("Ve slov\u011B \u201Evoz\u00EDm\u201C je \u00ED. Pro\u010D?",
                new string[] { "Je to 4. slovesn\u00E1 t\u0159\u00EDda (pros\u00ED)", "Jde o 1. slovesnou t\u0159\u00EDdu", "Je to ciz\u00ED slovo" }, 0,
                "Sloveso vozit pat\u0159\u00ED do 4. slovesn\u00E9 t\u0159\u00EDdy, jej\u00EDm vzorem je prosit \u2013 pros\u00ED."),
            new QuizQuestion("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y?",
                new string[] { "\u017DENY \u0161ly do obchodu.", "\u017DENY \u0161li do obchodu.", "\u017DENA \u0161li do obchodu." }, 0,
                "Podm\u011Bt \u017Eeny je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku \u2013y (\u0161ly)."),
            new QuizQuestion("Ve slov\u011B \u201Ebych\u201C se p\u00ED\u0161e y. Pro\u010D?",
                new string[] { "Jde o tvrd\u00E9 y v tvaru slovesa b\u00FDt", "Jde o v\u00FDjimku", "Po b se p\u00ED\u0161e y" }, 0,
                "Sloveso b\u00FDt m\u00E1 v kondicion\u00E1lu tvary bych, bys, by \u2013 psan\u00FD s y."),
            new QuizQuestion("Kter\u00E1 souhl\u00E1ska je m\u011Bkk\u00E1?",
                new string[] { "\u010D", "h", "k" }, 0,
                "\u010D je m\u011Bkk\u00E1 souhl\u00E1ska \u2013 po n\u00ED se p\u00ED\u0161e i. H a k jsou naopak souhl\u00E1sky tvrd\u00E9, tam se p\u00ED\u0161e y."),
            new QuizQuestion("Ve slov\u011B \u201Ekluka\u201C a \u201Ekluci\u201C \u2013 v kter\u00E9m je m\u011Bkk\u00E9 i?",
                new string[] { "V \u201Ekluci\u201C", "V \u201Ekluka\u201C", "V obou" }, 0,
                "Po k se v koncovce mno\u017En\u00E9ho \u010D\u00EDsla \u017Eivotn\u00E9ho mu\u017Esk\u00E9ho rodu p\u00ED\u0161e \u2013i (kluci)."),
            new QuizQuestion("Ve slov\u011B \u201Eryba\u201C je y. Pro\u010D?",
                new string[] { "Po r se p\u00ED\u0161e y", "Jde o v\u00FDjimku", "Po r se p\u00ED\u0161e i" }, 0,
                "R je tvrd\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e y. \u201ERyba\u201C je s tvrd\u00FDm y."),
            new QuizQuestion("Ve slov\u011B \u201E\u0159\u00EDkat\u201C je \u00ED. Pro\u010D?",
                new string[] { "Po \u0159 se p\u00ED\u0161e i", "Po \u0159 se p\u00ED\u0161e y", "Jde o v\u00FDjimku" }, 0,
                "\u0158 je m\u011Bkk\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e i (\u00ED)."),
            new QuizQuestion("Ve slov\u011B \u201Ev\u00FDjimka\u201C je y po v. Pro\u010D?",
                new string[] { "Jde o vyjmenovan\u00E9 slovo po v (vy, v\u00FDr)", "Po v se p\u00ED\u0161e i", "Jde o podstatn\u00E9 jm\u00E9no \u017Eensk\u00E9ho rodu" }, 0,
                "V\u00FDjimka n\u00E1le\u017E\u00ED k vyjmenovan\u00FDm slov\u016Fm po v, proto se p\u00ED\u0161e y. Koncovka \u2013ka na tom nic nem\u011Bn\u00ED."),
            new QuizQuestion("Ve slov\u011B \u201Estroj\u016F\u201C je \u016F. Pro\u010D?",
                new string[] { "Mu\u017Esk\u00FD rod, 2. p\u00E1d mno\u017En\u00E9ho \u010D\u00EDsla", "Po \u016F se p\u00ED\u0161e y", "Jde o v\u00FDjimku" }, 0,
                "Stroj je mu\u017Esk\u00FD rod, v 2. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku \u2013\u016F (stroj\u016F)."),
            new QuizQuestion("Kter\u00E1 v\u011Bta je bez pravopisn\u00E9 chyby?",
                new string[] { "D\u011Bti si h\u00E1zely m\u00ED\u010Dem.", "D\u011Bti si h\u00E1zely m\u00ED\u010Dem a sm\u00E1ly se.", "D\u011Bti si h\u00E1zeli m\u00ED\u010Dem." }, 0,
                "Podm\u011Bt d\u011Bti je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku \u2013y (h\u00E1zely)."),
            new QuizQuestion("Ve slov\u011B \u201Et\u0159\u00EDda\u201C je \u00ED. Pro\u010D?",
                new string[] { "Po \u0159 se p\u00ED\u0161e i", "Po \u0159 se p\u00ED\u0161e y", "Jde o ciz\u00ED slovo" }, 0,
                "T\u0159\u00EDda m\u00E1 m\u011Bkkou souhl\u00E1sku \u0159, po n\u00ED se p\u00ED\u0161e \u00ED."),
            new QuizQuestion("Ve slov\u011B \u201Echystat\u201C je y. Pro\u010D?",
                new string[] { "Ch je tvrd\u00E1 souhl\u00E1ska, p\u00ED\u0161e se po n\u00ED y", "Po ch se p\u00ED\u0161e i", "Jde o v\u00FDjimku" }, 0,
                "Ch je tvrd\u00E1 souhl\u00E1ska, p\u00ED\u0161e se po n\u00ED y (chystat, chystat se)."),
            new QuizQuestion("Ve slov\u011B \u201E\u0161\u00EDt\u201C je \u00ED. Pro\u010D?",
                new string[] { "Po \u0161 se p\u00ED\u0161e i", "Po \u0161 se p\u00ED\u0161e y", "Jde o v\u00FDjimku" }, 0,
                "\u0160 je m\u011Bkk\u00E1 souhl\u00E1ska, p\u00ED\u0161e se po n\u00ED i. \u0160\u00EDt je proto s \u00ED."),
            new QuizQuestion("Ve slov\u011B \u201Ecyklista\u201C je i. Pro\u010D?",
                new string[] { "Po c se p\u00ED\u0161e i", "Jde o v\u00FDjimku po c", "Po c se p\u00ED\u0161e y" }, 0,
                "C je m\u011Bkk\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e i (cyklista, citron)."),
            new QuizQuestion("Ve slov\u011B \u201Ej\u00EDt\u201C je \u00ED. Pro\u010D?",
                new string[] { "Po j se p\u00ED\u0161e i", "Po j se p\u00ED\u0161e y", "Jde o vyjmenovan\u00E9 slovo" }, 0,
                "J je m\u011Bkk\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e i (j\u00EDt, j\u00EDst, j\u00EDzda)."),
            new QuizQuestion("Ve slov\u011B \u201Ed\u016Fm\u201C se p\u00ED\u0161e \u016F. Pro\u010D?",
                new string[] { "P\u00ED\u0161e se uvnit\u0159 slova, ne na za\u010D\u00E1tku", "Po d se v\u017Edy p\u00ED\u0161e \u016F", "Jde o ciz\u00ED slovo" }, 0,
                "P\u00EDsmeno \u016F se p\u00ED\u0161e uprost\u0159ed slov (d\u016Fm, k\u016F\u0148, st\u016Fl), kle\u017Eto \u00FA na za\u010D\u00E1tku (\u00FAkol, \u00FAter\u00FD)."),
            new QuizQuestion("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y?",
                new string[] { "\u017D\u00E1ci si koupili nov\u00E9 knihy.", "\u017D\u00E1ky si koupili nov\u00E9 knihy.", "\u017D\u00E1ci si koupily nov\u00E9 knihy." }, 0,
                "Podm\u011Bt \u017E\u00E1ci je \u017Eivotn\u00FD mu\u017Esk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku \u2013i (koupili)."),
            new QuizQuestion("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y?",
                new string[] { "\u017DENY \u0161ly do obchodu.", "\u017DENY \u0161li do obchodu.", "\u017DENA \u0161li do obchodu." }, 0,
                "Podm\u011Bt \u017Eeny je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku \u2013y (\u0161ly)."),
            new QuizQuestion("Ve slov\u011B \u201Estrom\u016F\u201C je \u016F. Pro\u010D?",
                new string[] { "Mu\u017Esk\u00FD rod, 2. p\u00E1d mno\u017En\u00E9ho \u010D\u00EDsla", "Po \u016F se p\u00ED\u0161e y", "Jde o v\u00FDjimku" }, 0,
                "Strom je mu\u017Esk\u00FD rod, v 2. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku \u2013\u016F (strom\u016F)."),
            new QuizQuestion("Ve slov\u011B \u201Ebyt\u201C je y. Pro\u010D?",
                new string[] { "Je to vyjmenovan\u00E9 slovo po obojetn\u00E9 souhl\u00E1sce b", "Po b se p\u00ED\u0161e i", "Jde o sloveso" }, 0,
                "B je jedno z obojetn\u00FDch p\u00EDsmen (b, f, l, m, p, s, v, z). Po n\u011Bm se p\u00ED\u0161e y jen u vyjmenovan\u00FDch slov \u2013 a byt mezi n\u011B pat\u0159\u00ED (b\u00FDt, bydlit, byt, obyvatel)."),
            new QuizQuestion("Pro\u010D se ve slov\u011B \u201Efyzika\u201C p\u00ED\u0161e y?",
                new string[] { "Je to p\u0159ejat\u00E9 slovo, u n\u011Bj se pravopis \u0159\u00EDd\u00ED v\u00FDslovnost\u00ED", "Po f se v\u010Ddycky p\u00ED\u0161e y", "Jde o vyjmenovan\u00E9 slovo po f" }, 0,
                "F je obojetn\u00E1 souhl\u00E1ska, v dom\u00E1c\u00EDch slovech se po n\u00ED v ko\u0159eni y nep\u00ED\u0161e. Fyzika je p\u0159ejat\u00E9 slovo, proto m\u00E1 y."),
            new QuizQuestion("Ve slov\u011B \u201Elysina\u201C je y. Pro\u010D?",
                new string[] { "Pat\u0159\u00ED mezi vyjmenovan\u00E1 slova po l", "Po l se p\u00ED\u0161e y v\u017Edy", "Jde o ciz\u00ED slovo" }, 0,
                "Po l se v\u011Bt\u0161inou p\u00ED\u0161e i, ale u vyjmenovan\u00FDch slov po l (lys\u00FD, lysina, lyska, l\u00FDko, ly\u017Ee) se p\u00ED\u0161e y."),
            new QuizQuestion("Ve slov\u011B \u201Emy\u0161lenka\u201C je y. Pro\u010D?",
                new string[] { "Je odvozen\u00E9 od vyjmenovan\u00E9ho slova myslet", "Po m se p\u00ED\u0161e y v\u017Edy", "Jde o ciz\u00ED slovo" }, 0,
                "My\u0161lenka je odvozen\u00E1 od vyjmenovan\u00E9ho slova po m \u2013 myslet (mysl, myslit, my\u0161lenka). Proto se p\u00ED\u0161e y."),
            new QuizQuestion("Ve slov\u011B \u201Epy\u0161n\u00FD\u201C je y. Pro\u010D?",
                new string[] { "Jde o vyjmenovan\u00E9 slovo po p", "Po p se p\u00ED\u0161e i", "Jde o v\u00FDjimku" }, 0,
                "Py\u0161n\u00FD je vyjmenovan\u00E9 slovo po p (py\u0161n\u00FD, pytel, pysk)."),
            new QuizQuestion("Ve slov\u011B \u201Esyn\u201C je y. Pro\u010D?",
                new string[] { "Jde o vyjmenovan\u00E9 slovo po s", "Po s se p\u00ED\u0161e i", "Jde o \u017Eensk\u00FD rod" }, 0,
                "Syn je vyjmenovan\u00E9 slovo po s (syn, syt\u00FD, syrov\u00FD)."),
            new QuizQuestion("Ve slov\u011B \u201Evydra\u201C je y. Pro\u010D?",
                new string[] { "Pat\u0159\u00ED mezi vyjmenovan\u00E1 slova po v", "Po v se p\u00ED\u0161e i", "Jde o ciz\u00ED slovo" }, 0,
                "Vydra pat\u0159\u00ED k vyjmenovan\u00FDm slov\u016Fm po v (vy, v\u00FD\u0161ka, vysok\u00FD, v\u00FDr, vydra, vyza a p\u0159edpona vy-/v\u00FD-)."),
            new QuizQuestion("Ve slov\u011B \u201Ezvyk\u201C je y. Pro\u010D?",
                new string[] { "Pat\u0159\u00ED mezi vyjmenovan\u00E1 slova po z", "Po z se p\u00ED\u0161e i", "Jde o sloveso" }, 0,
                "Zvyk pat\u0159\u00ED k vyjmenovan\u00FDm slov\u016Fm po z. Mezi vyjmenovan\u00E1 slova po z pat\u0159\u00ED brzy, jazyk a naz\u00FDvat."),
            new QuizQuestion("Ve slov\u011B \u201E\u017Eidle\u201C a \u201Et\u0159\u00EDda\u201C se p\u00ED\u0161e i. Pro\u010D?",
                new string[] { "Po \u017E a \u0159 se p\u00ED\u0161e i", "Po \u017E a \u0159 se p\u00ED\u0161e y", "Ob\u011B jsou v\u00FDjimky" }, 0,
                "\u017D i \u0159 jsou m\u011Bkk\u00E9 souhl\u00E1sky, po obou se p\u00ED\u0161e i."),
            new QuizQuestion("Kter\u00E1 z t\u011Bchto slov m\u00E1 chybu?",
                new string[] { "visok\u00FD", "v\u00FDr", "v\u00FDhled" }, 0,
                "Vysok\u00FD pat\u0159\u00ED k vyjmenovan\u00FDm slov\u016Fm po v \u2013 p\u00ED\u0161e se s y. \u201Evisok\u00FD\u201C je tedy chyba. \u201Ev\u00FDr\u201C a \u201Ev\u00FDhled\u201C jsou spr\u00E1vn\u011B."),
            new QuizQuestion("Ve slov\u011B \u201Evid\u011Bl\u201C je i. Pro\u010D?",
                new string[] { "Po v se p\u00ED\u0161e i", "Po v se p\u00ED\u0161e y", "Jde o vyjmenovan\u00E9 slovo" }, 0,
                "Vid\u011Bt nen\u00ED vyjmenovan\u00E9 slovo po v, proto se po v p\u00ED\u0161e m\u011Bkk\u00E9 i (vid\u011Bl, vid\u00ED)."),
            new QuizQuestion("Ve slov\u011B \u201Ekluci\u201C je i. Pro\u010D?",
                new string[] { "\u017Divotn\u00FD mu\u017Esk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla", "Jde o v\u00FDjimku", "Po k se p\u00ED\u0161e y" }, 0,
                "Kluk je \u017Eivotn\u00FD mu\u017Esk\u00FD rod, v 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku \u2013i (kluci)."),
            new QuizQuestion("Ve slov\u011B \u201Ehrady\u201C je y. Pro\u010D?",
                new string[] { "Ne\u017Eivotn\u00FD mu\u017Esk\u00FD rod, koncovka \u2013y", "Po h se p\u00ED\u0161e i", "Jde o v\u00FDjimku" }, 0,
                "Hrad je ne\u017Eivotn\u00FD mu\u017Esk\u00FD rod, v 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku \u2013y (hrady)."),
            new QuizQuestion("Kter\u00E1 mo\u017Enost je spr\u00E1vn\u011B?",
                new string[] { "Na stole le\u017Eely knihy.", "Na stole le\u017Eeli knihy.", "Na stole le\u017Eelo knihy." }, 0,
                "Podm\u011Bt knihy je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku \u2013y (le\u017Eely)."),
            new QuizQuestion("Ve slov\u011B \u201Ed\u011Bti\u201C se p\u00ED\u0161e:",
                new string[] { "M\u011Bkk\u00E9 i", "Tvrd\u00E9 y", "Z\u00E1le\u017E\u00ED na rod\u011B" }, 0,
                "Po \u010F, \u0165 a \u0148 se p\u00ED\u0161e m\u011Bkk\u00E9 i (d\u011Bti, \u0161\u0165astn\u00FD, k\u016F\u0148)."),
            new QuizQuestion("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y?",
                new string[] { "Chlapci se sm\u00E1li.", "Chlapci se sm\u00E1ly.", "Chlapci se sm\u00E1lo." }, 0,
                "Podm\u011Bt chlapci je \u017Eivotn\u00FD mu\u017Esk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku \u2013i (sm\u00E1li)."),
        };
    }

    private readonly QuizQuestion[] _questions;
    private readonly int[] _answers;      // -1 = jeste neodpovezeno
    private readonly float[] _answerHover;
    private int _index;
    private bool _answered;
    private bool _finished;
    private float _intro;
    private Rectangle _feedbackRect;
    private readonly Timer _timer;

    /// <summary>
    /// Jeden sdileny generator pro cele okno. Kdyby se zakladal novy pri kazdem
    /// testu, dostal by v rychlem sledu stejny cas a pokazde by vybral stejne otazky.
    /// </summary>
    private static readonly Random SharedRandom = new Random();

    public PravopisQuizScreen()
    {
        _questions = PickQuestions(StartForm.ChosenQuestionCount > 0 ? StartForm.ChosenQuestionCount : 15);
        _answers = new int[_questions.Length];
        _answerHover = new float[4];
        for (int i = 0; i < _answers.Length; i++)
        {
            _answers[i] = -1;
        }
        _timer = new Timer();
        _timer.Interval = 16;
        _timer.Tick += delegate { Tick(); };
    }

    /// <summary>
    /// Vybere nahodne zadanou sadu otazek z banky. Kazde spusteni tak dostane
    /// jine otazky a jine poradi odpovedi.
    /// </summary>
    public static QuizQuestion[] PickQuestions(int count)
    {
        QuizQuestion[] bank = Bank();
        var pool = new List<int>();
        for (int i = 0; i < bank.Length; i++)
        {
            pool.Add(i);
        }

        var random = SharedRandom;
        var picked = new QuizQuestion[Math.Min(count, bank.Length)];
        for (int i = 0; i < picked.Length; i++)
        {
            int k = random.Next(pool.Count);
            int source = pool[k];
            pool.RemoveAt(k);
            picked[i] = ShuffleOptions(bank[source], random);
        }
        return picked;
    }

    /// <summary>Zamicha nabidku odpovedi, aby spravna odpoved nebyla vzdy prvni.</summary>
    private static QuizQuestion ShuffleOptions(QuizQuestion q, Random random)
    {
        string correctText = q.Options[q.Correct];
        var texts = new List<string>(q.Options);
        for (int i = texts.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            string tmp = texts[i];
            texts[i] = texts[j];
            texts[j] = tmp;
        }
        int correct = texts.IndexOf(correctText);
        return new QuizQuestion(q.Prompt, texts.ToArray(), correct, q.Explain);
    }

    public QuizQuestion[] Questions
    {
        get { return _questions; }
    }

    public int Index
    {
        get { return _index; }
    }

    public bool IsAnswered
    {
        get { return _answers[_index] >= 0; }
    }

    public bool IsFinished
    {
        get { return _finished; }
    }

    protected override string HeaderTitle
    {
        get { return "Pravopis i/y \u2013 test"; }
    }

    protected override string HeaderSubtitle
    {
        get
        {
            if (_finished)
            {
                return "Hotovo \u2013 pod\u00EDvej se na svou p\u0159esnost";
            }
            return "Ot\u00E1zka " + (_index + 1) + " z " + _questions.Length;
        }
    }

    protected override void OnShownInWindow()
    {
        _timer.Start();
    }

    private void Tick()
    {
        if (_intro < 1f)
        {
            _intro = Math.Min(1f, _intro + 0.06f);
            Invalidate();
        }
        bool any = false;
        for (int i = 0; i < _answerHover.Length; i++)
        {
            if (_answerHover[i] > 0f)
            {
                _answerHover[i] = Math.Max(0f, _answerHover[i] - 0.12f);
                any = true;
            }
        }
        if (!any && _intro >= 1f)
        {
            // Dalsi snimek uz neni potreba - kresli se jen na vyzadani.
        }
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    /// <summary>Karta se zadanim otazky.</summary>
    public Rectangle QuestionCardRect()
    {
        // Karta se zadanim se prizpusobi delce otazky a sirce okna.
        int width = Math.Min(Width - 140, 860);
        using (var g = CreateGraphics())
        using (var font = Fonts.FontAt(21f, FontStyle.Bold))
        {
            string wrapped = TileGridScreen.WrapText(g, _questions[_index].Prompt, font, width - 72);
            float lineHeight = font.GetHeight(g);
            int lines = wrapped.Split('\n').Length;
            int height = Math.Max(132, 64 + (int)(lineHeight * lines) + 24);
            return new Rectangle((Width - width) / 2, ContentTop + 8, width, height);
        }
    }

    /// <summary>Obdelnik nabizene odpovedi - odpovedi jsou vyssi a lepe vyplni obrazovku.</summary>
    public Rectangle AnswerRect(int index)
    {
        Rectangle card = QuestionCardRect();
        int count = _questions[_index].Options.Length;
        int gap = 14;
        int top = card.Bottom + 22;
        int available = Height - top - 92;
        int height = Math.Max(50, Math.Min(72, (available - gap * (count - 1)) / Math.Max(count, 1)));
        return new Rectangle(card.X, top + index * (height + gap), card.Width, height);
    }

    /// <summary>Tlacitko "Zkusit znovu" na vysledku.</summary>
    public Rectangle RetryRect()
    {
        return new Rectangle(Width / 2 - 110, Height - 86, 220, 52);
    }

    /// <summary>Tlacitko "Zp\u011Bt (ot\u00E1zka)" - znamena navrat ve testu, ale my mame Zpet vlevo.</summary>
    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        if (_finished)
        {
            return RetryRect().Contains(p);
        }
        for (int i = 0; i < _questions[_index].Options.Length; i++)
        {
            if (AnswerRect(i).Contains(p)) return true;
        }
        return false;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        for (int i = 0; i < _answerHover.Length; i++)
        {
            float target = !_finished && i < _questions[_index].Options.Length && AnswerRect(i).Contains(e.Location) ? 1f : 0f;
            if (_answerHover[i] != target)
            {
                _answerHover[i] = target;
                Invalidate();
            }
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        if (BackShown && BackRect.Contains(e.Location)) return;

        if (_finished)
        {
            if (RetryRect().Contains(e.Location))
            {
/// Ucebna stranka okruhu pravopis i/y: vysvetleni, co to je, tlacitko Vyzkouset
                StartForm.ChosenQuestionCount = _questions.Length;
                if (Host != null)
                {
                    Host.SwapExternal(new PravopisInfoScreen());
                }
            }
            return;
        }

        if (!_answered)
        {
            for (int i = 0; i < _questions[_index].Options.Length; i++)
            {
                if (AnswerRect(i).Contains(e.Location))
                {
                    _answers[_index] = i;
                    _answered = true;
                    Invalidate(true);
                    return;
                }
            }
        }
        else
        {
/// Ucebna stranka okruhu pravopis i/y: vysvetleni, co to je, tlacitko Vyzkouset
            NextQuestion();
        }
    }

    private void NextQuestion()
    {
        _answered = false;
        if (_index >= _questions.Length - 1)
        {
            _finished = true;
        }
        else
        {
            _index++;
            _intro = 0f;
        }
        Invalidate(true);
    }

    public int CorrectCount()
    {
        int correct = 0;
        for (int i = 0; i < _questions.Length; i++)
        {
            if (_answers[i] == _questions[i].Correct) correct++;
        }
        return correct;
    }

    public float Accuracy()
    {
        return _questions.Length == 0 ? 0f : CorrectCount() / (float)_questions.Length;
    }

    protected override void OnPaintContent(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        if (_finished)
        {
            PaintResult(g);
        }
        else
        {
            PaintQuestion(g);
            PaintProgress(g);
        }
    }

    private void PaintProgress(Graphics g)
    {
        // Segmentovy pruh pokroku: kazda otazka ma svuj dilek.
        int width = AnswerRect(0).Width;
        var bar = new Rectangle((Width - width) / 2, Height - 44, width, 8);
        PaintProgressBar(g, bar, _questions.Length, _index, _answers);

        using (var font = Fonts.FontAt(13f, FontStyle.Bold))
        using (var brush = new SolidBrush(AppColors.Subtitle))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString((_index + 1) + " / " + _questions.Length, font, brush,
                new RectangleF(bar.X + bar.Width - 120, bar.Y - 22, 120f, 16f), format);
        }
    }

    private void PaintQuestion(Graphics g)
    {
        QuizQuestion q = _questions[_index];
        Rectangle card = QuestionCardRect();

        // Jemny nabihaci efekt: karta prijede zdola.
        float ease = 1f - (1f - _intro) * (1f - _intro);
        var anim = new Rectangle(card.X, card.Y + (int)((1f - ease) * 16f), card.Width, card.Height);

        PaintCard(g, anim, 22f, AppColors.Card, AppColors.CardBorder, 24);

        int x = anim.X + 32;
        using (var tagFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var tagBrush = new SolidBrush(AppColors.AccentBottom))
        using (var promptFont = Fonts.FontAt(21f, FontStyle.Bold))
        using (var promptBrush = new SolidBrush(AppColors.Title))
        {
            g.DrawString("Pravopis i/y", tagFont, tagBrush, new PointF(x, anim.Y + 20f));
            string text = TileGridScreen.WrapText(g, q.Prompt, promptFont, anim.Width - 72);
            float promptHeight = promptFont.GetHeight(g) * text.Split('\n').Length;
            g.DrawString(text, promptFont, promptBrush,
                new RectangleF(x, anim.Y + 46f, anim.Width - 72, promptHeight + 8f));
        }

        for (int i = 0; i < q.Options.Length; i++)
        {
            PaintAnswer(g, i, q);
        }

        if (_answered)
        {
            PaintFeedback(g);
        }
        else
        {
            PaintHint(g);
        }
    }

    /// <summary>Karta s napovedou pod odpovedmi, aby spodni cast obrazovky nebyla prazdna.</summary>
    private void PaintHint(Graphics g)
    {
        Rectangle card = QuestionCardRect();
        Rectangle last = AnswerRect(_questions[_index].Options.Length - 1);
        int top = last.Bottom + 22;
        int height = Math.Min(96, Math.Max(56, Height - 92 - top - 8));
        if (height < 48) return;
        var rect = new Rectangle(card.X, top, card.Width, height);

        PaintCard(g, rect, 18f, Theme.Soft, Theme.CardBorder, 12);

        var icon = new Rectangle(rect.X + 22, rect.Y + (rect.Height - 26) / 2, 26, 26);
        PaintBadge(g, icon, AppColors.AccentSoft, "?", AppColors.AccentBottom, 14f);

        using (var headFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var headBrush = new SolidBrush(AppColors.Title))
        using (var textFont = Fonts.FontAt(13f, FontStyle.Regular))
        using (var textBrush = new SolidBrush(AppColors.Body))
        {
            int x = icon.Right + 16;
            int width = rect.Right - x - 22;
            g.DrawString("Jak na to", headFont, headBrush, new PointF(x, rect.Y + 12f));
            string text = TileGridScreen.WrapText(g,
                "Vyber jednu odpov\u011B\u010F. Hned pot\u00E9 ti aplikace uk\u00E1\u017Ee, jestli je spr\u00E1vn\u011B, a vysv\u011Btl\u00ED pro\u010D. Pak klikni kamkoliv a jde\u0161 na dal\u0161\u00ED ot\u00E1zku.",
                textFont, width);
            string[] lines = text.Split('\n');
            int maxLines = Math.Max(1, (rect.Height - 40) / (int)textFont.GetHeight(g));
            if (lines.Length > maxLines && maxLines >= 1)
            {
                lines[maxLines - 1] += "\u2026";
            }
            g.DrawString(string.Join("\n", lines, 0, Math.Min(maxLines, lines.Length)), textFont, textBrush,
                new RectangleF(x, rect.Y + 34f, width, rect.Height - 40f));
        }

        // Druha karta: pripomenuti pravidla. Obecne, aby neprozradilo odpoved.
        int secondTop = rect.Bottom + 18;
        int secondHeight = Height - 92 - secondTop - 8;
        if (secondHeight < 56) return;
        secondHeight = Math.Min(150, Math.Max(56, secondHeight));
        var tip = new Rectangle(card.X, secondTop, card.Width, secondHeight);

        PaintCard(g, tip, 18f, AppColors.Card, AppColors.CardBorder, 12);
        using (var tipFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var tipBrush = new SolidBrush(AppColors.AccentBottom))
        using (var bodyFont = Fonts.FontAt(14f, FontStyle.Regular))
        using (var bodyBrush = new SolidBrush(AppColors.Body))
        using (var bulletBrush = new SolidBrush(AppColors.Subtitle))
        {
            int inset = 30;
            int textWidth = tip.Width - inset * 2;

            // Tri radky s odrazkami. Cely blok se vycentruje do karty, takze nahore
            // i dole zustane stejna mezera.
            string[] tips =
            {
                "Po tvrd\u00FDch souhl\u00E1sk\u00E1ch h, ch, k, r, d, t, n se obvykle p\u00ED\u0161e y.",
                "Po m\u011Bkk\u00FDch \u017E, \u0161, \u010D, \u0159, c, j, \u010F, \u0165, \u0148 se p\u00ED\u0161e i.",
                "U vyjmenovan\u00FDch slov a jejich tvar\u016F plat\u00ED pevn\u00FD seznam \u2013 zde se ne\u0159\u00EDd\u00ED podle zvuku."
            };

            float lineHeight = bodyFont.GetHeight(g);
            int wrappedLines = 0;
            for (int i = 0; i < tips.Length; i++)
            {
                wrappedLines += TileGridScreen.WrapText(g, tips[i], bodyFont, textWidth - 18f).Split('\n').Length;
            }

            float headHeight = tipFont.GetHeight(g);
            float headGap = 8f;
            float blockHeight = headHeight + headGap + lineHeight * wrappedLines;
            float free = tip.Height - blockHeight;

            // Mezi radky se rozdeli nejvyse polovina volneho mista, aby obsah zustal
            // uvnitr karty; zbytek je rovnomerny okraj nahore i dole.
            float maxGap = tips.Length > 1 ? Math.Max(0f, free) * 0.5f / (tips.Length - 1) : 0f;
            float lineGap = Math.Min(8f, maxGap);
            float used = blockHeight + lineGap * (tips.Length - 1);
            float padding = Math.Max(10f, (tip.Height - used) / 2f);

            float headY = tip.Y + padding;
            g.DrawString("Rychl\u00E1 pom\u016Fcka", tipFont, tipBrush, new PointF(tip.X + inset, headY));

            float y = headY + headHeight + headGap;
            for (int i = 0; i < tips.Length; i++)
            {
                string wrapped = TileGridScreen.WrapText(g, tips[i], bodyFont, textWidth - 18f);
                float dotY = y + lineHeight / 2f - 2.5f;
                g.FillEllipse(bulletBrush, tip.X + inset + 2f, dotY, 5f, 5f);
                g.DrawString(wrapped, bodyFont, bodyBrush,
                    new RectangleF(tip.X + inset + 18f, y, textWidth - 18f, lineHeight * wrapped.Split('\n').Length + 4f));
                y += lineHeight * wrapped.Split('\n').Length;
                if (i < tips.Length - 1) y += lineGap;
            }
        }
    }

    private void PaintAnswer(Graphics g, int index, QuizQuestion q)
    {
        Rectangle rect = AnswerRect(index);
        bool chosen = _answers[_index] == index;
        bool correct = q.Correct == index;
        bool reveal = _answered;

        Color fill;
        Color border;
        Color text;
        if (reveal && correct)
        {
            fill = AppColors.CorrectSoft;
            border = AppColors.Correct;
            text = AppColors.Correct;
        }
        else if (reveal && chosen && !correct)
        {
            fill = AppColors.WrongSoft;
            border = AppColors.Wrong;
            text = AppColors.Wrong;
        }
        else
        {
            // Hover i klid se ridi tematem - v tmavem rezimu jsou odpovedi tmave.
            float h = Ease.Out(_answerHover[index]);
            fill = Ease.Mix(Theme.ButtonFill, Theme.ButtonFillHover, h);
            border = Ease.Mix(Theme.ButtonBorder, Theme.ButtonBorderHover, h);
            text = AppColors.Title;
        }

        PaintCard(g, rect, 16f, fill, border, reveal ? 16 : 16);

        // Pri hoveru se objevi jemny barevny prouzek vlevo.
        if (_answerHover[index] > 0.5f && !reveal)        {
            var stripe = new Rectangle(rect.X + 1, rect.Y + 10, 4, rect.Height - 20);
            using (var path = StartForm.RoundedRect(stripe, 2f))
            using (var brush = new SolidBrush(AppColors.AccentTop))
            {
                g.FillPath(brush, path);
            }
        }

        // Kolecko s pismenem odpovedi (A-D).
        var letter = new Rectangle(rect.X + 16, rect.Y + (rect.Height - 34) / 2, 34, 34);
        using (var letterFill = new SolidBrush(reveal && correct ? AppColors.Correct : (reveal && chosen ? AppColors.Wrong : AppColors.AccentSoft)))
        using (var letterText = new SolidBrush(reveal && (correct || chosen) ? Color.White : Theme.Tune(AppColors.AccentBottom)))
        using (var letterFont = Fonts.FontAt(16f, FontStyle.Bold))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.FillEllipse(letterFill, letter);
            g.DrawString(((char)('A' + index)).ToString(), letterFont, letterText, letter, format);
        }

        using (var font = Fonts.FontAt(16f, FontStyle.Bold))
        using (var textBrush = new SolidBrush(text))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Near;
            format.LineAlignment = StringAlignment.Center;
            format.Trimming = StringTrimming.EllipsisCharacter;
            g.DrawString(q.Options[index], font, textBrush,
                new RectangleF(letter.Right + 16, rect.Y, rect.Width - (letter.Right - rect.X) - 34, rect.Height), format);
        }

        if (reveal && (correct || chosen))
        {
            var badge = new Rectangle(rect.Right - 50, rect.Y + (rect.Height - 30) / 2, 30, 30);
            PaintBadge(g, badge, correct ? AppColors.Correct : AppColors.Wrong, correct ? "\u2713" : "\u2717", Color.White, 15f);
        }
    }

    private void PaintFeedback(Graphics g)
    {
        QuizQuestion q = _questions[_index];
        bool ok = _answers[_index] == q.Correct;
        Rectangle card = QuestionCardRect();
        Rectangle lastAnswer = AnswerRect(q.Options.Length - 1);
        int top = lastAnswer.Bottom + 14;
        int width = card.Width;

/// Ucebna stranka okruhu pravopis i/y: vysvetleni, co to je, tlacitko Vyzkouset
        float bodySize = 14f;
        int panelHeight;
        using (var bodyFont = Fonts.FontAt(bodySize, FontStyle.Regular))
        {
            int textWidth = width - 78;
            string wrapped = TileGridScreen.WrapText(g, q.Explain, bodyFont, textWidth);
            float lineHeight = bodyFont.GetHeight(g);
            int lines = wrapped.Split('\n').Length;
            panelHeight = 48 + (int)(lineHeight * lines) + (int)lineHeight + 32;
        }
        panelHeight = Math.Max(92, Math.Min(panelHeight, Math.Max(92, Height - 70 - top)));
        var rect = new Rectangle(card.X, top, width, panelHeight);
        _feedbackRect = rect;

        PaintCard(g, rect, 18f, ok ? AppColors.CorrectSoft : AppColors.WrongSoft,
            ok ? Color.FromArgb(160, AppColors.Correct) : Color.FromArgb(160, AppColors.Wrong), 10);

        var icon = new Rectangle(rect.X + 18, rect.Y + 14, 32, 32);
        PaintBadge(g, icon, ok ? AppColors.Correct : AppColors.Wrong, ok ? "\u2713" : "\u2717", Color.White, 15f);

        int x = icon.Right + 14;
        using (var headFont = Fonts.FontAt(16f, FontStyle.Bold))
        using (var headBrush = new SolidBrush(ok ? AppColors.Correct : AppColors.Wrong))
        using (var bodyFont = Fonts.FontAt(14f, FontStyle.Regular))
        using (var bodyBrush = new SolidBrush(AppColors.Body))
        {
            string title = ok ? "Spr\u00E1vn\u011B!" : "To nen\u00ED spr\u00E1vn\u011B.";
            g.DrawString(title, headFont, headBrush, new PointF(x, rect.Y + 16f));
            string text = TileGridScreen.WrapText(g, q.Explain, bodyFont, rect.Width - (x - rect.X) - 20);
            float lineHeight = bodyFont.GetHeight(g);
            int lines = text.Split('\n').Length;
            g.DrawString(text, bodyFont, bodyBrush,
                new RectangleF(x, rect.Y + 42f, rect.Width - (x - rect.X) - 20, lineHeight * lines + 4f));

            float correctY = rect.Y + 42f + lineHeight * lines + 10f;
            string correct = "Spr\u00E1vn\u00E1 odpov\u011B\u010F: " + q.Options[q.Correct];
            using (var correctFont = Fonts.FontAt(14f, FontStyle.Bold))
            using (var correctBrush = new SolidBrush(AppColors.Correct))
            {
                g.DrawString(correct, correctFont, correctBrush,
                    new RectangleF(x, correctY, rect.Width - (x - rect.X) - 20, 24f));
            }
        }

        using (var hintFont = Fonts.FontAt(13f, FontStyle.Regular))
        using (var hintBrush = new SolidBrush(AppColors.Subtitle))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Near;
            g.DrawString("Klikni kamkoliv pro dal\u0161\u00ED ot\u00E1zku", hintFont, hintBrush,
                new RectangleF(rect.X + 22f, rect.Bottom - 28f, rect.Width - 44f, 20f), format);
        }
    }

    private void PaintResult(Graphics g)
    {
        int correct = CorrectCount();
        float accuracy = Accuracy();

        int width = Math.Min(Width - 160, 680);
        int height = Height - ContentTop - 108;
        var card = new Rectangle((Width - width) / 2, ContentTop + 8, width, height);
        PaintCard(g, card, 26f, AppColors.Card, AppColors.CardBorder, 30);

        // Hlavni pruh: krouzek s procenty vlevo, shrnuti vpravo.
        var ring = new Rectangle(card.X + 40, card.Y + 28, 148, 148);
        int centerX = ring.X + ring.Width / 2;
        int centerY = ring.Y + ring.Height / 2;
        int radius = ring.Width / 2 - 8;
        using (var track = new Pen(Color.FromArgb(236, 241, 250), 13f))
        {
            track.StartCap = LineCap.Round;
            track.EndCap = LineCap.Round;
            g.DrawArc(track, new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2), -90, 359.9f);
        }
        Color ringColor = accuracy >= 0.6f ? AppColors.Correct : AppColors.Wrong;
        if (accuracy > 0f)
        {
            using (var track = new Pen(Color.FromArgb(236, 241, 250), 13f))
            using (var arc = new Pen(ringColor, 13f))
            {
                arc.StartCap = LineCap.Round;
                arc.EndCap = LineCap.Round;
                g.DrawArc(track, new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2), -90, 359.9f);
                g.DrawArc(arc, new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2), -90, 360 * accuracy);
            }
        }

        using (var bigFont = Fonts.FontAt(36f, FontStyle.Bold))
        using (var bigBrush = new SolidBrush(AppColors.Title))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString((int)Math.Round(accuracy * 100) + "%", bigFont, bigBrush,
                new RectangleF(centerX - 70, centerY - 28, 140, 38f), format);
            using (var smallFont = Fonts.FontAt(12f, FontStyle.Regular))
            using (var smallBrush = new SolidBrush(AppColors.Subtitle))
            {
                g.DrawString("p\u0159esnost", smallFont, smallBrush, new RectangleF(centerX - 70, centerY + 8, 140, 20f), format);
            }
        }

        int textX = ring.Right + 34;
        int textWidth = card.Right - textX - 34;
        using (var headFont = Fonts.FontAt(22f, FontStyle.Bold))
        using (var headBrush = new SolidBrush(AppColors.Title))
        using (var textFont = Fonts.FontAt(15f, FontStyle.Regular))
        using (var textBrush = new SolidBrush(AppColors.Body))
        {
            g.DrawString(correct + " z " + _questions.Length + " spr\u00E1vn\u011B", headFont, headBrush,
                new RectangleF(textX, ring.Y + 18, textWidth, 30f));
            string message = accuracy >= 0.85f ? "V\u00FDborn\u011B! Pravopis ti jde."
                : accuracy >= 0.6f ? "Dobr\u00E1 pr\u00E1ce \u2013 je\u0161t\u011B p\u00E1r pravidel procvi\u010Dit."
                : "Nevad\u00ED \u2013 projdi si pravidla a zkus to znovu.";
            string wrapped = TileGridScreen.WrapText(g, message, textFont, textWidth);
            g.DrawString(wrapped, textFont, textBrush, new RectangleF(textX, ring.Y + 58, textWidth, 76f));
        }

        // Pasy s pomerem spravnych a spatnych odpovedi.
        int bandY = ring.Bottom + 26;
        int bandWidth = card.Width - 80;
        var band = new Rectangle(card.X + 40, bandY, bandWidth, 16);
        int wrong = _questions.Length - correct;
        using (var path = StartForm.RoundedRect(band, 8f))
        using (var background = new SolidBrush(Theme.Track))
        {
            g.FillPath(background, path);
        }
        if (correct > 0)
        {
            int correctWidth = (int)(bandWidth * (correct / (float)_questions.Length));
            var correctPart = new Rectangle(band.X, band.Y, Math.Max(16, correctWidth), band.Height);
            using (var path = StartForm.RoundedRect(correctPart, 8f))
            using (var brush = new SolidBrush(AppColors.Correct))
            {
                g.FillPath(brush, path);
            }
        }
        if (wrong > 0)
        {
            int wrongWidth = bandWidth - (int)(bandWidth * (correct / (float)_questions.Length));
            var wrongPart = new Rectangle(band.Right - Math.Max(16, wrongWidth), band.Y, Math.Max(16, wrongWidth), band.Height);
            using (var path = StartForm.RoundedRect(wrongPart, 8f))
            using (var brush = new SolidBrush(Color.FromArgb(232, 160, 170)))
            {
                g.FillPath(brush, path);
            }
        }

        PaintReview(g, card, bandY + 26);
        PaintRetry(g);
    }

    /// <summary>Seznam otazek v samostatnem pruhu s radky a oddelovaci.</summary>
    private void PaintReview(Graphics g, Rectangle card, int top)
    {
        var panel = new Rectangle(card.X + 22, top, card.Width - 44, card.Bottom - top - 16);
        PaintCard(g, panel, 18f, Theme.Panel, Theme.CardBorder, 10);

        int x = panel.X + 20;
        int headerY = panel.Y + 16;
        using (var labelFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var labelBrush = new SolidBrush(AppColors.Title))
        {
            g.DrawString("P\u0159ehled ot\u00E1zek", labelFont, labelBrush, new PointF(x, headerY));
        }

        int listTop = headerY + 30;
        int available = panel.Bottom - listTop - 16;
        int rows = _questions.Length;
        int rowHeight = Math.Max(16, Math.Min(30, available / rows));

        using (var numFont = Fonts.FontAt(12.5f, FontStyle.Regular))
        using (var okBrush = new SolidBrush(AppColors.Correct))
        using (var badBrush = new SolidBrush(AppColors.Wrong))
        using (var textBrush = new SolidBrush(AppColors.Body))
        using (var divider = new Pen(Theme.Line, 1f))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Near;
            format.LineAlignment = StringAlignment.Center;
            for (int i = 0; i < rows; i++)
            {
                int y = listTop + i * rowHeight;
                if (i > 0)
                {
                    g.DrawLine(divider, x + 24, y, panel.Right - 20, y);
                }
                bool ok = _answers[i] == _questions[i].Correct;
                g.DrawString((i + 1).ToString(), numFont, textBrush,
                    new RectangleF(x, y, 26f, rowHeight), format);
                g.DrawString(ok ? "\u2713" : "\u2717", numFont, ok ? okBrush : badBrush,
                    new RectangleF(x + 26f, y, 18f, rowHeight), format);
                string prompt = _questions[i].Prompt.Replace("\n", " ");
                if (prompt.Length > 56)
                {
                    prompt = prompt.Substring(0, 55) + "\u2026";
                }
                g.DrawString(prompt, numFont, textBrush,
                    new RectangleF(x + 50f, y, panel.Width - 72f, rowHeight), format);
            }
        }
    }

    private void PaintRetry(Graphics g)
    {
        Rectangle retry = RetryRect();
        PaintActionButton(g, retry, "Zp\u011Bt na pravidla", false);
    }
}
/// Obrazky kreslene pomoci GDI+ (zadne externi obrazkove soubory).
/// </summary>
public static class SubjectIconPainter
{
    public static void Paint(Graphics g, SubjectIcon icon, RectangleF r)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Min(r.Width, r.Height);
        var c = new PointF(r.X + r.Width / 2f, r.Y + r.Height / 2f);

        switch (icon)
        {
            case SubjectIcon.Czech:
                PaintCzech(g, c, s);
                break;
            case SubjectIcon.Chemistry:
                PaintChemistry(g, c, s);
                break;
            case SubjectIcon.Math:
                PaintMath(g, c, s);
                break;
            case SubjectIcon.Physics:
                PaintPhysics(g, c, s);
                break;
            case SubjectIcon.Biology:
                PaintBiology(g, c, s);
                break;
            case SubjectIcon.Geography:
                PaintGeography(g, c, s);
                break;
            case SubjectIcon.History:
                PaintHistory(g, c, s);
                break;
            case SubjectIcon.Settings:
                PaintSettingsIcon(g, c, s);
                break;
            case SubjectIcon.Pencil:
                PaintPencil(g, c, s);
                break;
        }
    }

    /// <summary>Mluvici bublina s "A" - cteni a psani.</summary>
    private static void PaintCzech(Graphics g, PointF c, float s)
    {
        using (var fill = new SolidBrush(Color.FromArgb(240, Color.White)))
        using (var outline = new Pen(Color.White, s * 0.03f))
        using (var path = new GraphicsPath())
        {
            var bubble = new RectangleF(c.X - s * 0.33f, c.Y - s * 0.27f, s * 0.66f, s * 0.50f);
            float d = s * 0.12f * 2;
            path.AddArc(bubble.X, bubble.Y, d, d, 180, 90);
            path.AddArc(bubble.Right - d, bubble.Y, d, d, 270, 90);
            path.AddArc(bubble.Right - d, bubble.Bottom - d, d, d, 0, 90);
            path.AddArc(bubble.X, bubble.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(fill, path);
            g.DrawPath(outline, path);

            using (var tail = new GraphicsPath())
            {
                tail.AddPolygon(new[]
                {
                    new PointF(c.X - s * 0.13f, bubble.Bottom - s * 0.04f),
                    new PointF(c.X + s * 0.02f, bubble.Bottom - s * 0.04f),
                    new PointF(c.X - s * 0.20f, bubble.Bottom + s * 0.20f)
                });
                tail.CloseFigure();
                g.FillPath(fill, tail);
            }
        }
        using (var letterFont = Fonts.FontAt(s * 0.34f, FontStyle.Bold))
        using (var letterBrush = new SolidBrush(Color.FromArgb(60, 110, 235)))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.DrawString("A", letterFont, letterBrush,
                new RectangleF(c.X - s * 0.33f, c.Y - s * 0.32f, s * 0.66f, s * 0.50f), format);
        }
    }

    /// <summary>K\u00E1dinka (Erlenmeyer) s kapalinou.</summary>
    private static void PaintChemistry(Graphics g, PointF c, float s)
    {
        using (var glass = new SolidBrush(Color.FromArgb(60, Color.White)))
        using (var liquid = new SolidBrush(Color.FromArgb(235, Color.White)))
        using (var outline = new Pen(Color.White, s * 0.035f))
        using (var flask = new GraphicsPath())
        {
            flask.AddPolygon(new[]
            {
                new PointF(c.X - s * 0.08f, c.Y - s * 0.30f),
                new PointF(c.X + s * 0.08f, c.Y - s * 0.30f),
                new PointF(c.X + s * 0.08f, c.Y - s * 0.14f),
                new PointF(c.X + s * 0.28f, c.Y + s * 0.24f),
                new PointF(c.X - s * 0.28f, c.Y + s * 0.24f),
                new PointF(c.X - s * 0.08f, c.Y - s * 0.14f)
            });
            flask.CloseFigure();
            g.FillPath(glass, flask);

            using (var liquidPath = new GraphicsPath())
            {
                liquidPath.AddPolygon(new[]
                {
                    new PointF(c.X - s * 0.20f, c.Y + s * 0.06f),
                    new PointF(c.X + s * 0.20f, c.Y + s * 0.06f),
                    new PointF(c.X + s * 0.28f, c.Y + s * 0.24f),
                    new PointF(c.X - s * 0.28f, c.Y + s * 0.24f)
                });
                liquidPath.CloseFigure();
                g.FillPath(liquid, liquidPath);
            }

            g.DrawPath(outline, flask);

            using (var bubbleBrush = new SolidBrush(Color.FromArgb(220, AppColors.GreenBottom)))
            {
                g.FillEllipse(bubbleBrush, c.X - s * 0.10f, c.Y + s * 0.10f, s * 0.055f, s * 0.055f);
                g.FillEllipse(bubbleBrush, c.X + s * 0.02f, c.Y + s * 0.14f, s * 0.04f, s * 0.04f);
                g.FillEllipse(bubbleBrush, c.X - s * 0.03f, c.Y + s * 0.17f, s * 0.03f, s * 0.03f);
            }
        }
    }

    /// <summary>Symboly +, \u2212, \u00D7, \u00F7 v zaoblenych dlazdicich.</summary>
    private static void PaintMath(Graphics g, PointF c, float s)
    {
        float gap = s * 0.045f;
        float tile = (s * 0.64f - gap) / 2f;
        float startX = c.X - (tile + gap / 2f);
        float startY = c.Y - (tile + gap / 2f);

        string[] symbols = { "+", "\u00D7", "\u2212", "\u00F7" };
        using (var tileBrush = new SolidBrush(Color.FromArgb(240, Color.White)))
        using (var tileEdge = new Pen(Color.White, s * 0.04f))
        using (var symbolBrush = new SolidBrush(AppColors.OrangeBottom))
        using (var symbolFont = Fonts.FontAt(tile * 0.66f, FontStyle.Bold))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            for (int i = 0; i < 4; i++)
            {
                float x = startX + (i % 2) * (tile + gap);
                float y = startY + (i / 2) * (tile + gap);
                var tileRect = new RectangleF(x, y, tile, tile);
                using (var path = TilePath(tileRect, tile * 0.25f))
                {
                    g.FillPath(tileBrush, path);
                    g.DrawPath(tileEdge, path);
                }
                g.DrawString(symbols[i], symbolFont, symbolBrush, tileRect, format);
            }
        }
    }

    /// <summary>Jadro s obehy - fyzika.</summary>
    private static void PaintPhysics(Graphics g, PointF c, float s)
    {
        using (var orbit = new Pen(Color.FromArgb(240, Color.White), s * 0.032f))
        using (var nucleus = new SolidBrush(Color.White))
        using (var glow = new SolidBrush(Color.FromArgb(235, Color.White)))
        {
            g.DrawEllipse(orbit, c.X - s * 0.31f, c.Y - s * 0.13f, s * 0.62f, s * 0.26f);
            g.DrawEllipse(orbit, c.X - s * 0.19f, c.Y - s * 0.31f, s * 0.38f, s * 0.62f);
            g.FillEllipse(nucleus, c.X - s * 0.09f, c.Y - s * 0.09f, s * 0.18f, s * 0.18f);

            g.FillEllipse(glow, c.X + s * 0.24f, c.Y - s * 0.055f, s * 0.075f, s * 0.075f);
            g.FillEllipse(glow, c.X - s * 0.29f, c.Y + s * 0.03f, s * 0.065f, s * 0.065f);
            g.FillEllipse(glow, c.X - s * 0.055f, c.Y - s * 0.27f, s * 0.06f, s * 0.06f);
        }
    }

    /// <summary>Mikroskop - prirodopis.</summary>
    private static void PaintBiology(Graphics g, PointF c, float s)
    {
        using (var body = new SolidBrush(Color.FromArgb(235, Color.White)))
        using (var glass = new SolidBrush(Color.FromArgb(70, Color.White)))
        using (var outline = new Pen(Color.White, s * 0.035f))
        {
            // Tubus mikroskopu (nakloneny smerem vpravo nahoru).
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(new[]
                {
                    new PointF(c.X - s * 0.05f, c.Y + s * 0.06f),
                    new PointF(c.X + s * 0.14f, c.Y - s * 0.30f),
                    new PointF(c.X + s * 0.25f, c.Y - s * 0.22f),
                    new PointF(c.X + s * 0.08f, c.Y + s * 0.11f)
                });
                path.CloseFigure();
                g.FillPath(body, path);
                g.DrawPath(outline, path);
            }
            // Okular nahore.
            g.FillEllipse(glass, c.X + s * 0.10f, c.Y - s * 0.36f, s * 0.16f, s * 0.09f);
            g.DrawEllipse(outline, c.X + s * 0.10f, c.Y - s * 0.36f, s * 0.16f, s * 0.09f);
            // Stolek (sklicko), na nem vzorek.
            using (var stage = new SolidBrush(Color.FromArgb(240, Color.White)))
            {
                g.FillRectangle(stage, c.X - s * 0.26f, c.Y + s * 0.10f, s * 0.34f, s * 0.06f);
            }
            using (var sample = new SolidBrush(Color.FromArgb(220, 255, 214, 150)))
            {
                g.FillEllipse(sample, c.X - s * 0.15f, c.Y + s * 0.02f, s * 0.10f, s * 0.07f);
            }
            // Zakladna a stojan.
            using (var stand = new SolidBrush(Color.FromArgb(240, Color.White)))
            {
                g.FillRectangle(stand, c.X - s * 0.06f, c.Y + s * 0.16f, s * 0.07f, s * 0.18f);
                using (var basePath = new GraphicsPath())
                {
                    basePath.AddPolygon(new[]
                    {
                        new PointF(c.X - s * 0.30f, c.Y + s * 0.40f),
                        new PointF(c.X + s * 0.20f, c.Y + s * 0.40f),
                        new PointF(c.X + s * 0.24f, c.Y + s * 0.32f),
                        new PointF(c.X - s * 0.26f, c.Y + s * 0.32f)
                    });
                    basePath.CloseFigure();
                    g.FillPath(stand, basePath);
                }
            }
        }
    }

    /// <summary>Globus se svetadily - zemepis.</summary>
    private static void PaintGeography(Graphics g, PointF c, float s)
    {
        using (var globe = new SolidBrush(Color.FromArgb(235, Color.White)))
        using (var land = new SolidBrush(Color.FromArgb(200, 86, 214, 158)))
        using (var stand = new Pen(Color.White, s * 0.04f))
        {
            float d = s * 0.58f;
            var rect = new RectangleF(c.X - d / 2f, c.Y - d / 2f - s * 0.04f, d, d);
            g.FillEllipse(globe, rect);
            g.DrawEllipse(stand, rect);
            // Svetadily jako nepravidelne "skvrny".
            g.FillClosedCurve(land, new[]
            {
                new PointF(rect.X + d * 0.30f, rect.Y + d * 0.22f),
                new PointF(rect.X + d * 0.62f, rect.Y + d * 0.28f),
                new PointF(rect.X + d * 0.58f, rect.Y + d * 0.44f),
                new PointF(rect.X + d * 0.36f, rect.Y + d * 0.40f),
            });
            g.FillClosedCurve(land, new[]
            {
                new PointF(rect.X + d * 0.44f, rect.Y + d * 0.52f),
                new PointF(rect.X + d * 0.72f, rect.Y + d * 0.60f),
                new PointF(rect.X + d * 0.64f, rect.Y + d * 0.80f),
                new PointF(rect.X + d * 0.42f, rect.Y + d * 0.72f),
            });
            // Stojan globusu.
            g.DrawLine(stand, c.X, rect.Bottom, c.X, rect.Bottom + s * 0.14f);
            g.DrawLine(stand, c.X - s * 0.14f, rect.Bottom + s * 0.14f, c.X + s * 0.14f, rect.Bottom + s * 0.14f);
        }
    }

    /// <summary>Kniha s otevrenymi stranami - dejepis.</summary>
    private static void PaintHistory(Graphics g, PointF c, float s)
    {
        using (var pageLeft = new SolidBrush(Color.FromArgb(240, Color.White)))
        using (var pageRight = new SolidBrush(Color.FromArgb(225, Color.White)))
        using (var spine = new Pen(Color.FromArgb(200, 150, 120, 60), s * 0.03f))
        using (var outline = new Pen(Color.White, s * 0.035f))
        using (var line = new Pen(Color.FromArgb(150, 120, 96, 60), s * 0.022f))
        {
            // Dve otevrene strany naklonene do V.
            var leftPage = new[]
            {
                new PointF(c.X - s * 0.30f, c.Y - s * 0.18f),
                new PointF(c.X, c.Y - s * 0.26f),
                new PointF(c.X, c.Y + s * 0.24f),
                new PointF(c.X - s * 0.28f, c.Y + s * 0.34f)
            };
            var rightPage = new[]
            {
                new PointF(c.X, c.Y - s * 0.26f),
                new PointF(c.X + s * 0.30f, c.Y - s * 0.18f),
                new PointF(c.X + s * 0.28f, c.Y + s * 0.34f),
                new PointF(c.X, c.Y + s * 0.24f)
            };
            using (var p = new GraphicsPath())
            {
                p.AddPolygon(leftPage);
                p.CloseFigure();
                g.FillPath(pageLeft, p);
                g.DrawPath(outline, p);
            }
            using (var p = new GraphicsPath())
            {
                p.AddPolygon(rightPage);
                p.CloseFigure();
                g.FillPath(pageRight, p);
                g.DrawPath(outline, p);
            }
            g.DrawLine(spine, c.X, c.Y - s * 0.26f, c.X, c.Y + s * 0.24f);
            for (int i = 0; i < 3; i++)
            {
                float y = c.Y - s * 0.10f + i * s * 0.10f;
                g.DrawLine(line, c.X - s * 0.24f, y, c.X - s * 0.06f, y - s * 0.04f);
                g.DrawLine(line, c.X + s * 0.06f, y - s * 0.04f, c.X + s * 0.24f, y);
            }
        }
    }

    /// <summary>Ozubene kolecko pro dlazdici "Nastaven\u00ED".</summary>
    private static void PaintSettingsIcon(Graphics g, PointF c, float s)
    {
        using (var disc = new SolidBrush(Color.FromArgb(70, Color.White)))
        {
            g.FillEllipse(disc, c.X - s * 0.40f, c.Y - s * 0.40f, s * 0.80f, s * 0.80f);
        }
        AppScreen.PaintGear(g, new RectangleF(c.X - s * 0.28f, c.Y - s * 0.28f, s * 0.56f, s * 0.56f), Color.White);
    }

    /// <summary>Jednoduchy tuzka/kontrolni ikona pro ucebni stranky.</summary>
    private static void PaintPencil(Graphics g, PointF c, float s)
    {
        using (var body = new SolidBrush(Color.FromArgb(90, Color.White)))
        using (var tip = new SolidBrush(Color.White))
        using (var outline = new Pen(Color.White, s * 0.03f))
        {
            var points = new[]
            {
                new PointF(c.X - s * 0.30f, c.Y - s * 0.06f),
                new PointF(c.X + s * 0.06f, c.Y - s * 0.30f),
                new PointF(c.X + s * 0.30f, c.Y - s * 0.16f),
                new PointF(c.X - s * 0.06f, c.Y + s * 0.10f)
            };
            g.FillPolygon(body, points);
            g.DrawPolygon(outline, points);
        }
    }

    private static GraphicsPath TilePath(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        float d = radius * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

