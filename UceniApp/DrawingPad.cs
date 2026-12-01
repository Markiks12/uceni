using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Misto na kresleni pri pocitani (pomucka pro matematiku). Kresli se mysi
/// nebo dotykovym perem a vsechno jde jednim kliknutim smazat.
/// Pouziva se na ucebni strance i v testu matematiky.
/// </summary>
public sealed class DrawingPad
{
    private readonly List<Point[]> _strokes = new List<Point[]>();
    private List<Point> _current;
    private bool _hoverClear;
    private bool _hoverPad;

    public DrawingPad()
    {
    }

    /// <summary>Je na plose neco nakresleno?</summary>
    public bool HasInk
    {
        get { return _strokes.Count > 0 || _current != null; }
    }

    /// <summary>Smaze vsechno nakreslene.</summary>
    public void Clear()
    {
        _strokes.Clear();
        _current = null;
    }

    /// <summary>Tlacitko "Smazat" stoji v pravem hornim rohu plochy.</summary>
    public Rectangle ClearRect(Rectangle pad)
    {
        int w = 84;
        int h = 28;
        return new Rectangle(pad.Right - w - 14, pad.Y + 10, w, h);
    }

    /// <summary>Vnitrni plocha, na kterou se kresli (pod hlavickou a uvnitr okraju).</summary>
    public Rectangle InkRect(Rectangle pad)
    {
        return new Rectangle(pad.X + 12, pad.Y + 46, pad.Width - 24, Math.Max(10, pad.Height - 58));
    }

    /// <summary>Prekreslena cela plocha (pozadi, kresba, hlavicka, tlacitko).</summary>
    public void Paint(Graphics g, Rectangle pad, Color top, Color bottom)
    {
        PaintPadCard(g, pad, 18f, Color.White, Color.FromArgb(220, 228, 246), 12);

        // Jemny ctvereckovy papir, aby se v tom dalo pocitat jako na papire.
        int grid = 26;
        using (var gridPen = new Pen(Color.FromArgb(28, top), 1f))
        {
            gridPen.DashStyle = DashStyle.Dot;
            int left = pad.X + 16;
            int right = pad.Right - 16;
            int gridTop = pad.Y + 48;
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

        // Nakreslene cary - jemne zaoblene. Kresba se orezava na vnitrek plochy,
        // takze tah nikdy nevytece pres hlavicku, okraj ani pod tlacitko Smazat.
        Rectangle inner = InkRect(pad);
        var clip = g.Clip;
        g.SetClip(inner);
        using (var ink = new Pen(bottom, 2.6f))
        {
            ink.StartCap = LineCap.Round;
            ink.EndCap = LineCap.Round;
            ink.LineJoin = LineJoin.Round;
            for (int i = 0; i < _strokes.Count; i++)
            {
                DrawStroke(g, ink, _strokes[i]);
            }
            if (_current != null && _current.Count > 0)
            {
                DrawStroke(g, ink, _current.ToArray());
            }
        }
        g.Clip = clip;

        // Hlavicka plochy.
        using (var headFont = new Font("Segoe UI Semibold", 13f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var headBrush = new SolidBrush(Color.FromArgb(70, 92, 128)))
        {
            g.DrawString("M\u00EDsto na kreslen\u00ED \u2013 po\u010D\u00EDtej si tady", headFont, headBrush, new PointF(pad.X + 16, pad.Y + 14));
        }

        // Tlacitko Smazat.
        Rectangle clear = ClearRect(pad);
        using (var fill = new SolidBrush(_hoverClear ? Color.FromArgb(255, 236, 236) : Color.FromArgb(248, 249, 252)))
        using (var border = new Pen(Color.FromArgb(226, 231, 242), 1.2f))
        using (var path = StartForm.RoundedRect(clear, clear.Height / 2f))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }
        using (var font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var brush = new SolidBrush(AppColors.Wrong))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString("Smazat", font, brush, clear, format);
        }

        // Kdyz je plocha prazdna, ukaze se jemna napoveda uprostred.
        if (!HasInk)
        {
            using (var hintFont = new Font("Segoe UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var hintBrush = new SolidBrush(Color.FromArgb(150, AppColors.Subtitle)))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                string text = "Tady si m\u016F\u017Ee\u0161 pomoc\u00ED my\u0161i kreslit v\u00FDpo\u010Det.";
                g.DrawString(text, hintFont, hintBrush, pad, format);
            }
        }
    }

    private static void DrawStroke(Graphics g, Pen pen, Point[] points)
    {
        if (points.Length == 0) return;
        if (points.Length == 1)
        {
            // Jediny bod - udelame tecku.
            g.DrawEllipse(pen, points[0].X - 1, points[0].Y - 1, 2, 2);
            return;
        }
        g.DrawLines(pen, points);
    }

    /// <summary>Je bod nad plochou na kresleni?</summary>
    public bool Contains(Rectangle pad, Point p)
    {
        return pad.Contains(p);
    }

    // ---- ovladani mysi ------------------------------------------------

    /// <summary>
    /// Zacatek tahu. Vrati true, kdyz klik byl na plose (a je treba prekreslit).
    /// Klik na tlacitko Smazat plochu vymaze.
    /// </summary>
    public bool MouseDown(Rectangle pad, Point p)
    {
        if (!pad.Contains(p)) return false;
        if (ClearRect(pad).Contains(p))
        {
            Clear();
            return true;
        }
        // Kresli se jen na vnitrni plose pod hlavickou.
        if (!InkRect(pad).Contains(p)) return false;
        _current = new List<Point>();
        _current.Add(Clamp(pad, p));
        return true;
    }

    /// <summary>Bod omezeny na vnitrek plochy pro kresleni.</summary>
    private static Point Clamp(Rectangle pad, Point p)
    {
        Rectangle inner = new Rectangle(pad.X + 13, pad.Y + 47, pad.Width - 26, Math.Max(8, pad.Height - 60));
        return new Point(
            Math.Max(inner.X, Math.Min(inner.Right, p.X)),
            Math.Max(inner.Y, Math.Min(inner.Bottom, p.Y)));
    }

    /// <summary>Pokracovani tahu. Vrati true, kdyz se ma plocha prekreslit.</summary>
    public bool MouseMove(Rectangle pad, Point p, bool drawing)
    {
        bool hoverChanged = false;
        bool overClear = pad.Contains(p) && ClearRect(pad).Contains(p);
        if (overClear != _hoverClear)
        {
            _hoverClear = overClear;
            hoverChanged = true;
        }
        bool overPad = pad.Contains(p) && InkRect(pad).Contains(p);
        if (overPad != _hoverPad)
        {
            _hoverPad = overPad;
            hoverChanged = true;
        }

        if (drawing && _current != null)
        {
            Point clamped = Clamp(pad, p);
            Point last = _current[_current.Count - 1];
            // Body se ukladaji jen kdyz se mys posunula - nezapisuji se duplicity.
            if (last.X != clamped.X || last.Y != clamped.Y)
            {
                _current.Add(clamped);
                return true;
            }
        }
        return hoverChanged;
    }

    /// <summary>Konec tahu. Vrati true, kdyz se ma plocha prekreslit.</summary>
    public bool MouseUp()
    {
        if (_current == null) return false;
        if (_current.Count > 1)
        {
            _strokes.Add(_current.ToArray());
        }
        _current = null;
        return true;
    }

    /// <summary>Jiny obrazek (napr. dalsi otazka) ma prazdnou plochu.</summary>
    public bool IsDrawing
    {
        get { return _current != null; }
    }

    /// <summary>Kurzor ruky nad plochou.</summary>
    public bool ShowHandOverPad
    {
        get { return _hoverPad || _hoverClear; }
    }

    /// <summary>Kreslici karta - stejny vzhled jako ostatni karty.</summary>
    private static void PaintPadCard(Graphics g, Rectangle rect, float radius, Color fill, Color border, int shadowAlpha)
    {
        AppScreen.PaintCard(g, rect, radius, fill, border, shadowAlpha);
    }
}
