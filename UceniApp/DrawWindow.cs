using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Samostatne okno jen na kresleni. Otevira se tlacitkem zvetseni na plose.
/// Neni to obrazovka v hlavnim okne - je to vlastni okno aplikace, ktere
/// se samo nezavira: uzivatel ho zavre krizkem nebo tlacitkem "Zavrit".
/// Kresba se sdili se stejnou plochou jako v hlavnim okne, takze se nic neztrati.
/// </summary>
public class DrawWindow : Form
{
    private readonly DrawingPad _pad;
    private readonly Color _top;
    private readonly Color _bottom;
    private readonly Control _owner;
    private readonly Timer _timer;
    private bool _hoverClose;

    public DrawWindow(DrawingPad pad, Color top, Color bottom)
        : this(pad, top, bottom, null)
    {
    }

    public DrawWindow(DrawingPad pad, Color top, Color bottom, Control owner)
    {
        _owner = owner;
        _pad = pad;
        _top = top;
        _bottom = bottom;
        // Plocha pozna, ze je v samostatnem velkem okne (popisek a napoveda).
        _pad.LargeMode = true;

        Text = "Kreslen\u00ED - velk\u00E9 okno";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1180, 820);
        MinimumSize = new Size(720, 520);
        BackColor = AppColors.BackgroundTop;
        DoubleBuffered = true;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        // Casovac jen pro jemne rozsviceni tlacitka Zavrit.
        _timer = new Timer();
        _timer.Interval = 16;
        _timer.Tick += delegate { AnimTick(); };
        Shown += delegate { _timer.Start(); };
        FormClosed += delegate
        {
            _timer.Stop();
            _timer.Dispose();
            // Po zavreni okna je plocha zase bezna (popisek jako v hlavnim okne).
            _pad.LargeMode = false;
            if (_owner != null && !_owner.IsDisposed)
            {
                _owner.Invalidate();
            }
        };
    }

    /// <summary>Plocha, na kterou se kresli. Je pod hornim pruhem s tlacitkem Zavrit.</summary>
    public Rectangle PadRect()
    {
        int top = 64;
        return new Rectangle(20, top, ClientSize.Width - 40, ClientSize.Height - top - 20);
    }

    /// <summary>Tlacitko "Zavrit" vlevo nahore v hornim pruhu.</summary>
    public Rectangle CloseRect()
    {
        return new Rectangle(20, 12, 132, 40);
    }

    private void AnimTick()
    {
        // Kresleni je plynulejsi, kdyz se neprekresluje cely obraz pri kazdem
        // pohybu mysi - jen kdyz se meni rozsviceni tlacitka.
        bool busy = Glide(ref _glow, _hoverClose ? 1f : 0f);
        Invalidate(CloseRect());
        if (!busy) _timer.Stop();
    }

    private float _glow;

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

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool hover = CloseRect().Contains(e.Location);
        if (hover != _hoverClose)
        {
            _hoverClose = hover;
            _timer.Start();
        }
        if (_pad.MouseMove(PadRect(), e.Location, e.Button == MouseButtons.Left))
        {
            Invalidate(PadRect());
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        if (_pad.MouseDown(PadRect(), e.Location))
        {
            Invalidate(PadRect());
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_pad.IsDrawing)
        {
            if (_pad.MouseUp())
            {
                Invalidate(PadRect());
            }
            return;
        }
        if (e.Button != MouseButtons.Left) return;
        if (CloseRect().Contains(e.Location)) return;
    }

    protected override bool IsInputKey(Keys keyData)
    {
        return base.IsInputKey(keyData);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        // Jemne pozadi okna.
        using (var brush = new LinearGradientBrush(ClientRectangle,
            AppColors.BackgroundTop, AppColors.BackgroundBottom, LinearGradientMode.Vertical))
        {
            g.FillRectangle(brush, ClientRectangle);
        }

        // Plocha na kresleni pres cele okno.
        Rectangle pad = PadRect();
        _pad.Paint(g, pad, _top, _bottom);

        // Tlacitko "Zavrit" - jen na okne, aby slo okno snadno zavrit.
        PaintCloseButton(g);
    }

    private void PaintCloseButton(Graphics g)
    {
        Rectangle rect = CloseRect();
        float glow = _glow;
        using (var shadow = new SolidBrush(Color.FromArgb((int)(22 + 12 * glow), AppColors.Shadow)))
        using (var shadowPath = StartForm.RoundedRect(new Rectangle(rect.X, rect.Y + 3 + (int)(glow * 2f), rect.Width, rect.Height), 22f))
        {
            g.FillPath(shadow, shadowPath);
        }
        using (var fill = new SolidBrush(Color.White))
        using (var border = new Pen(Color.FromArgb(214, 226, 246), 1f))
        using (var font = new Font("Segoe UI Semibold", 16f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var textBrush = new SolidBrush(AppColors.AccentBottom))
        {
            using (var path = StartForm.RoundedRect(rect, 22f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                g.DrawString("\u2190 Zav\u0159\u00EDt", font, textBrush, rect, format);
            }
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        // Esc okno zavre, ale i tak ho jde zavrit krizkem.
        if (e.KeyCode == Keys.Escape)
        {
            Close();
        }
    }
}
