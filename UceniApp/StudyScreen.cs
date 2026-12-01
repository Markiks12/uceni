using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Uceni krok za krokem. Ukaze jeden klicovy bod pravidla na velke karte, pod nim
/// priklad a jednoduche vysvetleni. Tlacitky "Dalsi" a "Zpet" se prochazi vsechny
/// body, na konci je moznost spustit test. Diky tomu se da ucit i bez testu.
/// </summary>
public class LessonStudyScreen : AppScreen
{
    private readonly LessonTopic _topic;
    private readonly DrawingPad _pad;
    private readonly Timer _animTimer;
    private int _step;
    private float _nextGlow;
    private bool _nextHover;
    private float _cardIntro;

    public LessonStudyScreen(LessonTopic topic)
    {
        _topic = topic;
        _pad = topic.HasPad ? new DrawingPad() : null;
        _animTimer = new Timer();
        _animTimer.Interval = 16;
        _animTimer.Tick += delegate { AnimTick(); };
    }

    public LessonTopic Topic
    {
        get { return _topic; }
    }

    /// <summary>Ktery bod pravidla je prave na obrazovce.</summary>
    public int Step
    {
        get { return _step; }
    }

    public int StepCount
    {
        get { return _topic.RuleTitles.Length; }
    }

    protected override string HeaderTitle
    {
        get { return _topic.Title; }
    }

    protected override string HeaderSubtitle
    {
        get { return "U\u010D se krok za krokem \u2013 bod " + (_step + 1) + " z " + StepCount; }
    }

    protected override void OnShownInWindow()
    {
        _cardIntro = 0f;
        _animTimer.Start();
    }

    protected override void OnLeavingScreen()
    {
        _animTimer.Stop();
        _animTimer.Dispose();
    }

    private void AnimTick()
    {
        bool busy = false;
        if (_cardIntro < 1f)
        {
            _cardIntro = Math.Min(1f, _cardIntro + 0.12f);
            busy = true;
        }
        float target = _nextHover ? 1f : 0f;
        if (Math.Abs(_nextGlow - target) >= 0.01f)
        {
            _nextGlow = Ease.Approach(_nextGlow, target, 0.15f);
            busy = true;
        }
        else if (_nextGlow != target)
        {
            _nextGlow = target;
        }

        int before = (int)(BackGlow * 100f);
        AnimateBaseHover();
        if ((int)(BackGlow * 100f) != before) busy = true;

        Invalidate();
        if (!busy)
        {
            _animTimer.Stop();
        }
    }

    // ---- rozvrzeni -------------------------------------------------------

    public int ContentWidth()
    {
        return Math.Min(Width - 96, 960);
    }

    /// <summary>Velka karta s pravidlem a prikladem.</summary>
    public Rectangle StudyCardRect()
    {
        int w = ContentWidth();
        int left = (Width - w) / 2;
        int top = ContentTop + 10;
        // Tlacitka i kolecka se vejdou pod kartu, takze staci male okraje na spodku.
        int bottom = Height - 40;
        int available = bottom - top;
        // Karta se prizpusobi tomu, co je na ni napsane - neni zbytecne vysoka
        // (prazdne misto), ani prilis nizka.
        int needed = ContentHeight() + 124;
        int height = Math.Max(240, Math.Min(available, needed));
        int cardWidth = w;
        if (_pad != null)
        {
            cardWidth = w - PadWidth() - 24;
        }
        // Cela skupina (karta + mezera + tlacitka + kolecka) se vycentruje svisle
        // v prostoru mezi hlavickou a spodkem, aby nebyla nalepena dole.
        int groupHeight = height + ButtonGap() + ButtonHeight() + 30 + DotDiameter() + 18;
        int extra = Math.Max(0, available - groupHeight);
        int cardTop = top + extra / 2;
        return new Rectangle(left, cardTop, cardWidth, height);
    }

    /// <summary>Kolik mista potrebuje text karty (nadpis + vysvetleni + priklad).</summary>
    private int ContentHeight()
    {
        int width = StudyCardWidth() - 64;
        using (var g = CreateGraphics())
        using (var titleFont = new Font("Segoe UI Semibold", 30f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var bodyFont = new Font("Segoe UI", 18f, FontStyle.Regular, GraphicsUnit.Pixel))
        {
            string title = TileGridScreen.WrapTextSafe(g, _topic.RuleTitles[_step], titleFont, width);
            string body = TileGridScreen.WrapTextSafe(g, _topic.Rules[_step], bodyFont, width);
            int titleLines = title.Split('\n').Length;
            int bodyLines = body.Split('\n').Length;
            return (int)(titleFont.GetHeight(g) * titleLines + bodyFont.GetHeight(g) * bodyLines) + 40;
        }
    }

    private int StudyCardWidth()
    {
        int w = ContentWidth();
        if (_pad != null) return w - PadWidth() - 24;
        return w;
    }

    /// <summary>Mezera mezi kartou a tlacitky.</summary>
    private static int ButtonGap()
    {
        return 28;
    }

    /// <summary>Vyska tlacitek.</summary>
    private static int ButtonHeight()
    {
        return 52;
    }

    /// <summary>Prumer kolecka.</summary>
    private static int DotDiameter()
    {
        return 12;
    }

    private int PadWidth()
    {
        return Math.Min(320, ContentWidth() / 3);
    }

    /// <summary>
    /// Plocha na kresleni vedle karty, nebo pres celou obrazovku. Karta je nizka,
    /// takze plocha je vysoka - zacina u karty a konci u tlacitek.
    /// </summary>
    public Rectangle PadRect()
    {
        if (_pad != null && _pad.Expanded)
        {
            int margin = 24;
            return new Rectangle(margin, ContentTop - 60, Width - margin * 2, Height - (ContentTop - 60) - margin);
        }
        int w = PadWidth();
        Rectangle card = StudyCardRect();
        int top = card.Y;
        int bottom = ButtonsTop() - 16;
        return new Rectangle(card.Right + 24, top, w, Math.Max(160, bottom - top));
    }

    /// <summary>Je plocha na kresleni zvetsena pres celou obrazovku?</summary>
    private bool PadExpanded
    {
        get { return _pad != null && _pad.Expanded; }
    }

    /// <summary>Tlacitko "Predchozi bod" vlevo dole.</summary>
    public Rectangle PrevRect()
    {
        int width = 240;
        int height = ButtonHeight();
        Rectangle card = StudyCardRect();
        return new Rectangle(card.X, ButtonsTop(), width, height);
    }

    /// <summary>Tlacitko "Dalsi" (nebo "Vyzkouset") vpravo dole.</summary>
    public Rectangle NextRect()
    {
        int width = 260;
        int height = ButtonHeight();
        Rectangle card = StudyCardRect();
        return new Rectangle(card.Right - width, ButtonsTop(), width, height);
    }

    /// <summary>Tlacitka stoji hned pod kartou, aby mezi nimi nebyly velke mezery.</summary>
    private int ButtonsTop()
    {
        Rectangle card = StudyCardRect();
        return card.Bottom + ButtonGap();
    }

    /// <summary>Male body dole - kde jsem (1 z 6).</summary>
    public Rectangle[] DotRects()
    {
        int count = StepCount;
        int dot = DotDiameter();
        int gap = 12;
        int total = count * dot + (count - 1) * gap;
        // Kolecka jsou vycentrovana pod kartou a maji slusny odstup od spodku okna.
        Rectangle card = StudyCardRect();
        int left = card.X + (card.Width - total) / 2;
        int top = DotTop();
        var result = new Rectangle[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = new Rectangle(left + i * (dot + gap), top, dot, dot);
        }
        return result;
    }

    /// <summary>Svisle umisteni kolecek - pod tlacitky, ale s odstupem od spodniho okraje.</summary>
    private int DotTop()
    {
        int preferred = ButtonsTop() + ButtonHeight() + 30;
        int limit = Height - 32;
        return Math.Min(preferred, limit);
    }

    // ---- ovladani -------------------------------------------------------

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (_pad == null || e.Button != MouseButtons.Left) return;
        if (_pad.MouseDown(PadRect(), e.Location))
        {
            // Klik na sipku zvetseni otevre samostatne okno jen na kresleni.
            if (_pad.TakeExpandRequest())
            {
                var window = new DrawWindow(_pad, _topic.Top, _topic.Bottom, this);
                window.Show();
                window.Activate();
                return;
            }
            Invalidate(PadRect());
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_pad != null && _pad.Expanded)
        {
            if (_pad.MouseMove(PadRect(), e.Location, e.Button == MouseButtons.Left))
            {
                Invalidate(PadRect());
            }
            return;
        }
        bool hover = NextRect().Contains(e.Location);
        if (hover != _nextHover)
        {
            _nextHover = hover;
            _animTimer.Start();
        }
        if (_pad != null)
        {
            bool redraw = _pad.MouseMove(PadRect(), e.Location, e.Button == MouseButtons.Left);
            if (redraw)
            {
                Invalidate(PadRect());
            }
        }
    }

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        if (_pad != null && _pad.Contains(PadRect(), p)) return true;
        // Ve zvetsene plose nic jineho klikat nelze.
        if (_pad != null && _pad.Expanded) return false;
        if (NextRect().Contains(p)) return true;
        if (PrevRect().Contains(p) && _step > 0) return true;
        Rectangle[] dots = DotRects();
        for (int i = 0; i < dots.Length; i++)
        {
            Rectangle hit = dots[i];
            hit.Inflate(4, 4);
            if (hit.Contains(p)) return true;
        }
        return false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && BackShown && BackRect.Contains(e.Location))
        {
            base.OnMouseUp(e);
            return;
        }
        base.OnMouseUp(e);
        if (_pad != null && _pad.IsDrawing)
        {
            if (_pad.MouseUp())
            {
                Invalidate(PadRect());
            }
            return;
        }
        if (e.Button != MouseButtons.Left) return;
        if (BackShown && BackRect.Contains(e.Location)) return;
        if (_pad != null && _pad.Contains(PadRect(), e.Location)) return;
        // Ve zvetsene plose se body neprochazeji.
        if (_pad != null && _pad.Expanded) return;

        // Klik na kolecka dole skoci rovnou na dany bod.
        Rectangle[] dots = DotRects();
        for (int i = 0; i < dots.Length; i++)
        {
            Rectangle hit = dots[i];
            hit.Inflate(4, 4);
            if (hit.Contains(e.Location))
            {
                if (i != _step)
                {
                    _step = i;
                    _cardIntro = 0f;
                    _animTimer.Start();
                    Invalidate(true);
                }
                return;
            }
        }

        if (NextRect().Contains(e.Location))
        {
            if (_step >= StepCount - 1)
            {
                // Na konci uceni nabizime rovnou test.
                if (Host != null)
                {
                    Host.Push(new LessonQuizScreen(_topic));
                }
                return;
            }
            _step++;
            _cardIntro = 0f;
            _animTimer.Start();
            if (_pad != null)
            {
                _pad.Clear();
            }
            Invalidate(true);
            return;
        }

        if (PrevRect().Contains(e.Location) && _step > 0)
        {
            _step--;
            _cardIntro = 0f;
            _animTimer.Start();
            if (_pad != null)
            {
                _pad.Clear();
            }
            Invalidate(true);
        }
    }

    // ---- kresleni -------------------------------------------------------

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        if (PadExpanded && _pad != null)
        {
            // Zvetsena plocha zakryje kartu i tlacitka.
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
            return;
        }
        PaintStudyCard(g);
        PaintButtons(g);
        PaintDots(g);
        if (_pad != null)
        {
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
        }
    }

    private void PaintStudyCard(Graphics g)
    {
        Rectangle area = StudyCardRect();
        float ease = 1f - (1f - _cardIntro) * (1f - _cardIntro);
        var card = new Rectangle(area.X, area.Y + (int)((1f - ease) * 18f), area.Width, area.Height);
        PaintCard(g, card, 24f, AppColors.Card, AppColors.CardBorder, 26);

        // Velky barevny pruh nahore v barve okruhu.
        var stripe = new Rectangle(card.X + 32, card.Y + 28, 60, 6);
        using (var brush = new LinearGradientBrush(stripe, _topic.Top, _topic.Bottom, LinearGradientMode.Horizontal))
        using (var path = StartForm.RoundedRect(stripe, 3f))
        {
            g.FillPath(brush, path);
        }

        int x = card.X + 32;
        int width = card.Width - 64;

        using (var numFont = new Font("Segoe UI Semibold", 14f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var numBrush = new SolidBrush(_topic.Bottom))
        {
            string label = "Bod " + (_step + 1) + " z " + StepCount;
            g.DrawString(label, numFont, numBrush, new PointF(x + 76, card.Y + 22));
        }

        using (var titleFont = new Font("Segoe UI Semibold", 30f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var titleBrush = new SolidBrush(AppColors.Title))
        using (var bodyFont = new Font("Segoe UI", 18f, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var bodyBrush = new SolidBrush(AppColors.Body))
        {
            string title = TileGridScreen.WrapTextSafe(g, _topic.RuleTitles[_step], titleFont, width);
            float titleLine = titleFont.GetHeight(g);
            int titleLines = title.Split('\n').Length;
            string body = TileGridScreen.WrapTextSafe(g, _topic.Rules[_step], bodyFont, width);
            float bodyLine = bodyFont.GetHeight(g);
            int bodyLines = body.Split('\n').Length;

            float gapTitleBody = 14f;
            float contentHeight = titleLine * titleLines + gapTitleBody + bodyLine * bodyLines;
            // Text se vycentruje mezi horni okraj karty a tip dole, aby kratky
            // text nevypadal ztracene a dlouhy se nerozjel na okraj.
            float topReserve = card.Y + 54;
            float bottomReserve = card.Bottom - 56;
            float freeSpace = bottomReserve - (topReserve + contentHeight);
            float contentTop = topReserve + Math.Max(0f, freeSpace / 2f);

            g.DrawString(title, titleFont, titleBrush,
                new RectangleF(x, contentTop, width, titleLine * titleLines + 6f));
            g.DrawString(body, bodyFont, bodyBrush,
                new RectangleF(x, contentTop + titleLine * titleLines + gapTitleBody, width, bodyLine * bodyLines + 6f));

            // Tlacitko "Spustit test" je vzdy az uplne dole na karte.
            using (var tipFont = new Font("Segoe UI", 14f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var tipBrush = new SolidBrush(AppColors.Subtitle))
            {
                string tip = "A\u017E si pravidlo projde\u0161, m\u016F\u017Ee\u0161 si ho hned vyzkou\u0161et.";
                g.DrawString(tip, tipFont, tipBrush,
                    new RectangleF(x, card.Bottom - 40, width, 24f));
            }
        }
    }

    private void PaintButtons(Graphics g)
    {
        // Predchozi je jen tehdy, kdyz je kam se vratit.
        if (_step > 0)
        {
            PaintActionButton(g, PrevRect(), "\u2039  P\u0159edchoz\u00ED bod", false);
        }
        string next = _step >= StepCount - 1 ? "Vyzkou\u0161et  \u203A" : "Dal\u0161\u00ED bod  \u203A";
        PaintActionButton(g, NextRect(), next, true, Ease.Out(_nextGlow));
    }

    private void PaintDots(Graphics g)
    {
        Rectangle[] dots = DotRects();
        for (int i = 0; i < dots.Length; i++)
        {
            using (var fill = new SolidBrush(i == _step ? _topic.Bottom : Color.FromArgb(214, 224, 244)))
            {
                g.FillEllipse(fill, dots[i]);
            }
        }
    }
}
