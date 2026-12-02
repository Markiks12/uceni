using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Panel nastaveni. Otevre se nad aktualni obrazovkou jako vrstva, takze se nikam
/// neprechazi a po zavreni je uzivatel presne tam, kde byl. Daji se tu prepnout
/// svetly a tmavy rezim, velikost pisma, animace, konfety, zvuk, pamat poctu
/// otazek a automaticke odhalovani kroku. Pod panelem je jemna zatmavaci clona.
/// </summary>
public sealed class ThemeSettingsOverlay : Control
{
    private const string Key = "uceni-nastaveni";

    /// <summary>Kolik radku s prepinacem panel ma.</summary>
    public const int ToggleCount = 6;

    // Poradi prepinacu.
    public const int RowAnimations = 0;
    public const int RowConfetti = 1;
    public const int RowSound = 2;
    public const int RowRememberCount = 3;
    public const int RowStudySteps = 4;
    public const int RowClickSound = 5;

    private readonly Timer _timer;
    private readonly float[] _hover;

    private float _appear;
    private float _glowDone;
    private float _glowReset;
    private float _glowClose;
    private bool _doneHover;
    private bool _resetHover;
    private bool _closeHover;
    private int _hoverItem = -1;

    // Rozvrzeni panelu.
    private Rectangle _panel;
    private Rectangle[] _themeRects;
    private Rectangle[] _fontRects;
    private Rectangle[] _toggleRects;
    private Rectangle _doneRect;
    private Rectangle _resetRect;

    private Rectangle _lastLayoutRect;
    private bool _firstPaint = true;
    private bool _closing;

    public ThemeSettingsOverlay()
    {
        Dock = DockStyle.Fill;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable, true);
        BackColor = Color.FromArgb(16, 20, 30);
        TabStop = true;
        _hover = new float[16];
        for (int i = 0; i < _hover.Length; i++)
        {
            _hover[i] = 0f;
        }
        _timer = new Timer();
        _timer.Interval = 16;
        _timer.Tick += delegate { Tick(); };
    }

    // ---- otevreni a zavreni ---------------------------------------------

    /// <summary>Je nastaveni v tomto okne otevrene?</summary>
    public static bool IsOpenIn(StartForm form)
    {
        if (form == null) return false;
        return form.SettingsOpen;
    }

    /// <summary>Otevre nastaveni nad aktualni obrazovkou.</summary>
    public static bool OpenIn(StartForm form)
    {
        if (form == null || form.SettingsOpen) return false;
        var overlay = new ThemeSettingsOverlay();
        form.Controls.Add(overlay);
        overlay.BringToFront();
        overlay.OnShownInHost();
        form.RegisterSettings(overlay);
        return true;
    }

    /// <summary>Zavre nastaveni a vrati uzivateli obrazovku pod nim.</summary>
    public static bool CloseIn(StartForm form)
    {
        if (form == null) return false;
        return form.CloseSettings();
    }

    /// <summary>Otevira nebo zavira panel nastaveni.</summary>
    public static void ToggleIn(StartForm form)
    {
        if (form == null) return;
        if (form.SettingsOpen)
        {
            form.CloseSettings();
        }
        else
        {
            form.OpenSettings();
        }
    }

    /// <summary>Ma okno otevreny panel nastaveni?</summary>
    public static bool IsShown(StartForm form)
    {
        return form != null && form.SettingsOpen;
    }

    public void OnShownInHost()
    {
        _appear = 0f;
        _timer.Start();
        // Panel je pripojeny pozde - rozvrzeni se musi udelat hned, ne az pri
        // prvnim kresleni, aby mel svou plochu jeste pred prvnim snimkem.
        PerformLayout();
        Invalidate();
        Focus();
    }

    /// <summary>Zavre panel a hned ho vyhodi z okna (dalsi snimek uz ho neobsahuje).</summary>
    public void ClosePanel()
    {
        _closing = true;
        CloseNow();
    }

    /// <summary>Plynule zmizi a pak se vyhodi z okna (po kliknuti Hotovo nebo Zpet).</summary>
    public void FadeOutAndClose()
    {
        _closing = true;
        _timer.Start();
    }

    private void CloseNow()
    {
        _timer.Stop();
        _timer.Dispose();
        StartForm form = Parent as StartForm;
        if (form != null)
        {
            form.MarkSettingsShown(false);
            form.RegisterSettings(null);
        }
        Dispose();
        // Obrazovka pod panelem se musi znovu vykreslit bez clony.
        if (form != null)
        {
            form.Invalidate(true);
        }
    }

    // ---- casovac ---------------------------------------------------------

    private void Tick()
    {
        bool busy = false;
        if (_closing)
        {
            if (_appear > 0f)
            {
                _appear = Math.Max(0f, _appear - 0.2f);
                InvalidateVisual();
            }
            if (_appear <= 0f)
            {
                CloseNow();
            }
            return;
        }
        if (_appear < 1f)
        {
            _appear = Math.Min(1f, _appear + 0.16f);
            busy = true;
        }
        busy |= Glide(ref _glowDone, _doneHover ? 1f : 0f);
        busy |= Glide(ref _glowReset, _resetHover ? 1f : 0f);
        busy |= Glide(ref _glowClose, _closeHover ? 1f : 0f);
        for (int i = 0; i < _hover.Length; i++)
        {
            float target = (_hoverItem == i) ? 1f : 0f;
            if (Math.Abs(_hover[i] - target) >= 0.01f)
            {
                _hover[i] = Ease.Approach(_hover[i], target, 0.18f);
                busy = true;
            }
            else if (_hover[i] != target)
            {
                _hover[i] = target;
            }
        }
        // Kresli se jen kdyz se neco hybe; pri otevreni se kresli cele.
        if (busy || _firstPaint) InvalidateVisual();
        _firstPaint = false;
        if (!busy) _timer.Stop();
    }

    private static bool Glide(ref float value, float target)
    {
        if (Math.Abs(value - target) >= 0.01f)
        {
            value = Ease.Approach(value, target, 0.18f);
            return true;
        }
        if (value != target) value = target;
        return false;
    }

    // ---- rozvrzeni -------------------------------------------------------

    /// <summary>Obdelnik panelu se pocita ze stale velikosti okna.</summary>
    public Rectangle PanelRect()
    {
        LayoutPanel();
        return _panel;
    }

    /// <summary>Poloha prepinace podle poradi (0 = animace, 1 = konfety, ...).</summary>
    public Rectangle ToggleRect(int index)
    {
        LayoutPanel();
        if (index < 0 || index >= _toggleRects.Length) return Rectangle.Empty;
        return _toggleRects[index];
    }

    /// <summary>Mala dlazdice se dvema volbami rezimu.</summary>
    public Rectangle ThemeRect(int index)
    {
        LayoutPanel();
        if (index < 0 || index >= _themeRects.Length) return Rectangle.Empty;
        return _themeRects[index];
    }

    /// <summary>Volba velikosti pisma (0 = mala, 1 = normalni, 2 = velka).</summary>
    public Rectangle FontRect(int index)
    {
        LayoutPanel();
        if (index < 0 || index >= _fontRects.Length) return Rectangle.Empty;
        return _fontRects[index];
    }

    public Rectangle DoneRect()
    {
        LayoutPanel();
        return _doneRect;
    }

    public Rectangle ResetRect()
    {
        LayoutPanel();
        return _resetRect;
    }

    public Rectangle CloseRect()
    {
        LayoutPanel();
        return new Rectangle(_panel.Right - 44, _panel.Y + 18, 30, 30);
    }

    private void LayoutPanel()
    {
        LayoutPanel(ClientRectangle);
    }

    private void LayoutPanel(Rectangle bounds)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        if (_lastLayoutRect == bounds && _panel.Width > 0) return;
        _lastLayoutRect = bounds;

        const int width = 620;
        const int height = 780;
        int w = Math.Min(width, bounds.Width - 40);
        if (w < 360) w = Math.Max(1, bounds.Width - 8);
        int h = Math.Min(height, bounds.Height - 40);
        _panel = new Rectangle(bounds.X + (bounds.Width - w) / 2, bounds.Y + (bounds.Height - h) / 2, w, h);

        int x = _panel.X + 30;
        int contentWidth = _panel.Width - 60;
        // Rovna se s kreslenim: nad dlazdicemi je jeste popisek sekce VZHLED.
        int y = _panel.Y + 94 + 28;

        // Rezimy - dve poloviny sirky (pod nimi jsou jeste popisky).
        int gap = 16;
        int half = (contentWidth - gap) / 2;
        int tileHeight = 112;
        _themeRects = new Rectangle[]
        {
            new Rectangle(x, y, half, tileHeight),
            new Rectangle(x + half + gap, y, contentWidth - half - gap, tileHeight),
        };
        y += tileHeight + 50;

        // Velikost pisma - tri stejne dilky.
        int segHeight = 34;
        int segGap = 8;
        int segWidth = (contentWidth - segGap * 2) / 3;
        _fontRects = new Rectangle[3];
        for (int i = 0; i < 3; i++)
        {
            _fontRects[i] = new Rectangle(x + i * (segWidth + segGap), y, segWidth, segHeight);
        }
        y += segHeight + 26 + 26;

        // Prepinace.
        _toggleRects = new Rectangle[ToggleCount];
        int toggleWidth = 50;
        int toggleHeight = 26;
        for (int i = 0; i < ToggleCount; i++)
        {
            _toggleRects[i] = new Rectangle(x + contentWidth - toggleWidth, y + i * 46 + 8, toggleWidth, toggleHeight);
        }

        // Spodni tlacitka.
        int buttonsY = _panel.Bottom - 64;
        _doneRect = new Rectangle(x + contentWidth - 200, buttonsY, 200, 46);
        _resetRect = new Rectangle(x, buttonsY, 160, 46);
    }

    // ---- mys -------------------------------------------------------------

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        LayoutPanel();
        int item = HitItem(e.Location);
        if (item != _hoverItem)
        {
            _hoverItem = item;
            _timer.Start();
        }
        _doneHover = _doneRect.Contains(e.Location);
        _resetHover = _resetRect.Contains(e.Location);
        _closeHover = CloseRect().Contains(e.Location);
        _timer.Start();
        Cursor = HitClickable(e.Location) ? Cursors.Hand : Cursors.Default;
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverItem = -1;
        _doneHover = false;
        _resetHover = false;
        _closeHover = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    private int HitItem(Point p)
    {
        for (int i = 0; i < _themeRects.Length; i++)
        {
            if (_themeRects[i].Contains(p)) return i;
        }
        for (int i = 0; i < _fontRects.Length; i++)
        {
            if (_fontRects[i].Contains(p)) return 2 + i;
        }
        // Radky prepinacu se ovladaji kliknutim na cely radek, ne jen na kolecko.
        for (int i = 0; i < _toggleRects.Length; i++)
        {
            Rectangle row = ToggleRowRect(i);
            if (row.Contains(p)) return 5 + i;
        }
        return -1;
    }

    /// <summary>Cely radek s prepinacem (nadpis, popis i kolecko).</summary>
    public Rectangle ToggleRowRect(int index)
    {
        if (index < 0 || index >= _toggleRects.Length) return Rectangle.Empty;
        Rectangle toggle = _toggleRects[index];
        int innerWidth = _panel.Width - 60;
        int left = toggle.X - (innerWidth - 50);
        return new Rectangle(left, toggle.Y - 8, innerWidth, 40);
    }

    /// <summary>Miri mys na neco, co jde v panelu kliknout?</summary>
    public bool HitClickableAt(Point p)
    {
        LayoutPanel();
        return HitClickable(p);
    }

    /// <summary>Prekresleni panelu, ktery je kresleny obrazovkou.</summary>
    public void InvalidateVisual()
    {
        StartForm form = Parent as StartForm;
        if (form != null)
        {
            form.Invalidate();
        }
    }

    private bool HitClickable(Point p)
    {
        if (CloseRect().Contains(p)) return true;
        if (_doneRect.Contains(p)) return true;
        if (_resetRect.Contains(p)) return true;
        return HitItem(p) >= 0;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        LayoutPanel();
        if (CloseRect().Contains(e.Location) || _doneRect.Contains(e.Location))
        {
            FadeOutAndClose();
            return;
        }
        int item = HitItem(e.Location);
        if (item < 0)
        {
            if (_resetRect.Contains(e.Location))
            {
                ResetDefaults();
                return;
            }
            // Klik mimo panel nastaveni jen zavre.
            if (!_panel.Contains(e.Location))
            {
                FadeOutAndClose();
            }
            return;
        }
        ClickItem(item);
    }

    private void ClickItem(int item)
    {
        if (item < 2)
        {
            SetDark(item == 1);
        }
        else if (item < 5)
        {
            AppSettings.FontScale = item - 2;
            Fonts.Refresh();
            Apply(true);
        }
        else
        {
            Toggle(item - 5);
        }
    }

    private void Toggle(int row)
    {
        if (row == RowAnimations) AppSettings.Animations = !AppSettings.Animations;
        else if (row == RowConfetti) AppSettings.Confetti = !AppSettings.Confetti;
        else if (row == RowSound) AppSettings.Sound = !AppSettings.Sound;
        else if (row == RowRememberCount) AppSettings.RememberCount = !AppSettings.RememberCount;
        else if (row == RowStudySteps) AppSettings.StudyStepsAuto = !AppSettings.StudyStepsAuto;
        else if (row == RowClickSound) AppSettings.SoundClicks = !AppSettings.SoundClicks;
        Apply(false);
    }

    public void SetDark(bool dark)
    {
        Theme.Dark = dark;
        AppSettings.DarkMode = dark;
        Apply(true);
    }

    /// <summary>Otevreny panel se po zmene vzhledu musi prekreslit cely (barvy, nahledy).</summary>
    public void RefreshVisual()
    {
        _lastLayoutRect = Rectangle.Empty;
        Invalidate();
    }

    /// <summary>Prekresli jen plochu pod panelem - bez prochazeni ovladacich prvku.</summary>
    private void RefreshHost()
    {
        StartForm form = Parent as StartForm;
        if (form == null) return;
        form.Invalidate(true);
        if (form.TopLevelControl != null)
        {
            form.TopLevelControl.Update();
        }
    }

    /// <summary>
    /// Otestuje prepnuti rezimu bez prace s diskem: prekresli pouze panel a
    /// obrazovku vedle.
    /// </summary>
    public void PreviewDark(bool dark)
    {
        Theme.Dark = dark;
        AppSettings.DarkMode = dark;
        foreach (Control c in Controls)
        {
            if (c != null && !c.IsDisposed) c.Invalidate(true);
        }
        RefreshVisual();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) Invalidate();
    }

    /// <summary>Ulozi nastaveni a prekresli obrazovky pod panelem.</summary>
    private void Apply(bool recolor)
    {
        AppSettings.Save();
        Fonts.Refresh();
        Control holder = Parent;
        StartForm form = holder as StartForm;
        if (form != null)
        {
            if (recolor)
            {
                form.BackColor = Theme.BackgroundTop;
            }
            RefreshHost();
        }
        RefreshVisual();
    }

    private void ResetDefaults()
    {
        AppSettings.Reset();
        Fonts.Refresh();
        RefreshHost();
        RefreshVisual();
    }

    // ---- klavesnice ------------------------------------------------------

    protected override bool IsInputKey(Keys keyData)
    {
        return true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape)
        {
            FadeOutAndClose();
        }
        else if (e.KeyCode == Keys.D)
        {
            SetDark(!Theme.Dark);
        }
    }

    // ---- kresleni --------------------------------------------------------

    public void PaintOnto(Graphics g, Rectangle bounds)
    {
        var state = g.Save();
        g.TranslateTransform(bounds.X, bounds.Y);
        g.SetClip(new Rectangle(0, 0, bounds.Width, bounds.Height));
        // Pri zavreni se panel jen vytrati - klicova slova a carkovani uz ne, aby se nic neprekryvalo pres obrazovku.
        float vis = Ease.Out(Math.Max(0f, Math.Min(1f, _appear)));
        int alpha = (int)(148 * vis);
        using (var brush = new SolidBrush(Color.FromArgb(alpha, 8, 12, 22)))
        {
            g.FillRectangle(brush, new Rectangle(0, 0, bounds.Width, bounds.Height));
        }
        PaintPanel(g, bounds, vis);
        g.Restore(state);
    }

    /// <summary>Mys nad panelem, ktery je kresleny obrazovkou (panel sam neni v okne).</summary>
    public void MouseAt(Point p, bool inside)
    {
        if (inside)
        {
            LayoutPanel();
            int item = HitItem(p);
            if (item != _hoverItem)
            {
                _hoverItem = item;
                _timer.Start();
            }
            _doneHover = _doneRect.Contains(p);
            _resetHover = _resetRect.Contains(p);
            _closeHover = CloseRect().Contains(p);
            _timer.Start();
            return;
        }
        if (_hoverItem != -1 || _doneHover || _resetHover || _closeHover)
        {
            _hoverItem = -1;
            _doneHover = false;
            _resetHover = false;
            _closeHover = false;
            InvalidateVisual();
        }
    }

    /// <summary>Kliknuti na panel, ktery je kresleny obrazovkou.</summary>
    public void ClickAt(Point p)
    {
        LayoutPanel();
        if (CloseRect().Contains(p) || _doneRect.Contains(p))
        {
            FadeOutAndClose();
            return;
        }
        if (_resetRect.Contains(p))
        {
            ResetDefaults();
            return;
        }
        int item = HitItem(p);
        if (item >= 0)
        {
            ClickItem(item);
            return;
        }
        // Klik mimo panel nastaveni jen zavre.
        if (!_panel.Contains(p))
        {
            FadeOutAndClose();
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        int alpha = (int)(148 * Math.Max(0f, Math.Min(1f, _appear)));
        using (var brush = new SolidBrush(Color.FromArgb(alpha, 8, 12, 22)))
        {
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        PaintPanel(g, ClientRectangle, Ease.Out(Math.Max(0f, Math.Min(1f, _appear))));
    }

    /// <summary>Vsechno kresleni panelu v prostoru daneho obdelniku (0,0 = levy horni roh).</summary>
    private void PaintPanel(Graphics g, Rectangle bounds, float vis)
    {
        LayoutPanel(bounds);

        int lift = (int)((1f - vis) * 28f);
        var panel = new Rectangle(_panel.X, _panel.Y - lift, _panel.Width, _panel.Height);

        using (var shadowPath = StartForm.RoundedRect(new Rectangle(panel.X - 8, panel.Y + 14, panel.Width + 16, panel.Height), 30f))
        using (var shadow = new SolidBrush(Color.FromArgb((int)(vis * 110), 0, 0, 0)))
        {
            g.FillPath(shadow, shadowPath);
        }
        using (var path = StartForm.RoundedRect(panel, 26f))
        using (var fill = new LinearGradientBrush(panel, Lighten(Theme.Card, 12), Theme.Card, LinearGradientMode.Vertical))
        using (var border = new Pen(Theme.CardBorder, 1.4f))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        // Pruh barev nahore.
        var ribbon = new Rectangle(panel.X + 2, panel.Y + 2, panel.Width - 4, 8);
        using (var rib = new LinearGradientBrush(ribbon,
            Color.FromArgb(118, 162, 255), Color.FromArgb(236, 112, 186), LinearGradientMode.Horizontal))
        using (var ribPath = StartForm.RoundedRect(ribbon, 4f))
        {
            g.FillPath(rib, ribPath);
        }

        int x = panel.X + 30;
        int contentWidth = panel.Width - 60;

        PaintTitle(g, x, panel.Y + 30, contentWidth);

        int y = panel.Y + 94;
        PaintSectionLabel(g, x, y, contentWidth, "Vzhled");
        y += 28;
        PaintThemeChoices(g, y);
        y += 112 + 50;
        PaintFontChoices(g, y);
        y += 34 + 26;

        // Nadpis sekce a radky prepinacu se zarovnavaji s vykreslenymi prvky.
        PaintSectionLabel(g, x, y, contentWidth, "Chov\u00E1n\u00ED");
        y += 26;
        for (int i = 0; i < ToggleCount; i++)
        {
            PaintToggleRow(g, i, x, y + i * 46);
        }

        PaintDoneButton(g, panel);
        PaintResetButton(g, panel);
    }

    private static Color Lighten(Color color, int amount)
    {
        return Color.FromArgb(
            Math.Min(255, color.R + amount),
            Math.Min(255, color.G + amount),
            Math.Min(255, color.B + amount));
    }

    private void PaintTitle(Graphics g, int x, int y, int width)
    {
        using (var icon = new SolidBrush(AppColors.AccentSoft))
        {
            g.FillEllipse(icon, x, y, 34, 34);
        }
        AppScreen.PaintGear(g, new RectangleF(x + 6, y + 6, 22, 22), AppColors.AccentBottom);
        using (var font = Fonts.Bold(24f))
        using (var brush = new SolidBrush(AppColors.Title))
        {
            g.DrawString("Nastaven\u00ED", font, brush, new PointF(x + 46, y - 2));
        }
        using (var font = Fonts.Regular(13f))
        using (var brush = new SolidBrush(AppColors.Subtitle))
        {
            g.DrawString("Vzhled, p\u00EDsmo a chov\u00E1n\u00ED aplikace \u2013 zm\u011Bny plat\u00ED hned.",
                font, brush, new PointF(x + 46, y + 27));
        }
        PaintClose(g, CloseRect());
    }

    private void PaintClose(Graphics g, Rectangle rect)
    {
        float glow = _glowClose;
        using (var fill = new SolidBrush(Ease.Mix(Theme.Soft, Theme.SoftHover, glow)))
        using (var path = StartForm.RoundedRect(rect, 15f))
        {
            g.FillPath(fill, path);
        }
        using (var pen = new Pen(Ease.Mix(AppColors.Subtitle, AppColors.Wrong, glow), 2f))
        {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            g.DrawLine(pen, rect.X + 10, rect.Y + 10, rect.Right - 10, rect.Bottom - 10);
            g.DrawLine(pen, rect.Right - 10, rect.Y + 10, rect.X + 10, rect.Bottom - 10);
        }
    }

    private void PaintSectionLabel(Graphics g, int x, int y, int width, string text)
    {
        string upper = text.ToUpperInvariant();
        using (var font = Fonts.Bold(11.5f))
        using (var brush = new SolidBrush(AppColors.Subtitle))
        {
            g.DrawString(upper, font, brush, new PointF(x, y));
            float lineStart = x + g.MeasureString(upper, font).Width + 14f;
            using (var line = new Pen(Theme.Line, 1f))
            {
                g.DrawLine(line, lineStart, y + 7f, x + width, y + 7f);
            }
        }
    }

    private void PaintThemeChoices(Graphics g, int y)
    {
        // Pod kartami je jeste popisek a poznamka - karty proto kreslime jen do vysky 52 bodu.
        // Tak se nic neprekryva ani nekresli mimo svou dlazdici.
        for (int i = 0; i < _themeRects.Length; i++)
        {
            bool chosen = (i == 0 && !Theme.Dark) || (i == 1 && Theme.Dark);
            Rectangle tile = _themeRects[i];
            var preview = new Rectangle(tile.X, y, tile.Width, 52);
            PaintPreviewCard(g, preview, i == 0, chosen, Ease.Out(_hover[i]), tile);
        }
    }

    /// <summary>
    /// Mini nahled obrazovky podle rezimu, aby bylo videt, jak vypada.
    /// Nahled je jen v horni casti dlazdice, pod nim zustava mesto na popisek a poznamku.
    /// </summary>
    private void PaintPreviewCard(Graphics g, Rectangle preview, bool light, bool chosen, float hover,
        Rectangle slot)
    {
        Color bgTop = light ? Color.FromArgb(250, 251, 255) : Color.FromArgb(30, 37, 52);
        Color bgBottom = light ? Color.FromArgb(232, 238, 252) : Color.FromArgb(14, 18, 28);
        Color card = light ? Color.White : Color.FromArgb(42, 50, 70);
        Color lineColor = light ? Color.FromArgb(226, 232, 245) : Color.FromArgb(62, 72, 98);
        Color text = light ? Color.FromArgb(120, 136, 172) : Color.FromArgb(150, 164, 196);
        Color accent = light ? Color.FromArgb(70, 116, 236) : Color.FromArgb(122, 160, 255);

        int lift = (int)(hover * 2f);
        var cardRect = new Rectangle(preview.X, preview.Y - lift, preview.Width, preview.Height);
        using (var shadow = new SolidBrush(Color.FromArgb((int)(26 + hover * 16), 10, 16, 32)))
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(cardRect.X + 2, cardRect.Y + 5, cardRect.Width - 4, cardRect.Height), 12f))
        using (var path = StartForm.RoundedRect(cardRect, 12f))
        using (var fill = new LinearGradientBrush(cardRect, bgTop, bgBottom, LinearGradientMode.Vertical))
        using (var border = new Pen(chosen ? accent : Theme.CardBorder, chosen ? 2.2f : 1.2f))
        {
            g.FillPath(shadow, shadowPath);
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }
        int pad = 10;
        var inner = new Rectangle(cardRect.X + pad, cardRect.Y + pad, cardRect.Width - pad * 2, cardRect.Height - pad * 2);
        using (var barPath = StartForm.RoundedRect(new Rectangle(inner.X, inner.Y, inner.Width, 6), 3f))
        using (var bar = new SolidBrush(text))
        {
            g.FillPath(bar, barPath);
        }
        int rowGap = 5;
        int tileWidth = (inner.Width - rowGap) / 2;
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                var tileRect = new Rectangle(inner.X + c * (tileWidth + rowGap), inner.Y + 12 + r * 14, tileWidth, 11);
                using (var tilePath = StartForm.RoundedRect(tileRect, 4f))
                using (var tileFill = new SolidBrush(card))
                using (var tileBorder = new Pen(lineColor, 1f))
                {
                    g.FillPath(tileFill, tilePath);
                    g.DrawPath(tileBorder, tilePath);
                }
            }
        }

        if (chosen)
        {
            // Zeleny "fajfkovy" krouzek v pravem hornim rohu.
            var badge = new Rectangle(cardRect.Right - 22, cardRect.Y + 4, 17, 17);
            AppScreen.PaintBadge(g, badge, AppColors.Correct, "\u2713", Color.White, 9f);
        }

        string label = light ? "Sv\u011Btl\u00FD re\u017Eim" : "Tmav\u00FD re\u017Eim";
        string note = light ? "pro den a jasn\u00E9 prost\u0159ed\u00ED" : "pro ve\u010Der, na o\u010Di";
        // Popisek a poznamka jsou az POD nahledem, aby je nahled neprekryl.
        int labelY = preview.Bottom + 6;
        using (var font = Fonts.Bold(14f))
        using (var brush = new SolidBrush(AppColors.Title))
        {
            // Vyskovy stred popisku = stred horni poloviny mista pod nahledem (text zustava cely uvnitr).
            g.DrawString(label, font, brush, new RectangleF(slot.X, labelY, slot.Width, 22f),
                StringFormat.GenericTypographic);
        }
        using (var font = Fonts.Regular(11.5f))
        using (var brush = new SolidBrush(AppColors.Subtitle))
        {
            g.DrawString(note, font, brush, new RectangleF(slot.X, labelY + 20f, slot.Width, 20f),
                StringFormat.GenericTypographic);
        }
    }

    private void PaintFontChoices(Graphics g, int y)
    {
        // Popisek "Velikost pisma" a aktualni hodnota jsou nad tlacitky.
        using (var font = Fonts.Bold(13f))
        using (var brush = new SolidBrush(AppColors.Body))
        {
            g.DrawString("Velikost p\u00EDsma", font, brush, new PointF(_fontRects[0].X, y - 24));
        }
        using (var font = Fonts.Bold(13f))
        using (var brush = new SolidBrush(AppColors.AccentBottom))
        {
            string current = AppSettings.FontName;
            float width = g.MeasureString(current, font).Width;
            g.DrawString(current, font, brush,
                new PointF(_fontRects[2].Right - width, y - 24));
        }
        float[] sizes = { 10f, 12.5f, 15.5f };
        for (int i = 0; i < _fontRects.Length; i++)
        {
            bool chosen = i == AppSettings.FontScale;
            float hover = Ease.Out(_hover[2 + i]);
            var segment = _fontRects[i];
            using (var path = StartForm.RoundedRect(segment, 17f))
            {
                if (chosen)
                {
                    using (var shadowPath = StartForm.RoundedRect(new Rectangle(segment.X, segment.Y + 2, segment.Width, segment.Height), 17f))
                    using (var shadow = new SolidBrush(Color.FromArgb(56, AppColors.AccentBottom)))
                    using (var fill = new LinearGradientBrush(segment, AppColors.AccentTop, AppColors.AccentBottom, LinearGradientMode.Vertical))
                    {
                        g.FillPath(shadow, shadowPath);
                        g.FillPath(fill, path);
                    }
                }
                else
                {
                    using (var fill = new SolidBrush(Ease.Mix(Theme.Soft, Theme.SoftHover, hover)))
                    using (var border = new Pen(Ease.Mix(Theme.Outline, Theme.ButtonBorderHover, hover), 1.2f))
                    {
                        g.FillPath(fill, path);
                        g.DrawPath(border, path);
                    }
                }
            }
            using (var font = Fonts.Bold(sizes[i]))
            using (var brush = new SolidBrush(chosen ? Color.White : AppColors.Body))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                g.DrawString(AppSettings.FontNames[i], font, brush, segment, format);
            }
        }
    }

    private void PaintToggleRow(Graphics g, int row, int x, int y)
    {
        Rectangle toggle = _toggleRects[row];
        bool on = ToggleValue(row);
        string title = ToggleTitle(row);
        string note = ToggleNote(row);

        using (var font = Fonts.Bold(13.5f))
        using (var brush = new SolidBrush(AppColors.Title))
        {
            g.DrawString(title, font, brush, new PointF(x, y + 2));
        }
        using (var font = Fonts.Regular(11.5f))
        using (var brush = new SolidBrush(AppColors.Subtitle))
        {
            g.DrawString(note, font, brush, new PointF(x, y + 22));
        }
        PaintSwitch(g, toggle, on, Ease.Out(_hover[5 + row]));
    }

    public static string ToggleTitle(int row)
    {
        if (row == RowAnimations) return "Animace";
        if (row == RowConfetti) return "Konfety";
        if (row == RowSound) return "Zvuky";
        if (row == RowRememberCount) return "Pamatovat po\u010Det ot\u00E1zek";
        if (row == RowStudySteps) return "Kroky v u\u010Den\u00ED samy";
        if (row == RowClickSound) return "Pipnut\u00ED v menu";
        return "";
    }

    public static string ToggleNote(int row)
    {
        if (row == RowAnimations) return "plynul\u00E9 p\u0159echody a rozsvicen\u00ED";
        if (row == RowConfetti) return "barevn\u00E9 pap\u00EDrky na konci testu";
        if (row == RowSound) return "kr\u00E1tk\u00E9 pipnut\u00ED u odpov\u011Bd\u00ED";
        if (row == RowRememberCount) return "zapamatovat 5 / 10 / 15 ot\u00E1zek";
        if (row == RowStudySteps) return "automatick\u00E9 odhalov\u00E1n\u00ED krok\u016F";
        if (row == RowClickSound) return "zvuk p\u0159i kliknut\u00ED na dla\u017Edici";
        return "";
    }

    public static bool ToggleValue(int row)
    {
        if (row == RowAnimations) return AppSettings.Animations;
        if (row == RowConfetti) return AppSettings.Confetti;
        if (row == RowSound) return AppSettings.Sound;
        if (row == RowRememberCount) return AppSettings.RememberCount;
        if (row == RowStudySteps) return AppSettings.StudyStepsAuto;
        if (row == RowClickSound) return AppSettings.SoundClicks;
        return false;
    }

    /// <summary>Prepni jeden radek s nastavenim (pro testy i klavesnici).</summary>
    public void ToggleValueAt(int row)
    {
        Toggle(row);
    }

    private static void PaintSwitch(Graphics g, Rectangle rect, bool on, float hover)
    {
        var body = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height);
        float radius = body.Height / 2f;
        using (var path = StartForm.RoundedRect(body, radius))
        {
            Color off = Theme.Dark ? Color.FromArgb(64, 74, 98) : Color.FromArgb(206, 214, 230);
            Color onColor = Color.FromArgb(70, 116, 236);
            using (var fill = new SolidBrush(on ? onColor : off))
            {
                g.FillPath(fill, path);
            }
            if (on)
            {
                using (var gloss = new LinearGradientBrush(body, Color.FromArgb(46, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.Vertical))
                {
                    g.FillPath(gloss, path);
                }
            }
        }
        int knobSize = body.Height - 8;
        // Pri prejeti mysi se kolecko jemne zvetsi - nikdy ne pres okraj.
        int grow = (int)(hover * 1f);
        int size = knobSize + grow;
        int knobX = on ? body.Right - size - 4 + (int)(hover * 1f) : body.X + 4 - (int)(hover * 1f);
        var knob = new Rectangle(knobX, body.Y + (body.Height - size) / 2, size, size);
        using (var shadow = new SolidBrush(Color.FromArgb(40, 10, 16, 32)))
        {
            g.FillEllipse(shadow, knob.X + 1, knob.Y + 2, size, size);
        }
        using (var knobBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(knobBrush, knob);
        }
    }

    private void PaintDoneButton(Graphics g, Rectangle panel)
    {
        AppScreen.PaintActionButton(g, _doneRect, "Hotovo", true, Ease.Out(_glowDone));
    }

    private void PaintResetButton(Graphics g, Rectangle panel)
    {
        AppScreen.PaintActionButton(g, _resetRect, "Obnovit v\u00FDchoz\u00ED", false, Ease.Out(_glowReset));
    }

    /// <summary>Pomocna metoda pro testy a klavesnici - prepne rezim.</summary>
    public void ToggleDark()
    {
        SetDark(!Theme.Dark);
    }
}
