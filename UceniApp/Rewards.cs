using System;
using System.Drawing;
using System.Drawing.Drawing2D;

/// <summary>
/// Konfety - barevne papirky, ktere padaji po obrazovce. Pouziva se pri vybornem
/// vysledku testu jako odmena. Castice se pocitaji v lokalnim prostoru obrazovky,
/// takze se kresli stejne pri zivem okne i pri ulozeni snimku.
/// </summary>
public sealed class ConfettiBurst
{
    private const int MaxPieces = 220;

    private readonly float[] _x;
    private readonly float[] _y;
    private readonly float[] _vx;
    private readonly float[] _vy;
    private readonly float[] _angle;
    private readonly float[] _spin;
    private readonly float[] _size;
    private readonly float[] _life;
    private readonly Color[] _color;
    private readonly int[] _shape;
    private int _count;

    private static readonly Color[] Palette =
    {
        Color.FromArgb(118, 162, 255),
        Color.FromArgb(70, 116, 236),
        Color.FromArgb(86, 214, 158),
        Color.FromArgb(28, 168, 113),
        Color.FromArgb(255, 190, 96),
        Color.FromArgb(236, 143, 40),
        Color.FromArgb(236, 112, 186),
        Color.FromArgb(255, 224, 102),
        Color.FromArgb(150, 120, 244),
    };

    public ConfettiBurst()
    {
        _x = new float[MaxPieces];
        _y = new float[MaxPieces];
        _vx = new float[MaxPieces];
        _vy = new float[MaxPieces];
        _angle = new float[MaxPieces];
        _spin = new float[MaxPieces];
        _size = new float[MaxPieces];
        _life = new float[MaxPieces];
        _color = new Color[MaxPieces];
        _shape = new int[MaxPieces];

        // Jeden sdileny generator, aby se pri rychlem opakovanem spusteni
        // neopakovaly stejne vzory.
        var random = RewardSystem.Random;
        for (int i = 0; i < MaxPieces; i++)
        {
            _color[i] = Palette[random.Next(Palette.Length)];
            _shape[i] = random.Next(3);
            _size[i] = 6f + (float)random.NextDouble() * 8f;
        }
    }

    /// <summary>Odpali konfety z vrcholu obrazovky.</summary>
    public void Launch(int width, int height, int pieces)
    {
        var random = RewardSystem.Random;
        _count = Math.Min(pieces, MaxPieces);
        for (int i = 0; i < _count; i++)
        {
            _x[i] = random.Next(0, Math.Max(1, width));
            _y[i] = -random.Next(20, Math.Max(21, height / 2));
            _angle[i] = (float)(random.NextDouble() * Math.PI * 2);
            _spin[i] = ((float)random.NextDouble() - 0.5f) * 0.28f;
            float speed = 3.2f + (float)random.NextDouble() * 3.4f;
            _vx[i] = ((float)random.NextDouble() - 0.5f) * 2.2f;
            _vy[i] = speed;
            _life[i] = 1f;
        }
    }

    /// <summary>
    /// Posune castice o jeden snimek. Vraci true, dokud jsou nejake castice videt -
    /// obrazovka pak necha casovac bezet.
    /// </summary>
    public bool Step(int height)
    {
        bool alive = false;
        for (int i = 0; i < _count; i++)
        {
            if (_life[i] <= 0f) continue;
            _x[i] += _vx[i] + (float)Math.Sin(_angle[i]) * 0.6f;
            _y[i] += _vy[i];
            _vy[i] += 0.045f;           // jemne gravitovani
            _angle[i] += _spin[i];
            if (_y[i] > height + 30f)
            {
                _life[i] = 0f;
            }
            else
            {
                alive = true;
            }
        }
        if (!alive) _count = 0;
        return alive;
    }

    public bool IsActive()
    {
        return _count > 0;
    }

    public void Paint(Graphics g)
    {
        if (_count <= 0) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        for (int i = 0; i < _count; i++)
        {
            if (_life[i] <= 0f) continue;
            float size = _size[i];
            var state = g.Save();
            g.TranslateTransform(_x[i], _y[i]);
            g.RotateTransform(_angle[i] * 57.29578f);
            using (var brush = new SolidBrush(_color[i]))
            {
                int shape = _shape[i];
                if (shape == 0)
                {
                    g.FillRectangle(brush, -size / 2f, -size / 4f, size, size / 2f);
                }
                else if (shape == 1)
                {
                    g.FillPolygon(brush, new[]
                    {
                        new PointF(0f, -size / 2f),
                        new PointF(size / 2f, size / 2f),
                        new PointF(-size / 2f, size / 2f)
                    });
                }
                else
                {
                    g.FillEllipse(brush, -size / 3f, -size / 3f, size * 2f / 3f, size * 2f / 3f);
                }
            }
            g.Restore(state);
        }
    }
}

/// <summary>
/// Odmena za uceni: sleduje serii spravnych odpovedi a skore. Pri kazde peti
/// spravnych odpovedi v rade se zobrazi kratke povzbuzeni. Na konci testu se
/// pri dobre presnosti spusti konfety.
/// </summary>
public static class RewardSystem
{
    public static readonly Random Random = new Random();

    /// <summary>Body se scitaji za vsechny testy za sebou.</summary>
    public static int TotalPoints;

    /// <summary>Aktualni serie spravnych odpovedi v bezicim testu.</summary>
    public static int Streak;

    /// <summary>Nejlepsi dosazena serie.</summary>
    public static int BestStreak;

    /// <summary>Kolik odpovedi uz bylo zodpovezeno (pro odmeny).</summary>
    public static int AnsweredCount;

    /// <summary>Kolik testu uz uzivatel dokoncil.</summary>
    public static int FinishedTests;

    /// <summary>Zaznamene odpoved a vraci zpravu k zobrazeni (nebo null).</summary>
    public static string Record(bool correct)
    {
        AnsweredCount++;
        if (correct)
        {
            Streak++;
            TotalPoints += 10 + Math.Min(Streak, 10) * 2;
            if (Streak > BestStreak) BestStreak = Streak;
            if (Streak % 5 == 0)
            {
                return StreakMessage(Streak);
            }
            return null;
        }
        Streak = 0;
        return null;
    }

    /// <summary>Novy test - serie se pocita od zacatku.</summary>
    /// <summary>Body za odpovedi a dokoncene testy.</summary>
    public static int Points
    {
        get { return TotalPoints; }
    }

    public static void ResetStreak()
    {
        Streak = 0;
    }

    public static void FinishTest()
    {
        FinishedTests++;
    }

    /// <summary>Povzbuzeni podle delky serie.</summary>
    public static string StreakMessage(int streak)
    {
        if (streak >= 20) return "Neuv\u011B\u0159iteln\u00E9! " + streak + " v \u0159ad\u011B za sebou!";
        if (streak >= 15) return "Jsi na vln\u011B! " + streak + " spr\u00E1vn\u011B v \u0159ad\u011B!";
        if (streak >= 10) return "Deset v \u0159ad\u011B! Skv\u011Bl\u00E1 pr\u00E1ce.";
        return streak + " spr\u00E1vn\u011B v \u0159ad\u011B! Jen tak d\u00E1l.";
    }

    /// <summary>Pocet hvezdicek (0-3) podle presnosti.</summary>
    public static int Stars(float accuracy)
    {
        if (accuracy >= 0.9f) return 3;
        if (accuracy >= 0.7f) return 2;
        if (accuracy >= 0.5f) return 1;
        return 0;
    }

    /// <summary>Kolik konfet se odpali podle presnosti.</summary>
    public static int ConfettiPieces(float accuracy)
    {
        if (accuracy >= 0.9f) return 220;
        if (accuracy >= 0.8f) return 150;
        if (accuracy >= 0.7f) return 90;
        return 0;
    }

    /// <summary>Motivacni zprava na vysledek.</summary>
    public static string ResultMessage(float accuracy)
    {
        if (accuracy >= 0.95f) return "Perfektn\u00ED! Um\u00ED\u0161 to na jedni\u010Dku.";
        if (accuracy >= 0.85f) return "V\u00FDborn\u011B! Jen p\u00E1r drobnost\u00ED a je to.";
        if (accuracy >= 0.7f) return "Dobr\u00E1 pr\u00E1ce \u2013 p\u00E1r v\u011Bc\u00ED je\u0161t\u011B procvi\u010Dit.";
        if (accuracy >= 0.5f) return "Solidn\u00ED z\u00E1klad \u2013 zkus to je\u0161t\u011B jednou.";
        return "Nevad\u00ED \u2013 projdi si pravidla a zkus to znovu.";
    }
}

/// <summary>Kresli hvezdicky hodnoceni (plne, prazdne).</summary>
public static class StarPainter
{
    public static void Paint(Graphics g, RectangleF rect, int filled, int total)
    {
        float size = Math.Min(rect.Width / Math.Max(total, 1), rect.Height);
        float gap = (rect.Width - size * total) / Math.Max(total, 1);
        for (int i = 0; i < total; i++)
        {
            float x = rect.X + i * (size + gap);
            PaintStar(g, new RectangleF(x, rect.Y, size, size), i < filled);
        }
    }

    private static void PaintStar(Graphics g, RectangleF r, bool filled)
    {
        var points = new PointF[10];
        float cx = r.X + r.Width / 2f;
        float cy = r.Y + r.Height / 2f;
        float outer = Math.Min(r.Width, r.Height) / 2f;
        float inner = outer * 0.45f;
        for (int i = 0; i < 10; i++)
        {
            double angle = -Math.PI / 2 + i * Math.PI / 5;
            float radius = i % 2 == 0 ? outer : inner;
            points[i] = new PointF(cx + (float)(Math.Cos(angle) * radius),
                                   cy + (float)(Math.Sin(angle) * radius));
        }

        using (var path = new GraphicsPath())
        {
            path.AddPolygon(points);
            path.CloseFigure();
            if (filled)
            {
                using (var brush = new SolidBrush(Color.FromArgb(255, 196, 58)))
                {
                    g.FillPath(brush, path);
                }
                using (var edge = new Pen(Color.FromArgb(232, 158, 20), 1.3f))
                {
                    g.DrawPath(edge, path);
                }
            }
            else
            {
                using (var brush = new SolidBrush(Theme.Track))
                {
                    g.FillPath(brush, path);
                }
                using (var edge = new Pen(Theme.Outline, 1.2f))
                {
                    g.DrawPath(edge, path);
                }
            }
        }
    }
}
