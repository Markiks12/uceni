using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Uceni soli krok za krokem. Ukaze vzorec (nebo nazev) a pod nim postupne
/// odhalovane kroky, jak se ke spravnemu vysledku dojde. Mezi kroky se kresli
/// barevne sipky, aby bylo videt, co na co navazuje. Tlacitkem se da prepnout
/// mezi "z vzorce na nazev" a "z nazvu na vzorec".
/// </summary>
public class SaltStudyScreen : AppScreen
{
    private readonly LessonTopic _topic;
    private readonly DrawingPad _pad;
    private readonly Timer _timer;
    private readonly SaltExample[] _fromFormula;
    private readonly SaltExample[] _fromName;
    private SaltExample[] _examples;
    private int _direction;      // 0 = z vzorce na nazev, 1 = z nazvu na vzorec
    private int _example;
    private int _revealed;       // kolik kroku je videt (0 = jeste nic)
    private float _revealAnim;   // plynule odhalovani posledniho kroku (0..1)
    private float _nextGlow;
    private float _dirGlow;
    private bool _nextHover;
    private bool _dirHover;

    public SaltStudyScreen(LessonTopic topic)
    {
        _topic = topic;
        _pad = new DrawingPad();
        _fromFormula = SaltExamples.FromFormula();
        _fromName = SaltExamples.FromName();
        _examples = _fromFormula;
        _timer = new Timer();
        _timer.Interval = 16;
        _timer.Tick += delegate { AnimTick(); };
    }

    public LessonTopic Topic
    {
        get { return _topic; }
    }

    /// <summary>0 = z vzorce na nazev, 1 = z nazvu na vzorec.</summary>
    public int Direction
    {
        get { return _direction; }
    }

    public int ExampleIndex
    {
        get { return _example; }
    }

    /// <summary>Kolik kroku je odhaleno.</summary>
    public int Revealed
    {
        get { return _revealed; }
    }

    public int StepCount
    {
        get { return _examples[_example].StepTitles.Length; }
    }

    protected override string HeaderTitle
    {
        get { return "Soli - krok za krokem"; }
    }

    protected override string HeaderSubtitle
    {
        get
        {
            return _direction == 0
                ? "Z vzorce na n\u00E1zev - p\u0159\u00EDklad " + (_example + 1) + " z " + _examples.Length
                : "Z n\u00E1zvu na vzorec - p\u0159\u00EDklad " + (_example + 1) + " z " + _examples.Length;
        }
    }

    protected override void OnShownInWindow()
    {
        _timer.Start();
    }

    protected override void OnLeavingScreen()
    {
        _timer.Stop();
        _timer.Dispose();
    }

    private void AnimTick()
    {
        bool busy = false;
        if (_revealAnim < 1f)
        {
            _revealAnim = Math.Min(1f, _revealAnim + 0.14f);
            busy = true;
        }
        busy |= Glide(ref _nextGlow, _nextHover ? 1f : 0f, 0.15f);
        busy |= Glide(ref _dirGlow, _dirHover ? 1f : 0f, 0.15f);

        int before = (int)(BackGlow * 100f);
        AnimateBaseHover();
        if ((int)(BackGlow * 100f) != before) busy = true;

        Invalidate();
        if (!busy)
        {
            _timer.Stop();
        }
    }

    // Plynule priblizeni hodnoty k cili. Vrati true, kdyz se jeste menila.
    private static bool Glide(ref float value, float target, float step)
    {
        if (Math.Abs(value - target) >= 0.01f)
        {
            value = Ease.Approach(value, target, step);
            return true;
        }
        if (value != target)
        {
            value = target;
        }
        return false;
    }

    // ---- rozvrzeni -------------------------------------------------------

    public int ContentWidth()
    {
        return Math.Min(Width - 96, 960);
    }

    /// <summary>Velka karta s prikladem a kroky.</summary>
    public Rectangle StepCardRect()
    {
        int w = ContentWidth();
        int left = (Width - w) / 2;
        int top = ContentTop + 10;
        int bottom = ButtonsTop() - 24;
        int cardWidth = w;
        if (_pad != null)
        {
            cardWidth = w - PadWidth() - 24;
        }
        return new Rectangle(left, top, cardWidth, Math.Max(220, bottom - top));
    }

    private int PadWidth()
    {
        return Math.Min(320, ContentWidth() / 3);
    }

    public Rectangle PadRect()
    {
        if (_pad != null && _pad.Expanded)
        {
            int margin = 24;
            return new Rectangle(margin, ContentTop - 60, Width - margin * 2, Height - (ContentTop - 60) - margin);
        }
        Rectangle card = StepCardRect();
        int bottom = ButtonsTop() - 24;
        return new Rectangle(card.Right + 24, card.Y, PadWidth(), Math.Max(200, bottom - card.Y));
    }

    private bool PadExpanded
    {
        get { return _pad != null && _pad.Expanded; }
    }

    private int ButtonsTop()
    {
        return Height - 96;
    }

    /// <summary>Prepinac smeru (nahore pod kartou hlavicky).</summary>
    public Rectangle DirectionRect()
    {
        Rectangle card = StepCardRect();
        int width = 230;
        int height = 40;
        return new Rectangle(card.X, card.Y - 54, width, height);
    }

    /// <summary>Prepinac smeru vpravo (druha volba).</summary>
    public Rectangle DirectionRect2()
    {
        Rectangle card = StepCardRect();
        Rectangle first = DirectionRect();
        int width = 230;
        int height = 40;
        return new Rectangle(first.Right + 12, card.Y - 54, width, height);
    }

    /// <summary>Tlacitko "Dalsi krok".</summary>
    public Rectangle NextRect()
    {
        Rectangle card = StepCardRect();
        int width = 240;
        int height = 52;
        return new Rectangle(card.X, ButtonsTop(), width, height);
    }

    /// <summary>Tlacitko "Dalsi priklad" (nebo "Vyzkouset" na konci) vpravo.</summary>
    public Rectangle ExampleRect()
    {
        Rectangle card = StepCardRect();
        int width = 260;
        int height = 52;
        return new Rectangle(card.Right - width, ButtonsTop(), width, height);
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
        bool nextHover = NextRect().Contains(e.Location);
        if (nextHover != _nextHover)
        {
            _nextHover = nextHover;
            _timer.Start();
        }
        bool dirHover = DirectionRect().Contains(e.Location) || DirectionRect2().Contains(e.Location);
        if (dirHover != _dirHover)
        {
            _dirHover = dirHover;
            _timer.Start();
        }
        if (_pad != null)
        {
            if (_pad.MouseMove(PadRect(), e.Location, e.Button == MouseButtons.Left))
            {
                Invalidate(PadRect());
            }
        }
    }

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        if (_pad != null && _pad.Contains(PadRect(), p)) return true;
        if (PadExpanded) return false;
        if (NextRect().Contains(p)) return true;
        if (ExampleRect().Contains(p)) return true;
        if (DirectionRect().Contains(p) || DirectionRect2().Contains(p)) return true;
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
        if (PadExpanded) return;

        // Prepnuti smeru.
        if (DirectionRect().Contains(e.Location))
        {
            SetDirection(0);
            return;
        }
        if (DirectionRect2().Contains(e.Location))
        {
            SetDirection(1);
            return;
        }

        // Dalsi krok.
        if (NextRect().Contains(e.Location))
        {
            if (_revealed < StepCount)
            {
                _revealed++;
                _revealAnim = 0f;
                _timer.Start();
                Invalidate(true);
            }
            return;
        }

        // Dalsi priklad, nebo na konci test.
        if (ExampleRect().Contains(e.Location))
        {
            if (_revealed < StepCount)
            {
                // Dokud nejsou vsechny kroky, tlacitko nejdriv dokryje zbytek.
                _revealed = StepCount;
                _revealAnim = 0f;
                _timer.Start();
                Invalidate(true);
                return;
            }
            if (_example >= _examples.Length - 1)
            {
                if (Host != null)
                {
                    Host.Push(new LessonQuizScreen(_topic));
                }
                return;
            }
            _example++;
            _revealed = 0;
            _revealAnim = 1f;
            if (_pad != null) _pad.Clear();
            Invalidate(true);
        }
    }

    private void SetDirection(int direction)
    {
        if (_direction == direction) return;
        _direction = direction;
        _examples = direction == 0 ? _fromFormula : _fromName;
        _example = 0;
        _revealed = 0;
        _revealAnim = 1f;
        if (_pad != null) _pad.Clear();
        Invalidate(true);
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
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
            return;
        }

        PaintDirectionSwitch(g);
        PaintStepCard(g);
        PaintButtons(g);
        if (_pad != null)
        {
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
        }
    }

    private void PaintDirectionSwitch(Graphics g)
    {
        PaintChip(g, DirectionRect(), "Z vzorce na n\u00E1zev", _direction == 0, Ease.Out(_dirGlow));
        PaintChip(g, DirectionRect2(), "Z n\u00E1zvu na vzorec", _direction == 1, Ease.Out(_dirGlow));
    }

    private void PaintChip(Graphics g, Rectangle rect, string text, bool chosen, float hover)
    {
        Color fill = chosen
            ? Color.FromArgb(232, 238, 252)
            : MixColor(Color.FromArgb(248, 249, 252), Color.FromArgb(244, 247, 253), hover);
        Color border = chosen ? _topic.Bottom : Color.FromArgb(226, 231, 242);
        using (var brush = new SolidBrush(fill))
        using (var pen = new Pen(border, chosen ? 1.6f : 1.2f))
        using (var path = StartForm.RoundedRect(rect, 20f))
        {
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }
        using (var font = new Font("Segoe UI Semibold", 13.5f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var brush = new SolidBrush(chosen ? _topic.Bottom : Color.FromArgb(82, 98, 128)))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString(text, font, brush, rect, format);
        }
    }

    private static Color MixColor(Color a, Color b, float t)
    {
        t = Math.Max(0f, Math.Min(1f, t));
        return Color.FromArgb(
            (int)(a.R + (b.R - a.R) * t),
            (int)(a.G + (b.G - a.G) * t),
            (int)(a.B + (b.B - a.B) * t));
    }

    private void PaintStepCard(Graphics g)
    {
        Rectangle card = StepCardRect();
        PaintCard(g, card, 24f, AppColors.Card, AppColors.CardBorder, 26);

        SaltExample ex = _examples[_example];
        int x = card.X + 32;
        int width = card.Width - 64;

        // Barevny pruh nahore, pod nim popisek zadani a pod nim samotny vzorec.
        // Pruh musi byt NAD popiskem, jinak by prochazel skrze text.
        var stripe = new Rectangle(card.X + 32, card.Y + 18, 60, 6);
        using (var brush = new LinearGradientBrush(stripe, _topic.Top, _topic.Bottom, LinearGradientMode.Horizontal))
        using (var path = StartForm.RoundedRect(stripe, 3f))
        {
            g.FillPath(brush, path);
        }

        int cursor;
        using (var labelFont = new Font("Segoe UI Semibold", 13.5f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var labelBrush = new SolidBrush(_topic.Bottom))
        {
            string label = _direction == 0 ? "Zad\u00E1n\u00ED: vzorec" : "Zad\u00E1n\u00ED: n\u00E1zev";
            float labelHeight = labelFont.GetHeight(g);
            g.DrawString(label, labelFont, labelBrush,
                new RectangleF(x, card.Y + 34, width, labelHeight + 4f));
        }

        int taskTop = card.Y + 34 + 24;
        using (var taskFont = new Font("Segoe UI Semibold", 34f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var taskBrush = new SolidBrush(AppColors.Title))
        {
            string task = TileGridScreen.WrapTextSafe(g, ex.Task, taskFont, width);
            float lineHeight = taskFont.GetHeight(g);
            int lines = task.Split('\n').Length;
            g.DrawString(task, taskFont, taskBrush,
                new RectangleF(x, taskTop, width, lineHeight * lines + 6f));
            cursor = taskTop + (int)(lineHeight * lines) + 18;
        }

        // Postupne odhalovane kroky, s sipkami mezi nimi.
        Rectangle inner = new Rectangle(x, cursor, width, card.Bottom - cursor - 70);
        g.SetClip(inner);
        int stepTop = cursor;
        for (int i = 0; i < _revealed; i++)
        {
            stepTop = PaintStep(g, x, stepTop, width, i + 1, ex.StepTitles[i], ex.StepTexts[i], null);
            if (i < _revealed - 1)
            {
                stepTop = PaintArrow(g, x + 20, stepTop);
            }
        }
        // Posledni krok jeste neni zcela videt - kresli se v pruhlednosti.
        if (_revealed < StepCount)
        {
            int nextIndex = _revealed;
            PaintStep(g, x, stepTop, width, nextIndex + 1,
                ex.StepTitles[nextIndex], ex.StepTexts[nextIndex], null, 0.42f);
        }
        g.ResetClip();

        // Vysledek se ukaze, az kdyz jsou vsechny kroky.
        using (var resultFont = new Font("Segoe UI Semibold", 17f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var resultBrush = new SolidBrush(_revealed >= StepCount ? AppColors.Correct : Color.FromArgb(150, AppColors.Subtitle)))
        {
            string result = "V\u00FDsledek: " + ex.Answer;
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Near;
                g.DrawString(result, resultFont, resultBrush,
                    new RectangleF(x, card.Bottom - 56, width, 30f), format);
            }
        }
    }

    /// <summary>Jeden krok karty - kolecko s cislem, titulek a vysvetleni.</summary>
    private int PaintStep(Graphics g, int x, int top, int width, int number, string title, string text,
        Font unused, float alpha = 1f)
    {
        int badge = 30;
        int textLeft = x + badge + 14;
        int textWidth = width - badge - 14;

        using (var badgeFill = new SolidBrush(Color.FromArgb((int)(255 * alpha), _topic.Bottom)))
        {
            g.FillEllipse(badgeFill, x, top, badge, badge);
        }
        using (var numFont = new Font("Segoe UI Semibold", 14f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var numBrush = new SolidBrush(Color.White))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString(number.ToString(), numFont, numBrush,
                new RectangleF(x, top, badge, badge), format);
        }

        using (var titleFont = new Font("Segoe UI Semibold", 14.5f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var titleBrush = new SolidBrush(Color.FromArgb((int)(255 * alpha), AppColors.Title)))
        using (var bodyFont = new Font("Segoe UI", 13.5f, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var bodyBrush = new SolidBrush(Color.FromArgb((int)(235 * alpha), AppColors.Body)))
        {
            g.DrawString(title, titleFont, titleBrush, new PointF(textLeft, top + 2));
            string wrapped = TileGridScreen.WrapTextSafe(g, text, bodyFont, textWidth);
            float lineHeight = bodyFont.GetHeight(g);
            int lines = wrapped.Split('\n').Length;
            float textTop = top + 26;
            g.DrawString(wrapped, bodyFont, bodyBrush,
                new RectangleF(textLeft, textTop, textWidth, lineHeight * lines + 4f));
            return textTop > top ? (int)(textTop + lineHeight * lines) + 14 : top + 40;
        }
    }

    /// <summary>Barevna sipka dolu mezi kroky - plynule se "dorazi" pri odhaleni.</summary>
    private int PaintArrow(Graphics g, int x, int top)
    {
        int length = 26;
        using (var pen = new Pen(Color.FromArgb(150, _topic.Bottom), 2.4f))
        {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            g.DrawLine(pen, x, top, x, top + length);
            // Hrot sipky.
            g.DrawLine(pen, x - 6, top + length - 7, x, top + length);
            g.DrawLine(pen, x + 6, top + length - 7, x, top + length);
        }
        return top + length + 12;
    }

    private void PaintButtons(Graphics g)
    {
        // Tlacitko pro krok - dokud je co odhalit, rika "Dalsi krok".
        string nextText = _revealed < StepCount ? "Dal\u0161\u00ED krok  \u203A" : "V\u0161e uk\u00E1z\u00E1no";
        PaintActionButton(g, NextRect(), nextText, _revealed < StepCount, Ease.Out(_nextGlow));

        string exampleText = _revealed < StepCount
            ? "Uk\u00E1zat v\u0161e"
            : (_example >= _examples.Length - 1 ? "Vyzkou\u0161et  \u203A" : "Dal\u0161\u00ED p\u0159\u00EDklad  \u203A");
        PaintActionButton(g, ExampleRect(), exampleText, true, 0f);
    }
}
