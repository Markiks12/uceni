using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Uceni krok za krokem pro vsechny okruhy. Ukaze zadani a pod nim postupne
/// odhalovane kroky, jak se ke spravnemu vysledku dojde. Mezi kroky se kresli
/// barevne sipky, aby bylo videt, co na co navazuje. Tlacitkem se da prepinat
/// mezi dvema smery (napr. u soli z vzorce na nazev a zpet). Kdyz okruh druhy
/// smer nema, prepinac se neukazuje.
/// </summary>
public class StepStudyScreen : AppScreen
{
    private readonly LessonTopic _topic;
    private readonly DrawingPad _pad;
    private readonly Timer _timer;
    private readonly StepBank _bank;
    private StepExample[] _examples;
    private int _direction;      // 0 = prvni smer, 1 = druhy smer
    private int _example;
    private int _revealed;       // kolik kroku je videt (0 = jeste nic)
    private float _revealAnim;   // plynule odhalovani posledniho kroku (0..1)
    private float _nextGlow;
    private float _dirGlow;
    private bool _nextHover;
    private bool _dirHover;

    public StepStudyScreen(LessonTopic topic)
        : this(topic, StepContent.For(topic))
    {
    }

    public StepStudyScreen(LessonTopic topic, StepBank bank)
    {
        _topic = topic;
        _bank = bank;
        _examples = bank.First;
        _pad = topic.HasPad ? new DrawingPad() : null;
        _timer = new Timer();
        _timer.Interval = 16;
        _timer.Tick += delegate { AnimTick(); };
    }

    public LessonTopic Topic
    {
        get { return _topic; }
    }

    /// <summary>0 = prvni smer, 1 = druhy smer.</summary>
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

    public int ExampleCount
    {
        get { return _examples.Length; }
    }

    public bool HasDirections
    {
        get { return _bank.HasDirections; }
    }

    protected override string HeaderTitle
    {
        get { return _topic.Title + " \u2013 krok za krokem"; }
    }

    protected override string HeaderSubtitle
    {
        get
        {
            string direction = _bank.HasDirections
                ? (_direction == 0 ? _bank.FirstLabel : _bank.SecondLabel) + " - "
                : "";
            return direction + "p\u0159\u00EDklad " + (_example + 1) + " z " + _examples.Length;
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

    /// <summary>Velka karta s prikladem a kroky. Je vysoka jen tak, aby se do ni
    /// vesly zadani, kroky a vysledek, a ve zbytku prostoru je vycentrovana.</summary>
    public Rectangle StepCardRect()
    {
        int w = ContentWidth();
        int left = (Width - w) / 2;
        int top = ContentTop + 10;
        if (_bank.HasDirections)
        {
            // Misto pro prepinac smeru pod hlavickou.
            top += 40;
        }
        int bottom = ButtonsTop() - 24;
        int cardWidth = w;
        if (_pad != null)
        {
            cardWidth = w - PadWidth() - 24;
        }
        int available = bottom - top;
        int needed = CardHeightForContent(cardWidth);
        int height = Math.Max(240, Math.Min(available, needed));
        // Karta se ve zbytku prostoru svisle vycentruje, aby nebyla nalepena nahore.
        int extra = Math.Max(0, available - height);
        int cardTop = top + extra / 3;
        return new Rectangle(left, cardTop, cardWidth, height);
    }

    /// <summary>Kolik vysoky musi karta byt pro nejdelsi priklad v smeru
    /// (zadani 2 radky + vsechny kroky + vysledek).</summary>
    private int CardHeightForContent(int cardWidth)
    {
        int width = cardWidth - 64;
        using (var g = CreateGraphics())
        using (var taskFont = new Font("Segoe UI Semibold", 34f, FontStyle.Bold, GraphicsUnit.Pixel))
        {
            float taskLine = taskFont.GetHeight(g);
            int maxTaskLines = 1;
            if (_examples != null && _examples.Length > 0)
            {
                for (int i = 0; i < _examples.Length; i++)
                {
                    string wrapped = TileGridScreen.WrapTextSafe(g, _examples[i].Task, taskFont, width);
                    int lines = wrapped.Split('\n').Length;
                    if (lines > maxTaskLines) maxTaskLines = lines;
                }
            }
            int top = 34 + 24;
            int cursor = top + (int)(taskLine * maxTaskLines) + 18;
            // Vyssi krok + vysledek + spodni okraj. Pro jistotu se vezme nejdelsi
            // priklad v smeru, aby karta pri dalsim prikladu neskakala.
            int tallest = 0;
            if (_examples != null)
            {
                for (int i = 0; i < _examples.Length; i++)
                {
                    int h = StepsHeight(g, _examples[i], width, _examples[i].StepTexts.Length);
                    if (h > tallest) tallest = h;
                }
            }
            int content = cursor + tallest + 70 + 40;
            return content + 24;
        }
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
        // Plocha je tak vysoka jako karta, ale nejmene 200 px (aby se na ni dalo kreslit).
        int height = Math.Max(200, Math.Min(bottom - card.Y, card.Height));
        return new Rectangle(card.Right + 24, card.Y, PadWidth(), height);
    }

    private bool PadExpanded
    {
        get { return _pad != null && _pad.Expanded; }
    }

    private int ButtonsTop()
    {
        return Height - 96;
    }

    /// <summary>Prepinac smeru (nahore pod hlavickou).</summary>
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
        bool nextHover = NextRect().Contains(e.Location) || ExampleRect().Contains(e.Location);
        if (nextHover != _nextHover)
        {
            _nextHover = nextHover;
            _timer.Start();
        }
        bool dirHover = _bank.HasDirections &&
            (DirectionRect().Contains(e.Location) || DirectionRect2().Contains(e.Location));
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
        if (_bank.HasDirections && (DirectionRect().Contains(p) || DirectionRect2().Contains(p))) return true;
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
        if (_bank.HasDirections)
        {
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
        _examples = direction == 0 ? _bank.First : _bank.Second;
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

        if (_bank.HasDirections)
        {
            PaintDirectionSwitch(g);
        }
        PaintStepCard(g);
        PaintButtons(g);
        if (_pad != null)
        {
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
        }
    }

    private void PaintDirectionSwitch(Graphics g)
    {
        PaintChip(g, DirectionRect(), _bank.FirstLabel, _direction == 0, Ease.Out(_dirGlow));
        PaintChip(g, DirectionRect2(), _bank.SecondLabel, _direction == 1, Ease.Out(_dirGlow));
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

        StepExample ex = _examples[_example];
        int x = card.X + 32;
        int width = card.Width - 64;

        // Barevny pruh nahore, pod nim popisek zadani a pod nim samotne zadani.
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
            float labelHeight = labelFont.GetHeight(g);
            g.DrawString(ex.TaskLabel, labelFont, labelBrush,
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

        // Postupne odhalovane kroky s sipkami mezi nimi. Mezery mezi kroky jsou
        // vzdy stejne velke a jen mirne rostou u kratkych seznamu, aby karta
        // nebyla prazdna a kroky pritom nedelila velka hluche mista.
        int areaTop = cursor;
        int areaBottom = card.Bottom - 70;
        int areaHeight = areaBottom - areaTop;
        int visibleCount = _revealed < StepCount ? _revealed + 1 : _revealed;
        int blockHeight = StepsHeight(g, ex, width, visibleCount);
        int extra = Math.Max(0, areaHeight - blockHeight);
        int drawnCount = Math.Min(visibleCount, StepCount);
        int gaps = Math.Max(1, drawnCount - 1);
        // Mezera mezi kroky - zvetsi se jen mirne (max 46 px), vic uz pusobi rozpadle.
        int gapStep = Math.Min(46, extra / gaps);
        // Blok kroku se v karte vycentruje, aby nad vysledkem nezbyla velka dira.
        int blockNow = blockHeight - Math.Max(0, visibleCount - 1) * 32 + Math.Max(0, drawnCount - 1) * gapStep;
        int startTop = areaTop + Math.Max(0, (areaHeight - blockNow) / 2);
        Rectangle inner = new Rectangle(x, areaTop, width, Math.Max(10, areaHeight));
        g.SetClip(inner);
        int stepTop = startTop;
        // Odhalene kroky i nahled se kresli dohromady, aby byl blok celistvy.
        for (int i = 0; i < drawnCount; i++)
        {
            float alpha = i < _revealed ? 1f : 0.42f;
            if (i > 0)
            {
                stepTop += gapStep;
            }
            stepTop = PaintStep(g, x, stepTop, width, i + 1, ex.StepTitles[i], ex.StepTexts[i], alpha);
            if (i < drawnCount - 1)
            {
                // Sipka se kresli tak, aby mezi kroky zustala stejna mezera.
                stepTop = PaintArrow(g, x + 20, stepTop, gapStep);
            }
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

    /// <summary>Kolik mista zaberou viditelne kroky vcetne sipek (bez zadani).</summary>
    private int StepsHeight(Graphics g, StepExample ex, int width, int count)
    {
        int textWidth = width - 30 - 14;
        int total = 0;
        int last = Math.Min(count, ex.StepTexts.Length);
        using (var bodyFont = new Font("Segoe UI", 13.5f, FontStyle.Regular, GraphicsUnit.Pixel))
        {
            float lineHeight = bodyFont.GetHeight(g);
            for (int i = 0; i < last; i++)
            {
                string wrapped = TileGridScreen.WrapTextSafe(g, ex.StepTexts[i], bodyFont, textWidth);
                int lines = wrapped.Split('\n').Length;
                total += 26 + (int)(lineHeight * lines) + 14;
            }
        }
        // Mezera mezi kroky (sipka je uvnitr ni, takze se nepocita zvlast).
        total += Math.Max(0, last - 1) * 32;
        return total;
    }

    /// <summary>Jeden krok karty - kolecko s cislem, titulek a vysvetleni.</summary>
    private int PaintStep(Graphics g, int x, int top, int width, int number, string title, string text,
        float alpha)
    {
        int badge = 30;
        int textLeft = x + badge + 14;
        int textWidth = width - badge - 14;

        using (var badgeFill = new SolidBrush(Color.FromArgb((int)(255 * alpha), _topic.Bottom)))
        {
            g.FillEllipse(badgeFill, x, top, badge, badge);
        }
        using (var numFont = new Font("Segoe UI Semibold", 14f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var numBrush = new SolidBrush(Color.FromArgb((int)(255 * alpha), Color.White)))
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
    private int PaintArrow(Graphics g, int x, int top, int gap)
    {
        // Sipka se nakresli tak, aby celkem (krok + mezera + sipka) sedelo na
        // stejnou mezeru jako jinde - sipka je jen uvnitr mezery.
        int length = Math.Max(10, Math.Min(26, gap - 10));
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
        return top;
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
