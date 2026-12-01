using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Misto na kresleni - pomucka pro pocitani i poznamky u cestiny a chemie.
/// Kresli se mysi nebo dotykovym perem. Pero ma vyber barvy a tloustky, k tomu
/// guma, tvar (cara, obdelnik, kruh), krok zpet (undo), smazani vseho a
/// zvetseni plochy pres celou obrazovku.
/// </summary>
public sealed class DrawingPad
{
    /// <summary>Jeden tah nebo tvar. Pero ma body, tvar ma dva rohy.</summary>
    private sealed class Stroke
    {
        public List<Point> Points = new List<Point>();
        public Color Color;
        public float Width;
        public int Shape;       // 0 = tah pera, 2 = cara, 3 = obdelnik, 4 = kruh
    }

    // Pouzivane barvy pera - detske, ale dost tmave, aby byly na papire videt.
    private static readonly Color[] Palette =
    {
        Color.FromArgb(36, 46, 74),      // tmava modro-cerna (zakladni)
        Color.FromArgb(36, 112, 232),    // modra
        Color.FromArgb(222, 62, 62),     // cervena
        Color.FromArgb(38, 160, 94),     // zelena
        Color.FromArgb(232, 148, 32),    // oranzova
        Color.FromArgb(150, 88, 214)     // fialova
    };

    // Tloustky pera.
    private static readonly float[] Widths = { 2.0f, 3.4f, 5.2f };

    private readonly List<Stroke> _strokes = new List<Stroke>();
    private Stroke _current;
    private int _colorIndex;
    private int _widthIndex = 1;
    private int _tool;              // 0 = pero, 1 = guma, 2 = cara, 3 = obdelnik, 4 = kruh
    private bool _expanded;
    private bool _largeMode;
    private bool _expandRequested;
    private bool _hoverClear;
    private bool _hoverPad;
    private Point _hoverPoint;
    private bool _hasHoverPoint;

    // Hotove tahy se kresli do pomyslneho "papiru" (bitmap). Pri kresleni se pak
    // kresli jen prave vznikajici tah - obraz je proto plynuly i s hodne tahy.
    private Bitmap _paper;
    private Rectangle _paperRect;
    private int _paperCount = -1;
    private Color _paperTop;
    private Color _paperBottom;

    public DrawingPad()
    {
    }

    /// <summary>Je na plose neco nakresleno?</summary>
    public bool HasInk
    {
        get { return _strokes.Count > 0 || _current != null; }
    }

    /// <summary>Je plocha zvetsena pres celou obrazovku v hlavnim okne?</summary>
    public bool Expanded
    {
        get { return _expanded; }
        set { _expanded = value; }
    }

    /// <summary>
    /// Plocha je vykreslena v samostatnem velkem okne. Ovlivnuje jen popisek
    /// a napovedu - rozvrzeni hlavniho okna zustava stejne.
    /// </summary>
    public bool LargeMode
    {
        get { return _largeMode; }
        set { _largeMode = value; }
    }

    /// <summary>
    /// Zjisti a smaze pozadavek na otevreni velkeho okna. Obrazovka po kliku
    /// na tlacitko zvetseni zavola tuhle metodu a otevre samostatne okno.
    /// </summary>
    public bool TakeExpandRequest()
    {
        bool asked = _expandRequested;
        _expandRequested = false;
        return asked;
    }

    /// <summary>Aktualni barva pera.</summary>
    public Color InkColor
    {
        get { return Palette[_colorIndex]; }
    }

    /// <summary>Aktualni tloustka pera.</summary>
    public float InkWidth
    {
        get { return Widths[_widthIndex]; }
    }

    /// <summary>Pocet tahu a tvaru (pro testy).</summary>
    public int StrokeCount
    {
        get { return _strokes.Count; }
    }

    /// <summary>Ktery nastroj je vybrany (0 = pero, 1 = guma, 2 = cara, 3 = obdelnik, 4 = kruh).</summary>
    public int Tool
    {
        get { return _tool; }
    }

    /// <summary>Smaze vsechno nakreslene.</summary>
    public void Clear()
    {
        _strokes.Clear();
        _current = null;
        InvalidatePaper();
    }

    /// <summary>Vrati zpet posledni tah nebo tvar.</summary>
    public bool Undo()
    {
        if (_strokes.Count == 0) return false;
        _strokes.RemoveAt(_strokes.Count - 1);
        _current = null;
        InvalidatePaper();
        return true;
    }

    /// <summary>Uvolni pamet papiru, kdyz plocha uz neni potreba.</summary>
    public void Dispose()
    {
        if (_paper != null)
        {
            _paper.Dispose();
            _paper = null;
        }
    }

    // ---- rozmery ---------------------------------------------------------

    /// <summary>
    /// Vyska hlavicky plochy (rada s popiskem a tlacitky). U nizke plochy je
    /// hlavicka nizsi, aby zbylo dost mista na kresleni.
    /// </summary>
    private static int HeaderHeight(Rectangle pad)
    {
        if (pad.Height < 220) return 92;
        return 108;
    }

    /// <summary>Sirka jednoho tlacitka nastroje - podle toho, kolik se jich vejde.</summary>
    private static int ToolWidth(Rectangle pad)
    {
        // Ikona + text prosiro; pri uzke plose se text zmensi. Minimalne 30 px.
        int available = pad.Width - 32;
        int gap = 6;
        int count = ToolLabels().Length;
        int ideal = ToolTextWidth();
        int width = (available - gap * (count - 1)) / count;
        if (width > ideal) width = ideal;
        return Math.Max(30, width);
    }

    /// <summary>Vnitrni plocha, na kterou se kresli (pod hlavickou a uvnitr okraju).</summary>
    public Rectangle InkRect(Rectangle pad)
    {
        return new Rectangle(pad.X + 12, pad.Y + HeaderHeight(pad), pad.Width - 24,
            Math.Max(10, pad.Height - HeaderHeight(pad) - 12));
    }

    /// <summary>Tlacitko "Smazat" stoji v pravem hornim rohu plochy.</summary>
    public Rectangle ClearRect(Rectangle pad)
    {
        int w = 74;
        int h = 28;
        return new Rectangle(pad.Right - w - 12, pad.Y + 10, w, h);
    }

    /// <summary>Tlacitko "Zpet" (undo) nalevo od Smazat.</summary>
    public Rectangle UndoRect(Rectangle pad)
    {
        int w = 62;
        int h = 28;
        Rectangle clear = ClearRect(pad);
        return new Rectangle(clear.Left - w - 6, clear.Y, w, h);
    }

    /// <summary>Tlacitko zvetseni plochy nalevo od Zpet.</summary>
    public Rectangle ExpandRect(Rectangle pad)
    {
        int w = 38;
        int h = 28;
        Rectangle undo = UndoRect(pad);
        return new Rectangle(undo.Left - w - 6, undo.Y, w, h);
    }

    /// <summary>Male barvy pera ve spodnim radku hlavicky.</summary>
    public Rectangle[] ColorRects(Rectangle pad)
    {
        int size = 20;
        int gap = 7;
        int left = pad.X + 12;
        int top = pad.Y + HeaderHeight(pad) - 28;
        var result = new Rectangle[Palette.Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new Rectangle(left + i * (size + gap), top, size, size);
        }
        return result;
    }

    /// <summary>Tri tlacitka tloustky vedle barev.</summary>
    public Rectangle[] WidthRects(Rectangle pad)
    {
        Rectangle[] colors = ColorRects(pad);
        int w = 22;
        int h = 20;
        int gap = 5;
        int left = colors[colors.Length - 1].Right + 14;
        var result = new Rectangle[Widths.Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new Rectangle(left + i * (w + gap), colors[0].Y, w, h);
        }
        return result;
    }

    /// <summary>Nastroje (pero, guma, cara, obdelnik, kruh) v radku mezi titulkem a barvami.</summary>
    public Rectangle[] ToolRects(Rectangle pad)
    {
        int w = ToolWidth(pad);
        int h = 26;
        int gap = 6;
        int count = ToolLabels().Length;
        int total = count * w + (count - 1) * gap;
        int left = pad.Right - 14 - total;
        int top = pad.Y + HeaderHeight(pad) - 58;
        var result = new Rectangle[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = new Rectangle(left + i * (w + gap), top, w, h);
        }
        return result;
    }

    private static string[] ToolLabels()
    {
        return new string[] { "Pero", "Guma", "C\u00E1ra", "Obd\u00E9ln\u00EDk", "Kruh" };
    }

    private static string[] ToolShortLabels()
    {
        return new string[] { "Pero", "Guma", "C\u00E1ra", "Obd.", "Kruh" };
    }

    /// <summary>Sirka nastroje pro plny popisek (s ikonou).</summary>
    private static int ToolTextWidth()
    {
        int longest = 0;
        string[] labels = ToolLabels();
        using (var font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var bmp = new Bitmap(1, 1))
        using (var g = Graphics.FromImage(bmp))
        {
            for (int i = 0; i < labels.Length; i++)
            {
                int len = (int)g.MeasureString(labels[i], font).Width;
                if (len > longest) longest = len;
            }
        }
        return longest + 30;
    }

    private static int ToolWidth()
    {
        int longest = 0;
        string[] labels = ToolLabels();
        using (var font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var bmp = new Bitmap(1, 1))
        using (var g = Graphics.FromImage(bmp))
        {
            for (int i = 0; i < labels.Length; i++)
            {
                int len = (int)g.MeasureString(labels[i], font).Width;
                if (len > longest) longest = len;
            }
        }
        return Math.Max(48, longest + 20);
    }

    // ---- kresleni --------------------------------------------------------

    /// <summary>Prekreslena cela plocha (pozadi, ctverecky, kresba, hlavicka, tlacitka).</summary>
    public void Paint(Graphics g, Rectangle pad, Color top, Color bottom)
    {
        AppScreen.PaintCard(g, pad, 18f, Color.White, Color.FromArgb(220, 228, 246), 12);

        PaintGrid(g, pad, top);

        // Nakreslene cary a tvary - orezane na vnitrek plochy, takze tah nikdy
        // nevytece pres hlavicku, okraj ani pod tlacitka.
        Rectangle inner = InkRect(pad);
        var clip = g.Clip;
        g.SetClip(inner);
        // Hotove tahy se berou z hotoveho "papiru", kresli se jen jednou.
        Bitmap paper = PaperBitmap(pad, top, bottom);
        if (paper != null)
        {
            g.DrawImageUnscaled(paper, pad.X, pad.Y);
        }
        else
        {
            for (int i = 0; i < _strokes.Count; i++)
            {
                DrawStroke(g, _strokes[i]);
            }
        }
        if (_current != null)
        {
            DrawStroke(g, _current);
            if (_current.Shape >= 2)
            {
                PaintShapePreview(g, _current);
            }
        }
        g.Clip = clip;

        PaintHeader(g, pad, bottom);

        // Kdyz je plocha prazdna, ukaze se jemna napoveda uprostred.
        if (!HasInk)
        {
            using (var hintFont = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var hintBrush = new SolidBrush(Color.FromArgb(150, AppColors.Subtitle)))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                string text = (_expanded || _largeMode)
                    ? "Kresli si tady - je to na celou obrazovku."
                    : "Kresli si tady - pom\u016F\u017Ee ti to p\u0159i po\u010D\u00EDt\u00E1n\u00ED i p\u0159i p\u0159em\u00FD\u0161\u013Een\u00ED.";
                g.DrawString(text, hintFont, hintBrush, inner, format);
            }
        }
    }

    /// <summary>
    /// "Papir" s hotovymi tahy. Kdyz se nic nezmenilo, vrati hotovou bitmapu;
    /// jinak ji prekresli. Diky tomu se behem kresleni nepocitaji vsechny tahy
    /// znovu a plocha je plynulejsi.
    /// </summary>
    private Bitmap PaperBitmap(Rectangle pad, Color top, Color bottom)
    {
        if (_strokes.Count == 0) return null;
        if (_paper != null &&
            _paperRect == pad &&
            _paperCount == _strokes.Count &&
            _paperTop == top &&
            _paperBottom == bottom)
        {
            return _paper;
        }

        if (_paper != null) _paper.Dispose();
        if (pad.Width <= 0 || pad.Height <= 0) return null;

        _paper = new Bitmap(pad.Width, pad.Height);
        Rectangle inner = InkRect(pad);
        using (var pg = Graphics.FromImage(_paper))
        {
            pg.SmoothingMode = SmoothingMode.AntiAlias;
            pg.SetClip(new Rectangle(inner.X - pad.X, inner.Y - pad.Y, inner.Width, inner.Height));
            using (var shift = new System.Drawing.Drawing2D.Matrix())
            {
                shift.Translate(-pad.X, -pad.Y);
                pg.Transform = shift;
                for (int i = 0; i < _strokes.Count; i++)
                {
                    DrawStroke(pg, _strokes[i]);
                }
            }
        }

        _paperRect = pad;
        _paperCount = _strokes.Count;
        _paperTop = top;
        _paperBottom = bottom;
        return _paper;
    }

    /// <summary>Poznamka, ze se ma "papir" prekreslit (po smazani nebo zpet).</summary>
    private void InvalidatePaper()
    {
        _paperCount = -1;
    }

    private static void PaintGrid(Graphics g, Rectangle pad, Color top)
    {
        // Jemny ctvereckovy papir na pocitani.
        int grid = 26;
        using (var gridPen = new Pen(Color.FromArgb(28, top), 1f))
        {
            gridPen.DashStyle = DashStyle.Dot;
            int left = pad.X + 16;
            int right = pad.Right - 16;
            int gridTop = pad.Y + HeaderHeight(pad) + 4;
            int gridBottom = pad.Bottom - 14;
            for (int x = left; x <= right; x += grid)
            {
                g.DrawLine(gridPen, x, gridTop, x, gridBottom);
            }
            for (int y = gridTop; y <= gridBottom; y += grid)
            {
                g.DrawLine(gridPen, left, y, right, y);
            }
        }
    }

    private void PaintHeader(Graphics g, Rectangle pad, Color accent)
    {
        bool hoverExpand = IsHover(ExpandRect(pad));
        bool hoverUndo = IsHover(UndoRect(pad));

        // Popisek plochy.
        using (var headFont = new Font("Segoe UI Semibold", 13f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var headBrush = new SolidBrush(Color.FromArgb(70, 92, 128)))
        {
            string title = (_expanded || _largeMode) ? "M\u00EDsto na kreslen\u00ED - cel\u00E1 obrazovka" : "M\u00EDsto na kreslen\u00ED";
            g.DrawString(title, headFont, headBrush, new PointF(pad.X + 16, pad.Y + 14));
        }

        // Tlacitka vpravo nahore: zvetseni, zpet, smazat. Ve velkem okne zvetseni
        // nema smysl (uz je velke), takze se neukazuje a zustane jen Zpet a Smazat.
        if (!_largeMode)
        {
            PaintSmallButton(g, ExpandRect(pad), _expanded ? "\u2193" : "\u2191", hoverExpand, Color.FromArgb(70, 92, 128));
        }
        PaintSmallButton(g, UndoRect(pad), "Zp\u011Bt", hoverUndo, Color.FromArgb(70, 92, 128));
        PaintSmallButton(g, ClearRect(pad), "Smazat", _hoverClear, AppColors.Wrong);

        // Paleta barev.
        Rectangle[] colors = ColorRects(pad);
        for (int i = 0; i < colors.Length; i++)
        {
            using (var brush = new SolidBrush(Palette[i]))
            using (var path = StartForm.RoundedRect(colors[i], 6f))
            {
                g.FillPath(brush, path);
            }
            bool chosen = i == _colorIndex;
            if (chosen)
            {
                Rectangle outerRect = colors[i];
                outerRect.Inflate(2, 2);
                using (var outer = new Pen(accent, 2.4f))
                using (var outerPath = StartForm.RoundedRect(outerRect, 8f))
                {
                    g.DrawPath(outer, outerPath);
                }
            }
            using (var ring = new Pen(chosen ? Color.White : Color.FromArgb(210, 218, 236), chosen ? 2.0f : 1.2f))
            using (var path = StartForm.RoundedRect(colors[i], 6f))
            {
                g.DrawPath(ring, path);
            }
        }

        // Tloustka pera - kolecko se stejne tlustym puntikem.
        Rectangle[] widths = WidthRects(pad);
        for (int i = 0; i < widths.Length; i++)
        {
            bool chosen = i == _widthIndex;
            bool hover = IsHover(widths[i]);
            using (var fill = new SolidBrush(chosen ? Color.FromArgb(232, 238, 252) : (hover ? Color.FromArgb(244, 247, 253) : Color.FromArgb(248, 249, 252))))
            using (var border = new Pen(chosen ? accent : Color.FromArgb(226, 231, 242), chosen ? 1.6f : 1.2f))
            using (var path = StartForm.RoundedRect(widths[i], 8f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            int dotSize = (int)(Widths[i] * 1.6f);
            int cx = widths[i].X + widths[i].Width / 2;
            int cy = widths[i].Y + widths[i].Height / 2;
            using (var dot = new SolidBrush(Palette[_colorIndex]))
            {
                g.FillEllipse(dot, cx - dotSize / 2, cy - dotSize / 2, dotSize, dotSize);
            }
        }

        // Nastroje - pri uzke plose jen ikonka, jinak ikonka a zkraceny popisek.
        Rectangle[] tools = ToolRects(pad);
        bool narrow = tools[0].Width < 64;
        string[] labels = narrow ? ToolShortLabels() : ToolLabels();
        for (int i = 0; i < tools.Length; i++)
        {
            bool chosen = i == _tool;
            bool hover = IsHover(tools[i]);
            using (var fill = new SolidBrush(chosen ? Color.FromArgb(232, 238, 252) : (hover ? Color.FromArgb(244, 247, 253) : Color.FromArgb(248, 249, 252))))
            using (var border = new Pen(chosen ? accent : Color.FromArgb(226, 231, 242), chosen ? 1.6f : 1.2f))
            using (var path = StartForm.RoundedRect(tools[i], 9f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            if (narrow)
            {
                PaintToolIcon(g, tools[i], i, chosen, true);
                continue;
            }
            PaintToolIcon(g, tools[i], i, chosen, false);
            using (var font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(chosen ? accent : Color.FromArgb(82, 98, 128)))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Near;
                format.LineAlignment = StringAlignment.Center;
                Rectangle textArea = tools[i];
                textArea.X += 22;
                textArea.Width -= 24;
                g.DrawString(labels[i], font, brush, textArea, format);
            }
        }
    }

    private bool IsHover(Rectangle rect)
    {
        return _hasHoverPoint && rect.Contains(_hoverPoint);
    }

    private static void PaintToolIcon(Graphics g, Rectangle rect, int tool, bool chosen, bool centered)
    {
        int cx = centered ? rect.X + rect.Width / 2 : rect.X + 12;
        int cy = rect.Y + rect.Height / 2 + 1;
        Color color = chosen ? Color.FromArgb(64, 96, 160) : Color.FromArgb(150, 168, 200);
        using (var pen = new Pen(color, 1.9f))
        {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            if (tool == 0) // pero
            {
                g.DrawLine(pen, cx - 4, cy + 5, cx + 5, cy - 5);
            }
            else if (tool == 1) // guma
            {
                g.DrawRectangle(pen, cx - 5, cy - 3, 10, 7);
            }
            else if (tool == 2) // cara
            {
                g.DrawLine(pen, cx - 5, cy + 5, cx + 5, cy - 5);
            }
            else if (tool == 3) // obdelnik
            {
                g.DrawRectangle(pen, cx - 5, cy - 4, 10, 8);
            }
            else // kruh
            {
                g.DrawEllipse(pen, cx - 5, cy - 5, 10, 10);
            }
        }
    }

    private static void PaintSmallButton(Graphics g, Rectangle rect, string text, bool hover, Color textColor)
    {
        using (var fill = new SolidBrush(hover ? Color.FromArgb(244, 247, 253) : Color.FromArgb(248, 249, 252)))
        using (var border = new Pen(Color.FromArgb(226, 231, 242), 1.2f))
        using (var path = StartForm.RoundedRect(rect, rect.Height / 2f))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }
        using (var font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var brush = new SolidBrush(textColor))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString(text, font, brush, rect, format);
        }
    }

    /// <summary>Tah nebo tvar s barvou a tloustkou, s jakou byl udelany.</summary>
    private static void DrawStroke(Graphics g, Stroke stroke)
    {
        if (stroke.Points.Count == 0) return;
        if (stroke.Shape < 2)
        {
            using (var pen = new Pen(stroke.Color, stroke.Width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                if (stroke.Points.Count == 1)
                {
                    g.DrawEllipse(pen, stroke.Points[0].X - 1, stroke.Points[0].Y - 1, 2, 2);
                }
                else
                {
                    // Hladka krivka: body se spoji pres zakulacene Bezierovy krivky,
                    // takze tah nevypada jako lomena cara, i kdyz mys skace.
                    DrawSmoothLine(g, pen, stroke.Points);
                }
            }
            return;
        }
        // Tvar: prvni bod = zacatek, druhy bod = konec (druhy roh / protilehly bod).
        if (stroke.Points.Count < 2) return;
        using (var pen = new Pen(stroke.Color, stroke.Width))
        {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            Point a = stroke.Points[0];
            Point b = stroke.Points[stroke.Points.Count - 1];
            if (stroke.Shape == 2)
            {
                g.DrawLine(pen, a, b);
            }
            else
            {
                g.DrawEllipse(pen, ShapeBox(a, b, stroke.Shape));
            }
        }
    }

    /// <summary>
    /// Hladka krivka skrz vsechny body tahu. Kazdy bod je rizeny bod, mezilehle
    /// body tvori zakulacene spoje - vysledkem je plynuly tah.
    /// </summary>
    private static void DrawSmoothLine(Graphics g, Pen pen, List<Point> points)
    {
        if (points.Count < 3)
        {
            g.DrawLines(pen, points.ToArray());
            return;
        }
        using (var path = new GraphicsPath())
        {
            path.AddCurve(points.ToArray(), 0.35f);
            // Vykresli jen zaoblenou krivku, ne i lomenou caru.
            g.DrawPath(pen, path);
        }
    }

    /// <summary>Obdelnik mezi dvema body; u kruhu je ctvrecovy, aby to byl kruh.</summary>
    private static Rectangle ShapeBox(Point a, Point b, int shape)
    {
        int left = Math.Min(a.X, b.X);
        int top = Math.Min(a.Y, b.Y);
        int width = Math.Abs(a.X - b.X);
        int height = Math.Abs(a.Y - b.Y);
        if (shape == 4)
        {
            int size = Math.Max(width, height);
            return new Rectangle(left, top, Math.Max(1, size), Math.Max(1, size));
        }
        return new Rectangle(left, top, Math.Max(1, width), Math.Max(1, height));
    }

    /// <summary>Nahled tvaru pri kresleni - jemna predloha, aby bylo videt, co vznikne.</summary>
    private void PaintShapePreview(Graphics g, Stroke stroke)
    {
        if (stroke.Points.Count < 2) return;
        Point start = stroke.Points[0];
        Point end = stroke.Points[stroke.Points.Count - 1];
        using (var pen = new Pen(Color.FromArgb(110, Palette[_colorIndex]), 1.4f))
        {
            pen.DashStyle = DashStyle.Dash;
            if (stroke.Shape == 2)
            {
                g.DrawLine(pen, start, end);
            }
            else
            {
                g.DrawEllipse(pen, ShapeBox(start, end, stroke.Shape));
            }
        }
    }

    // ---- ovladani mysi ------------------------------------------------

    /// <summary>
    /// Zacatek tahu. Vrati true, kdyz klik byl na plose (a je treba prekreslit).
    /// Klik na tlacitko (barva, tloustka, nastroj, zvetseni, zpet, smazat) nic nekresli.
    /// </summary>
    public bool MouseDown(Rectangle pad, Point p)
    {
        if (!pad.Contains(p)) return false;
        if (ClickHeader(pad, p)) return true;

        // Kresli se jen na vnitrni plose pod hlavickou.
        if (!InkRect(pad).Contains(p)) return false;

        // Guma maze tahy pod mysi - novy tah se nevytvari.
        if (_tool == 1)
        {
            EraseAt(Clamp(pad, p));
            return true;
        }

        _current = new Stroke();
        _current.Color = Palette[_colorIndex];
        _current.Width = Widths[_widthIndex];
        _current.Shape = _tool >= 2 ? _tool : 0;
        _current.Points.Add(Clamp(pad, p));
        return true;
    }

    /// <summary>Klik na hlavicku plochy - zmena nastroje, barvy, tlustky, smazani.</summary>
    private bool ClickHeader(Rectangle pad, Point p)
    {
        if (ClearRect(pad).Contains(p))
        {
            Clear();
            return true;
        }
        if (UndoRect(pad).Contains(p))
        {
            Undo();
            return true;
        }
        if (!_largeMode && ExpandRect(pad).Contains(p))
        {
            // Zvetseni uz nezvetsuje plochu v tomto okne - obrazovka pozna, ze
            // ma otevrit samostatne velke okno.
            _expandRequested = true;
            return true;
        }
        Rectangle[] colors = ColorRects(pad);
        for (int i = 0; i < colors.Length; i++)
        {
            if (colors[i].Contains(p))
            {
                _colorIndex = i;
                return true;
            }
        }
        Rectangle[] widths = WidthRects(pad);
        for (int i = 0; i < widths.Length; i++)
        {
            if (widths[i].Contains(p))
            {
                _widthIndex = i;
                return true;
            }
        }
        Rectangle[] tools = ToolRects(pad);
        for (int i = 0; i < tools.Length; i++)
        {
            if (tools[i].Contains(p))
            {
                _tool = i;
                return true;
            }
        }
        return false;
    }

    /// <summary>Guma - smaze tahy, ktere se dotykaji bodu.</summary>
    private void EraseAt(Point p)
    {
        float radius = 14f;
        for (int i = _strokes.Count - 1; i >= 0; i--)
        {
            Stroke s = _strokes[i];
            bool hit = false;
            for (int k = 0; k < s.Points.Count && !hit; k++)
            {
                Point sp = s.Points[k];
                if (Math.Abs(sp.X - p.X) <= radius && Math.Abs(sp.Y - p.Y) <= radius)
                {
                    hit = true;
                }
            }
            if (hit)
            {
                _strokes.RemoveAt(i);
            }
        }
    }

    /// <summary>Je bod nad plochou na kresleni?</summary>
    public bool Contains(Rectangle pad, Point p)
    {
        return pad.Contains(p);
    }

    /// <summary>Bod omezeny na vnitrek plochy pro kresleni.</summary>
    private static Point Clamp(Rectangle pad, Point p)
    {
        Rectangle inner = new Rectangle(pad.X + 13, pad.Y + HeaderHeight(pad) + 1,
            pad.Width - 26, Math.Max(8, pad.Height - HeaderHeight(pad) - 14));
        return new Point(
            Math.Max(inner.X, Math.Min(inner.Right, p.X)),
            Math.Max(inner.Y, Math.Min(inner.Bottom, p.Y)));
    }

    /// <summary>Pokracovani tahu. Vrati true, kdyz se ma plocha prekreslit.</summary>
    public bool MouseMove(Rectangle pad, Point p, bool drawing)
    {
        bool changed = UpdateHover(pad, p);
        if (drawing && _tool == 1)
        {
            EraseAt(Clamp(pad, p));
            return true;
        }
        if (drawing && _current != null)
        {
            Point clamped = Clamp(pad, p);
            if (_current.Shape == 0)
            {
                Point last = _current.Points[_current.Points.Count - 1];
                // Body tahu se ukladaji jen kdyz se mys posunula dost daleko.
                // Diky tomu neni v tahu tisice bodu a krivka se pocita rychle.
                int dx = last.X - clamped.X;
                int dy = last.Y - clamped.Y;
                if (dx * dx + dy * dy >= 4)
                {
                    _current.Points.Add(clamped);
                    return true;
                }
            }
            else if (_current.Points.Count >= 2)
            {
                _current.Points[1] = clamped;
                return true;
            }
            else
            {
                _current.Points.Add(clamped);
                return true;
            }
        }
        return changed;
    }

    /// <summary>Konec tahu. Vrati true, kdyz se ma plocha prekreslit.</summary>
    public bool MouseUp()
    {
        if (_current == null) return false;
        if (_current.Shape == 0)
        {
            if (_current.Points.Count > 1)
            {
                _strokes.Add(_current);
            }
        }
        else if (_current.Points.Count >= 2)
        {
            // Tvar s nulovou velikosti (kliknuti bez tahu) se neuklada.
            Point a = _current.Points[0];
            Point b = _current.Points[1];
            if (Math.Abs(a.X - b.X) > 2 || Math.Abs(a.Y - b.Y) > 2)
            {
                _strokes.Add(_current);
            }
        }
        _current = null;
        return true;
    }

    private bool UpdateHover(Rectangle pad, Point p)
    {
        bool changed = false;
        bool overClear = pad.Contains(p) && ClearRect(pad).Contains(p);
        if (overClear != _hoverClear)
        {
            _hoverClear = overClear;
            changed = true;
        }
        bool overPad = pad.Contains(p) && InkRect(pad).Contains(p);
        if (overPad != _hoverPad)
        {
            _hoverPad = overPad;
            changed = true;
        }
        if (pad.Contains(p))
        {
            _hasHoverPoint = true;
            _hoverPoint = p;
        }
        else if (_hasHoverPoint)
        {
            _hasHoverPoint = false;
            changed = true;
        }
        return changed;
    }

    /// <summary>Jiny obrazek (napr. dalsi otazka) ma prazdnou plochu.</summary>
    public bool IsDrawing
    {
        get { return _current != null || _tool == 1; }
    }

    /// <summary>Kurzor ruky nad plochou.</summary>
    public bool ShowHandOverPad
    {
        get { return _hoverPad || _hoverClear; }
    }
}
