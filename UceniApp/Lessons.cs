using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Jeden okruh uceni: nazev, popis, barvy, karticky s pravidly a banka otazek.
/// Vsechny predmety (cestina i chemie) pouzivaji stejnou ucebni stranku a test,
/// takze vypadaji a chovaji se stejne.
/// </summary>
public sealed class LessonTopic
{
    private readonly string _title;
    private readonly string _subtitle;
    private readonly string _tip;
    private readonly string[] _ruleTitles;
    private readonly string[] _rules;
    private readonly QuizQuestion[] _bank;
    private readonly Color _top;
    private readonly Color _bottom;
    private readonly bool _hasPad;

    public LessonTopic(string title, string subtitle, string tip,
                       string[] ruleTitles, string[] rules,
                       QuizQuestion[] bank, Color top, Color bottom)
        : this(title, subtitle, tip, ruleTitles, rules, bank, top, bottom, true)
    {
    }

    public LessonTopic(string title, string subtitle, string tip,
                       string[] ruleTitles, string[] rules,
                       QuizQuestion[] bank, Color top, Color bottom, bool hasPad)
    {
        _title = title;
        _subtitle = subtitle;
        _tip = tip;
        _ruleTitles = ruleTitles;
        _rules = rules;
        _bank = bank;
        _top = top;
        _bottom = bottom;
        _hasPad = hasPad;
    }

    /// <summary>Jedinecny klic okruhu pro zasobnik Zpet (napr. "cz-pravopis").</summary>
    public string Key
    {
        get
        {
            return "t:" + _title;
        }
    }

    public string Title { get { return _title; } }
    public string Subtitle { get { return _subtitle; } }
    public string Tip { get { return _tip; } }
    public string[] RuleTitles { get { return _ruleTitles; } }
    public string[] Rules { get { return _rules; } }
    public QuizQuestion[] Bank { get { return _bank; } }
    public Color Top { get { return _top; } }
    public Color Bottom { get { return _bottom; } }

    /// <summary>Okruh ma pri sobe misto na kresleni - ted maji plochu vsechny okruhy.</summary>
    public bool HasPad { get { return _hasPad; } }
}

/// <summary>
/// Registr vsech okruhu. Obrazovka okruhu si obrazek, barvy a otazky bere odtud.
/// </summary>
public static class LessonCatalog
{
    private static Dictionary<string, LessonTopic> _topics;

    /// <summary>Je to okruh soli? Ten ma vlastni uceni se sipkami.</summary>
    public static bool IsSaltTopic(LessonTopic topic)
    {
        return topic != null && topic.Title == "N\u00E1zvoslov\u00ED sol\u00ED";
    }

    /// <summary>Vrati okruh podle nazvu (vsechny okruhy maji jedinecny nazev).</summary>
    public static LessonTopic Find(string title)
    {
        if (_topics == null)
        {
            _topics = new Dictionary<string, LessonTopic>();
            LessonTopic[] all = CzechTopics();
            foreach (LessonTopic t in all)
            {
                _topics[t.Title] = t;
            }
            LessonTopic[] chem = ChemistryTopics();
            foreach (LessonTopic t in chem)
            {
                _topics[t.Title] = t;
            }
            LessonTopic[] math = MathTopics();
            foreach (LessonTopic t in math)
            {
                _topics[t.Title] = t;
            }
            LessonTopic[] phys = PhysicsTopics();
            foreach (LessonTopic t in phys)
            {
                _topics[t.Title] = t;
            }
            LessonTopic[] history = HistoryTopics();
            foreach (LessonTopic t in history)
            {
                _topics[t.Title] = t;
            }
            LessonTopic[] geography = GeographyTopics();
            foreach (LessonTopic t in geography)
            {
                _topics[t.Title] = t;
            }
        }
        LessonTopic found;
        return _topics.TryGetValue(title, out found) ? found : null;
    }

    public static LessonTopic[] CzechTopics()
    {
        return new LessonTopic[]
        {
            CzechLessons.Pravopis(),
            CzechLessons.SlovniDruhy(),
            CzechLessons.VetnaSkladba(),
            CzechLessons.SlovniZasoba(),
            CzechLessons.Tvaroslovi(),
            CzechLessons.Souveti(),
            CzechLessons.PravidlaPravopisu(),
            CzechLessons.LiterarniTeorie(),
            CzechLessons.SlovesneTridy(),
            CzechLessons.VetneCleny(),
            CzechLessons.PravopisnaCviceni(),
            CzechLessons.PodstatnaJmena(),
        };
    }

    public static LessonTopic[] ChemistryTopics()
    {
        return new LessonTopic[]
        {
            ChemistryLessons.Uvod(),
            ChemistryLessons.SlozeniLatky(),
            ChemistryLessons.Prvky(),
            ChemistryLessons.Slouceniny(),
            ChemistryLessons.Nazvoslovi(),
            ChemistryLessons.NazvosloviSoli(),
            ChemistryLessons.Reakce(),
            ChemistryLessons.KyselinyBaze(),
            ChemistryLessons.Smichane(),
            ChemistryLessons.OrganickaLatky(),
        };
    }

    public static LessonTopic[] MathTopics()
    {
        return new LessonTopic[]
        {
            MathLessons.Rovnice(),
            MathLessons.Procenta(),
            MathLessons.Vyrazy(),
            MathLessons.Mocniny(),
            MathLessons.Funkce(),
            MathLessons.Geometrie(),
            MathLessons.Pythagoras(),
            MathLessons.Podobnost(),
            MathLessons.Statistika(),
        };
    }

    public static LessonTopic[] PhysicsTopics()
    {
        return new LessonTopic[]
        {
            PhysicsLessons.Pohyb(),
            PhysicsLessons.Tlak(),
            PhysicsLessons.Prace(),
            PhysicsLessons.Elektrina(),
            PhysicsLessons.Obvody(),
            PhysicsLessons.Magnetismus(),
            PhysicsLessons.Vlneni(),
            PhysicsLessons.Optika(),
            PhysicsLessons.Astronomie(),
        };
    }

    public static LessonTopic[] HistoryTopics()
    {
        return new LessonTopic[]
        {
            HistoryLessons.Pravek(),
            HistoryLessons.Starovek(),
            HistoryLessons.Stredovek(),
            HistoryLessons.Novovek(),
            HistoryLessons.PrvniValka(),
            HistoryLessons.DruhaValka(),
            HistoryLessons.StudenaValka(),
            HistoryLessons.Cesko(),
            HistoryLessons.Kultura(),
        };
    }

    public static LessonTopic[] GeographyTopics()
    {
        return new LessonTopic[]
        {
            GeographyLessons.Planeta(),
            GeographyLessons.Mapy(),
            GeographyLessons.Atmosfera(),
            GeographyLessons.Hydrosfera(),
            GeographyLessons.Litosfera(),
            GeographyLessons.Biosfera(),
            GeographyLessons.Svetadily(),
            GeographyLessons.Cesko(),
            GeographyLessons.Hospodarstvi(),
        };
    }
}

/// <summary>Barevne tematy pro okruhy - jemne odlisne odstiny kazdeho okruhu.</summary>
public static class TopicColors
{
    public static readonly Color[] Tops =
    {
        Color.FromArgb(118, 162, 255),
        Color.FromArgb(86, 214, 158),
        Color.FromArgb(255, 190, 96),
        Color.FromArgb(236, 112, 186),
        Color.FromArgb(150, 120, 244),
        Color.FromArgb(64, 196, 222),
    };

    public static readonly Color[] Bottoms =
    {
        Color.FromArgb(70, 116, 236),
        Color.FromArgb(28, 168, 113),
        Color.FromArgb(236, 143, 40),
        Color.FromArgb(206, 72, 148),
        Color.FromArgb(112, 84, 214),
        Color.FromArgb(28, 148, 178),
    };

    public static Color Top(int index)
    {
        return Tops[index % Tops.Length];
    }

    public static Color Bottom(int index)
    {
        return Bottoms[index % Bottoms.Length];
    }
}

/// <summary>
/// Ucebni stranka jednoho okruhu: karticky s pravidly, tip, volba poctu otazek
/// a tlacitko Vyzkouset. Je stejna pro vsechny predmety - obsah se bere z okruhu.
/// </summary>
public class LessonInfoScreen : AppScreen
{
    private readonly LessonTopic _topic;
    private readonly DrawingPad _pad;
    private readonly Timer _animTimer;
    private float _startGlow;
    private float _studyGlow;
    private bool _startHover;
    private bool _studyHover;

    public LessonInfoScreen(LessonTopic topic)
    {
        _topic = topic;
        _pad = topic.HasPad ? new DrawingPad() : null;
        if (StartForm.ChosenQuestionCount == 0)
        {
            StartForm.ChosenQuestionCount = 15;
        }
        _animTimer = new Timer();
        _animTimer.Interval = 16;
        _animTimer.Tick += delegate { AnimTick(); };
    }

    /// <summary>Plynule posuny hover efektu - tlacitko se zvedne a Zpet se rozsviti.</summary>
    private void AnimTick()
    {
        bool busy = false;
        float startTarget = _startHover ? 1f : 0f;
        if (Math.Abs(_startGlow - startTarget) >= 0.01f)
        {
            _startGlow = Ease.Approach(_startGlow, startTarget, 0.15f);
            busy = true;
        }
        else if (_startGlow != startTarget)
        {
            _startGlow = startTarget;
        }

        int before = (int)(BackGlow * 100f);
        AnimateBaseHover();
        if ((int)(BackGlow * 100f) != before) busy = true;

        float studyTarget = _studyHover ? 1f : 0f;
        if (Math.Abs(_studyGlow - studyTarget) >= 0.01f)
        {
            _studyGlow = Ease.Approach(_studyGlow, studyTarget, 0.15f);
            busy = true;
        }
        else if (_studyGlow != studyTarget)
        {
            _studyGlow = studyTarget;
        }

        Invalidate(StartButtonRect(Width));
        Invalidate(StudyButtonRect(Width));
        Invalidate(BackRect);
        if (!busy)
        {
            _animTimer.Stop();
            Invalidate(StartButtonRect(Width));
        }
    }

    protected override void OnShownInWindow()
    {
        _animTimer.Start();
    }

    protected override void OnLeavingScreen()
    {
        _animTimer.Stop();
        _animTimer.Dispose();
    }

    public LessonTopic Topic
    {
        get { return _topic; }
    }

    protected override string HeaderTitle
    {
        get { return _topic.Title; }
    }

    protected override string HeaderSubtitle
    {
        get { return _topic.Subtitle; }
    }

    // ---- rozvrzeni -------------------------------------------------------

    /// <summary>Hlavni obsahova sirka - vsechno se srovnava na stejne stredove ose.</summary>
    public int ContentWidth()
    {
        return Math.Min(Width - 96, 960);
    }

    /// <summary>
    /// Mrizka karticek s pravidly. Pro sest pravidel jsou tri sloupce a dva radky,
    /// pro vic pravidel se sloupce prispusobi, aby vsechno zustalo na obrazovce.
    /// </summary>
    public Rectangle[] RuleCardRects()
    {
        int w = ContentWidth();
        int left = (Width - w) / 2;
        int gap = 16;
        int count = _topic.RuleTitles.Length;

        // Vpravo je misto na kresleni, karty se proto vejdou do leve casti.
        // Pocet sloupcu urcuje pocet pravidel, ne pritomnost plochy - karty tak
        // zustanou ctive i tehdy, kdyz je vedle nich plocha na kresleni.
        int gridWidth = w;
        int columns = count <= 6 ? 3 : 4;
        if (_topic.HasPad)
        {
            Rectangle pad = PadRect();
            gridWidth = pad.Left - left - gap;
            // Pri sesti pravidlech se tri sloupce vedle uzke plochy vejdou, pri
            // vetsim poctu staci dva sloupce se sirsimi kartami.
            if (count > 6) columns = 2;
        }
        int rows = (count + columns - 1) / columns;
        int cardWidth = (gridWidth - gap * (columns - 1)) / columns;
        int cardHeight = CardHeight(rows);
        int startTop = GridTop(rows);
        var result = new Rectangle[count];
        for (int i = 0; i < count; i++)
        {
            int row = i / columns;
            int column = i % columns;
            result[i] = new Rectangle(left + column * (cardWidth + gap), startTop + row * (cardHeight + gap), cardWidth, cardHeight);
        }
        return result;
    }

    /// <summary>Sirka plochy na kresleni vedle karticek (uzka, aby zbyllo misto na karty).</summary>
    private int PadWidth()
    {
        return Math.Min(300, ContentWidth() / 3);
    }

    /// <summary>Misto na kresleni vpravo vedle karticek, nebo pres celou obrazovku.</summary>
    public Rectangle PadRect()
    {
        if (_pad != null && _pad.Expanded)
        {
            // Zvetsena plocha pouzije celou obrazovku pod tlacitkem Zpet.
            int margin = 24;
            return new Rectangle(margin, ContentTop - 60, Width - margin * 2, Height - (ContentTop - 60) - margin);
        }
        int w = PadWidth();
        int count = _topic.RuleTitles.Length;
        // Plocha zacina ve stejne vysce jako mrizka karticek (se stejnym poctem radku).
        int columns = count <= 6 ? 3 : 2;
        int rows = (count + columns - 1) / columns;
        int top = GridTop(rows);
        // Plocha konci nad tipem, stejne jako mrizka karticek.
        int bottom = CountButtonRects(Width)[0].Top - 82;
        return new Rectangle(Width - (Width - ContentWidth()) / 2 - w, top, w, Math.Max(160, bottom - top));
    }

    /// <summary>Je plocha na kresleni zvetsena pres celou obrazovku?</summary>
    private bool PadExpanded
    {
        get { return _pad != null && _pad.Expanded; }
    }

    /// <summary>Vyska jedne karticky s pravidlem.</summary>
    private int CardHeight(int rows)
    {
        int gap = 16;
        int top = ContentTop + 8;
        // Karty musi skoncit nad tipem a nad volbou poctu otazek.
        int bottom = CountButtonRects(Width)[0].Top - 82;
        int availableHeight = bottom - top;
        int maxHeight = 190;
        return Math.Max(72, Math.Min(maxHeight, (availableHeight - gap * (rows - 1)) / rows));
    }

    /// <summary>Vrsek mrizky karticek podle volneho mista.</summary>
    private int GridTop(int rows)
    {
        int gap = 16;
        int top = ContentTop + 8;
        int bottom = CountButtonRects(Width)[0].Top - 82;
        int availableHeight = bottom - top;
        int cardHeight = CardHeight(rows);
        int totalHeight = cardHeight * rows + gap * (rows - 1);
        return top + (availableHeight - totalHeight) / 2;
    }

    /// <summary>Tlacitko "Vyzkouset". Dve tlacitka stoji uprostred jako jedna skupina.</summary>
    public Rectangle StartButtonRect(int width)
    {
        int buttonWidth = 300;
        int height = 58;
        int left = (width - ButtonsWidth()) / 2 + StudyButtonWidth() + ButtonsGap();
        return new Rectangle(left, Height - 88, buttonWidth, height);
    }

    /// <summary>Tlacitko "Ucit se" - krok za krokem bez testu.</summary>
    public Rectangle StudyButtonRect(int width)
    {
        int height = 58;
        int left = (width - ButtonsWidth()) / 2;
        return new Rectangle(left, Height - 88, StudyButtonWidth(), height);
    }

    private static int StudyButtonWidth()
    {
        return 240;
    }

    private static int ButtonsGap()
    {
        return 18;
    }

    private static int ButtonsWidth()
    {
        return StudyButtonWidth() + ButtonsGap() + 300;
    }

    /// <summary>Volby poctu otazek (5, 10 nebo 15) v jednom pruhu pod kartickami.</summary>
    public Rectangle[] CountButtonRects(int width)
    {
        int w = 84;
        int h = 40;
        int gap = 10;
        int total = CountChoices().Length * w + (CountChoices().Length - 1) * gap;
        // Tlacitka stoji v pruhu hned za popiskem, ktery zacina na levem okraji mrizky.
        int labelRoom = 250;
        int left = (width - ContentWidth()) / 2 + labelRoom;
        int top = Height - 88 - h - 34;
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

    private int TotalOfCounts()
    {
        Rectangle[] counts = CountButtonRects(Width);
        return counts[counts.Length - 1].Right - counts[0].Left;
    }

    // ---- ovladani -------------------------------------------------------

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool hover = StartButtonRect(Width).Contains(e.Location);
        if (hover != _startHover)
        {
            _startHover = hover;
            _animTimer.Start();
        }
        bool studyHover = StudyButtonRect(Width).Contains(e.Location);
        if (studyHover != _studyHover)
        {
            _studyHover = studyHover;
            _animTimer.Start();
        }
        if (_pad != null)
        {
            bool padRedraw = _pad.MouseMove(PadRect(), e.Location, e.Button == MouseButtons.Left);
            if (padRedraw)
            {
                Invalidate(PadRect());
            }
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (_pad == null || e.Button != MouseButtons.Left) return;
        if (_pad.MouseDown(PadRect(), e.Location))
        {
            // Klik na sipku zvetseni otevre samostatne okno jen na kresleni.
            if (_pad.TakeExpandRequest())
            {
                OpenDrawWindow();
                return;
            }
            Invalidate(PadRect());
        }
    }

    /// <summary>Otevre samostatne okno jen na kresleni (sdili stejnou plochu).</summary>
    private void OpenDrawWindow()
    {
        var window = new DrawWindow(_pad, _topic.Top, _topic.Bottom, this);
        window.Show();
        window.Activate();
    }

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        if (_pad != null && _pad.Contains(PadRect(), p)) return true;
        // Ve zvetsene plose nic jineho klikat nelze.
        if (PadExpanded) return false;
        if (StartButtonRect(Width).Contains(p)) return true;
        if (StudyButtonRect(Width).Contains(p)) return true;
        Rectangle[] counts = CountButtonRects(Width);
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i].Contains(p)) return true;
        }
        return false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && BackShown && BackRect.Contains(e.Location))
        {
            // Tlacitko Zpet vyridi zakladni obrazovka a tato obrazovka uz je pryc,
            // takze zbytek kliknuti zpracovavat nesmime (kontrola by byla zavrena).
            base.OnMouseUp(e);
            return;
        }
        base.OnMouseUp(e);

        // Konec tahu na plose na kresleni - nic dalsiho se nedela.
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
        // Klik do plochy na kresleni otevira test jen tehdy, kdyz to neni kresleni.
        if (_pad != null && _pad.Contains(PadRect(), e.Location)) return;
        // Ve zvetsene plose se nic jineho nedela.
        if (PadExpanded) return;

        Rectangle[] counts = CountButtonRects(Width);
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

        if (StudyButtonRect(Width).Contains(e.Location) && Host != null)
        {
            // Ucit se je pro kazdy okruh stejne: krok za krokem se sipkami.
            Host.Push(new StepStudyScreen(_topic));
            return;
        }

        if (StartButtonRect(Width).Contains(e.Location) && Host != null)
        {
            Host.Push(new LessonQuizScreen(_topic));
        }
    }

    // ---- kresleni -------------------------------------------------------

    protected override void OnPaintContent(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        if (PadExpanded && _pad != null)
        {
            // Zvetsena plocha zakryje zbytek obrazovky, takze je jen plocha a Zpet.
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
            return;
        }
        PaintRuleCards(g);
        if (_pad != null)
        {
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
        }
        PaintTip(g);
        PaintCountChoices(g);
        PaintActionButton(g, StudyButtonRect(Width), "U\u010Dit se", false, Ease.Out(_studyGlow));
        PaintActionButton(g, StartButtonRect(Width), "Vyzkou\u0161et", true, Ease.Out(_startGlow));
    }

    private void PaintRuleCards(Graphics g)
    {
        Rectangle[] cards = RuleCardRects();
        for (int i = 0; i < cards.Length; i++)
        {
            Rectangle card = cards[i];
            PaintCard(g, card, 18f, AppColors.Card, AppColors.CardBorder, 20);

            // Barevny prouzek nahore jako jemny akcent.
            var stripe = new Rectangle(card.X + 16, card.Y + 14, 26, 4);
            using (var brush = new SolidBrush(TopicColors.Bottom((i + 2) % 6)))
            using (var path = StartForm.RoundedRect(stripe, 2f))
            {
                g.FillPath(brush, path);
            }

            float titleSize = cards.Length > 6 ? 14f : 15f;
            float bodySize = cards.Length > 8 ? 12.5f : 13.5f;
            // Do uzke karty (vedle plochy na kresleni) se text vejde jen mensim pismem.
            if (card.Width < 300)
            {
                titleSize = 14f;
                bodySize = 12.5f;
            }
            using (var titleFont = Fonts.FontAt(titleSize, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(AppColors.Title))
            using (var bodyFont = Fonts.FontAt(bodySize, FontStyle.Regular))
            using (var bodyBrush = new SolidBrush(AppColors.Body))
            {
                string title = TileGridScreen.WrapTextSafe(g, _topic.RuleTitles[i], titleFont, card.Width - 32);
                string[] titleLines = title.Split('\n');
                float titleLineHeight = titleFont.GetHeight(g);
                float titleHeight = titleLineHeight * titleLines.Length;

                string bodyText = TileGridScreen.WrapTextSafe(g, _topic.Rules[i], bodyFont, card.Width - 32);
                string[] bodyLines = bodyText.Split('\n');
                float bodyLineHeight = bodyFont.GetHeight(g);

                // Text se vejde, kdyz se pocita s malou rezervou pod poslednim radkem.
                float contentHeight = titleHeight + 8f + bodyLineHeight * bodyLines.Length;
                // Cely textovy blok se vycentruje v karte, takze kraci i dlouhe karty
                // vypadaji vyplnene stejne a nahore zustava misto pro barevny prouzek.
                float areaTop = card.Y + 30;
                float areaBottom = card.Bottom - 16;
                float startY = areaTop + Math.Max(0f, (areaBottom - areaTop - contentHeight) / 2f);

                g.DrawString(title, titleFont, titleBrush,
                    new RectangleF(card.X + 16, startY, card.Width - 32, titleHeight + 4f));
                g.DrawString(bodyText, bodyFont, bodyBrush,
                    new RectangleF(card.X + 16, startY + titleHeight + 8f, card.Width - 32, bodyLineHeight * bodyLines.Length + 4f));
            }
        }
    }

    private void PaintTip(Graphics g)
    {
        Rectangle[] counts = CountButtonRects(Width);
        var tip = new Rectangle((Width - ContentWidth()) / 2, counts[0].Top - 70, ContentWidth(), 42);
        using (var fill = new SolidBrush(AppColors.AccentSoft))
        using (var path = StartForm.RoundedRect(tip, 12f))
        {
            g.FillPath(fill, path);
        }
        using (var badge = new SolidBrush(Theme.Tune(_topic.Bottom)))
        {
            g.FillEllipse(badge, new Rectangle(tip.X + 16, tip.Y + (tip.Height - 20) / 2, 20, 20));
        }
        using (var markFont = Fonts.FontAt(13f, FontStyle.Bold))
        using (var markBrush = new SolidBrush(Color.White))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString("!", markFont, markBrush, new RectangleF(tip.X + 16, tip.Y + (tip.Height - 20) / 2, 20, 20), format);
        }
        using (var tipFont = Fonts.FontAt(13.5f, FontStyle.Regular))
        using (var tipBrush = new SolidBrush(AppColors.Body))
        using (var textFormat = new StringFormat())
        {
            textFormat.Alignment = StringAlignment.Near;
            textFormat.LineAlignment = StringAlignment.Center;
            textFormat.Trimming = StringTrimming.EllipsisCharacter;
            string text = TileGridScreen.WrapText(g, _topic.Tip, tipFont, tip.Width - 72);
            string single = text.Replace("\n", " ");
            g.DrawString(single, tipFont, tipBrush, new RectangleF(tip.X + 48, tip.Y, tip.Width - 72, tip.Height), textFormat);
        }
    }

    private void PaintCountChoices(Graphics g)
    {
        Rectangle[] counts = CountButtonRects(Width);
        int[] values = CountChoices();
        using (var labelFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var labelBrush = new SolidBrush(AppColors.Subtitle))
        using (var numFont = Fonts.FontAt(15f, FontStyle.Bold))
        {
            string label = "Po\u010Det ot\u00E1zek v testu";
            float labelWidth = g.MeasureString(label, labelFont).Width;
            float labelY = counts[0].Top + (counts[0].Height - labelFont.GetHeight(g)) / 2f;

            // Pruh s volbou poctu otazek je srovnany s levym okrajem mrizky karticek.
            int gridLeft = (Width - ContentWidth()) / 2;
            int labelRoom = (int)labelWidth + 26 + 12;
            int trackWidth = labelRoom + TotalOfCounts() + 20;
            var track = new Rectangle(gridLeft, counts[0].Top - 7, trackWidth, counts[0].Height + 14);
            float labelX = gridLeft + 24f;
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
                            using (var fill = new LinearGradientBrush(counts[i], _topic.Top, _topic.Bottom, LinearGradientMode.Vertical))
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
}

/// <summary>
/// Test k libovolnemu okruhu. Kazde spusteni vybere jinou sadu otazek a jin\u00E9
/// poradi odpovedi. Za spravnou odpoved se jde dal, za spatnou se ukaze
/// vysvetleni. Na konci je vysledek s hvezdickami, konfetami a prehledem otazek.
/// </summary>
public class LessonQuizScreen : AppScreen
{
    private readonly LessonTopic _topic;
    private readonly QuizQuestion[] _questions;
    private readonly int[] _answers;
    private readonly float[] _answerHover;
    private int _index;
    private bool _answered;
    private bool _finished;
    private float _intro;
    private float _rewardOpacity;
    private float _feedbackIntro;
    private string _rewardText;
    private string _rewardTextKey;
    private Rectangle _feedbackRect;
    private float _feedbackButtonHover;
    private Rectangle _rewardRect;
    private ConfettiBurst _confetti;
    private bool _confettiStarted;
    private readonly DrawingPad _pad;
    private Point _mouse;
    private readonly Timer _timer;

    public LessonQuizScreen(LessonTopic topic)
    {
        _topic = topic;
        _pad = topic.HasPad ? new DrawingPad() : null;
        int count = StartForm.ChosenQuestionCount > 0 ? StartForm.ChosenQuestionCount : 15;
        _questions = PickQuestions(count);
        _answers = new int[_questions.Length];
        _answerHover = new float[8];
        for (int i = 0; i < _answers.Length; i++)
        {
            _answers[i] = -1;
        }
        RewardSystem.ResetStreak();
        _timer = new Timer();
        _timer.Interval = 16;
        _timer.Tick += delegate { Tick(); };
    }

    /// <summary>Vybere nahodne zadanou sadu otazek z banky okruhu.</summary>
    private QuizQuestion[] PickQuestions(int count)
    {
        QuizQuestion[] bank = _topic.Bank;
        var pool = new List<int>();
        for (int i = 0; i < bank.Length; i++)
        {
            pool.Add(i);
        }

        var random = RewardSystem.Random;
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

    /// <summary>Zamicha nabidku odpovedi, aby spravna odpoved nebyla vzdy na stejnem miste.</summary>
    public static QuizQuestion ShuffleOptions(QuizQuestion q, Random random)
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

    public LessonTopic Topic { get { return _topic; } }
    public QuizQuestion[] Questions { get { return _questions; } }
    public int Index { get { return _index; } }
    public bool IsAnswered { get { return _answers[_index] >= 0; } }
    public bool IsFinished { get { return _finished; } }
    public string RewardText { get { return _rewardText; } }

    protected override string HeaderTitle
    {
        get { return _topic.Title + " \u2013 test"; }
    }

    protected override string HeaderSubtitle
    {
        get
        {
            if (_finished)
            {
                return "Hotovo \u2013 pod\u00EDvej se na sv\u016Fj v\u00FDsledek";
            }
            return "Ot\u00E1zka " + (_index + 1) + " z " + _questions.Length;
        }
    }

    protected override void OnShownInWindow()
    {
        _timer.Start();
    }

    /// <summary>
    /// Zastavi animace (pouziva se pri snimkovani obrazovek). Test se pak
    /// neprekresluje sam a da se vykreslit jednim snimkem.
    /// </summary>
    public void StopAnimations()
    {
        _timer.Stop();
        _intro = 1f;
        _feedbackIntro = 1f;
    }

    protected override void OnLeavingScreen()
    {
        _timer.Stop();
        _timer.Dispose();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
    }

    private void Tick()
    {
        bool animating = false;
        if (_intro < 1f)
        {
            _intro = Math.Min(1f, _intro + 0.06f);
            animating = true;
        }
        if (_feedbackIntro < 1f)
        {
            _feedbackIntro = Math.Min(1f, _feedbackIntro + 0.12f);
            animating = true;
        }
        if (_rewardOpacity > 0f)
        {
            _rewardOpacity = Math.Max(0f, _rewardOpacity - 0.018f);
            animating = true;
        }
        // Hover odpovedi se plynule rozsvici i zhasne - zadny skok.
        for (int i = 0; i < _answerHover.Length; i++)
        {
            float target = (!_finished && i < _questions[_index].Options.Length && AnswerRect(i).Contains(_mouse)) ? 1f : 0f;
            if (Math.Abs(_answerHover[i] - target) >= 0.01f)
            {
                _answerHover[i] = Ease.Approach(_answerHover[i], target, 0.16f);
                animating = true;
            }
            else if (_answerHover[i] != target)
            {
                _answerHover[i] = target;
            }
        }
        if (_confetti != null && _confetti.IsActive())
        {
            _confetti.Step(Height);
            animating = true;
        }
        // Tlacitko "Dalsi otazka" se take plynule rozsvici.
        float buttonTarget = _answered && !_finished && FeedbackButtonRect().Contains(_mouse) ? 1f : 0f;
        if (Math.Abs(_feedbackButtonHover - buttonTarget) >= 0.01f)
        {
            _feedbackButtonHover = Ease.Approach(_feedbackButtonHover, buttonTarget, 0.16f);
            animating = true;
        }
        else if (_feedbackButtonHover != buttonTarget)
        {
            _feedbackButtonHover = buttonTarget;
        }
        int glowBefore = (int)(BackGlow * 100f);
        AnimateBaseHover();
        if ((int)(BackGlow * 100f) != glowBefore) animating = true;

        // Kdyz se nic nehybe, casovac prestane kreslit, aby nic nebezelo naprazdno.
        if (!animating)
        {
            _timer.Stop();
        }
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    // ---- rozvrzeni -------------------------------------------------------

    /// <summary>Karta se zadanim otazky - prisposobi se delce otazky a sirce okna.</summary>
    public Rectangle QuestionCardRect()
    {
        int width = Math.Min(Width - 140, 860);
        int height;
        using (var g = CreateGraphics())
        using (var font = Fonts.FontAt(21f, FontStyle.Bold))
        {
            string wrapped = TileGridScreen.WrapText(g, _questions[_index].Prompt, font, width - 72);
            float lineHeight = font.GetHeight(g);
            int lines = wrapped.Split('\n').Length;
            height = Math.Max(118, 64 + (int)(lineHeight * lines) + 20);
        }

        // Otazka, odpovedi i napoveda se pocitaji jako jeden celek a ten se
        // vycentruje mezi hlavickou a pruhem postupu, takze stranka neni
        // naho\u0159e plna a dole prazdna.
        int count = _questions[_index].Options.Length;
        int gap = 14;
        int padRoom = _pad != null ? PadHeight() + 16 : 0;
        int answerHeight = Math.Max(46, Math.Min(64, (Height - ContentTop - 170 - padRoom - height - gap * (count - 1)) / Math.Max(count, 1)));
        int blockHeight = height + 22 + count * answerHeight + (count - 1) * gap + 22 + HintHeight() + padRoom;
        int freeTop = ContentTop + 4;
        int freeBottom = Height - 64;
        int top = freeTop + Math.Max(0, (freeBottom - freeTop - blockHeight) / 2);
        return new Rectangle((Width - width) / 2, top, width, height);
    }

    /// <summary>Vyska napovedy pod odpovedmi (stejna jako pri vysvetleni).</summary>
    private int HintHeight()
    {
        return Math.Min(100, Math.Max(64, Height / 7));
    }

    /// <summary>Vyska plochy na kresleni v testu.</summary>
    private int PadHeight()
    {
        // Hlavicka plochy je 92-108 px, proto plocha nikdy neni nizsi nez 150 px.
        return Math.Min(220, Math.Max(150, Height / 6));
    }

    /// <summary>Misto na kresleni pod napovedou nebo vysvetlenim, nebo pres celou obrazovku.</summary>
    public Rectangle PadRect()
    {
        if (_pad != null && _pad.Expanded)
        {
            // Zvetsena plocha zakryje otazku i odpovedi.
            int margin = 24;
            return new Rectangle(margin, ContentTop - 60, Width - margin * 2, Height - (ContentTop - 60) - margin);
        }
        Rectangle card = QuestionCardRect();
        Rectangle last = AnswerRect(_questions[_index].Options.Length - 1);
        int panelBottom = last.Bottom + 22;
        if (_answered)
        {
            // Panel vysvetleni se pocita nezavisle na kresleni, aby plocha nikdy neprekryla
            // vysvetleni ani tlacitko pro pokracovani.
            panelBottom = FeedbackPanelRect(_answers[_index] == _questions[_index].Correct).Bottom + 12;
        }
        else
        {
            panelBottom += Math.Min(HintHeight(), Height - 70 - panelBottom);
        }
        int height = PadHeight();
        // Plocha nikdy nesmi pres pruh postupu a musi zustat cela na obrazovce.
        // Mezi plochou a pruhem postupu je jeste rezerva, aby pocitadlo nebylo natlacene.
        int bottomLimit = Height - 92;
        int top = panelBottom + 14;
        if (top + height > bottomLimit)
        {
            // Kdyz je malo mista, plocha se zmensi a posune nahoru tesne pod panel.
            height = Math.Max(90, bottomLimit - top);
            if (top + height > bottomLimit)
            {
                top = Math.Max(panelBottom + 8, bottomLimit - Math.Max(90, PadHeight()));
            }
        }
        return new Rectangle(card.X, top, card.Width, height);
    }

    /// <summary>Obdelnik nabizene odpovedi.</summary>
    public Rectangle AnswerRect(int index)
    {
        Rectangle card = QuestionCardRect();
        int count = _questions[_index].Options.Length;
        int gap = 14;
        int top = card.Bottom + 22;
        int height = Math.Max(46, Math.Min(64, (Height - ContentTop - 170 - card.Height - gap * (count - 1)) / Math.Max(count, 1)));
        return new Rectangle(card.X, top + index * (height + gap), card.Width, height);
    }

    /// <summary>Tlacitko na vysledku "Zpet na ucivo".</summary>
    public Rectangle RetryRect()
    {
        return new Rectangle(Width / 2 - 120, Height - 86, 240, 52);
    }

    /// <summary>Poloha karty s povzbuzenim.</summary>
    public Rectangle RewardRect()
    {
        int width = Math.Min(Width - 140, 560);
        int height = 64;
        return new Rectangle((Width - width) / 2, ContentTop + 10, width, height);
    }

    // ---- ovladani -------------------------------------------------------

    protected override bool IsHot(Point p)
    {
        if (base.IsHot(p)) return true;
        if (_pad != null && _pad.Contains(PadRect(), p)) return true;
        // Ve zvetsene plose nic jineho klikat nelze.
        if (_pad != null && _pad.Expanded) return false;
        if (_finished)
        {
            return RetryRect().Contains(p);
        }
        for (int i = 0; i < _questions[_index].Options.Length; i++)
        {
            if (AnswerRect(i).Contains(p)) return true;
        }
        // Tlacitko "Dalsi otazka" je klikatelne.
        if (_answered && FeedbackButtonRect().Contains(p)) return true;
        return false;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        _mouse = e.Location;
        // Pri prejeti mysi se odpovedi plynule rozsviti - casovac se znovu spusti.
        if (_pad == null || !_pad.Expanded)
        {
            _timer.Start();
        }
        if (_pad != null)
        {
            bool padRedraw = _pad.MouseMove(PadRect(), e.Location, e.Button == MouseButtons.Left);
            if (padRedraw)
            {
                Invalidate(PadRect());
            }
        }
    }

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

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && BackShown && BackRect.Contains(e.Location))
        {
            // Tlacitko Zpet vyridi zakladni obrazovka a tato obrazovka uz je pryc,
            // takze zbytek kliknuti zpracovavat nesmime (kontrola by byla zavrena).
            base.OnMouseUp(e);
            return;
        }
        base.OnMouseUp(e);

        // Konec tahu na plose na kresleni - nic dalsiho se nedela.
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
        // Klik do plochy na kresleni neposouva test dal.
        if (_pad != null && _pad.Contains(PadRect(), e.Location)) return;
        // Ve zvetsene plose se test nikam neposouva.
        if (_pad != null && _pad.Expanded) return;

        if (_finished)
        {
            if (RetryRect().Contains(e.Location))
            {
                StartForm.ChosenQuestionCount = _questions.Length;
                if (Host != null)
                {
                    Host.SwapExternal(new LessonInfoScreen(_topic));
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
                    bool correct = i == _questions[_index].Correct;
                    string reward = RewardSystem.Record(correct);
                    if (reward != null)
                    {
                        _rewardText = reward;
                        _rewardTextKey = reward;
                        _rewardOpacity = 1f;
                    }
                    else
                    {
                        _rewardText = null;
                    }
                    _feedbackIntro = 0f;
                    Invalidate(true);
                    return;
                }
            }
        }
        else if (FeedbackButtonRect().Contains(e.Location))
        {
            // Na dalsi otazku se jde jen tlacitkem, ne klikem kamkoliv.
            NextQuestion();
        }
    }

    private void NextQuestion()
    {
        _answered = false;
        _feedbackIntro = 0f;
        // Nova otazka zacina s prazdnou plochou na kresleni.
        if (_pad != null)
        {
            _pad.Clear();
        }
        if (_index >= _questions.Length - 1)
        {
            _finished = true;
            RewardSystem.FinishTest();
            _confetti = new ConfettiBurst();
            _confettiStarted = false;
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

    /// <summary>Spusti konfety (pro snimky bez casovace).</summary>
    public void LaunchConfettiNow()
    {
        _confetti = new ConfettiBurst();
        _confetti.Launch(Width, Height, RewardSystem.ConfettiPieces(Accuracy()));
        for (int i = 0; i < 40; i++)
        {
            _confetti.Step(Height);
        }
        _confettiStarted = true;
    }

    protected override void OnPaintContent(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        if (_pad != null && _pad.Expanded)
        {
            // Zvetsena plocha zakryje otazku, odpovedi i vysledek - jen se kresli.
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
        }
        else if (_finished)
        {
            if (!_confettiStarted && _confetti != null)
            {
                _confetti.Launch(Width, Height, RewardSystem.ConfettiPieces(Accuracy()));
                _confettiStarted = true;
            }
            PaintResult(g);
        }
        else
        {
            PaintQuestion(g);
            PaintProgress(g);
            PaintReward(g);
        }

        if (_confetti != null)
        {
            _confetti.Paint(g);
        }
    }

    // ---- karty s povzbuzenim --------------------------------------------

    private void PaintReward(Graphics g)
    {
        if (_rewardText == null || _rewardOpacity <= 0.01f) return;
        Rectangle rect = RewardRect();
        _rewardRect = rect;
        int alpha = (int)(_rewardOpacity * 255);

        using (var path = StartForm.RoundedRect(rect, rect.Height / 2f))
        using (var fill = new LinearGradientBrush(rect,
            Color.FromArgb(alpha, 255, 222, 120), Color.FromArgb(alpha, 255, 184, 70), LinearGradientMode.Vertical))
        using (var edge = new Pen(Color.FromArgb(alpha, 240, 158, 24), 1.4f))
        {
            g.FillPath(fill, path);
            g.DrawPath(edge, path);
        }

        var badge = new Rectangle(rect.X + 14, rect.Y + (rect.Height - 34) / 2, 34, 34);
        using (var brush = new SolidBrush(Color.FromArgb(alpha, Color.White)))
        {
            g.FillEllipse(brush, badge);
        }
        using (var starFont = Fonts.FontAt(16f, FontStyle.Bold))
        using (var starBrush = new SolidBrush(Color.FromArgb(alpha, 232, 142, 10)))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString("\u2605", starFont, starBrush, badge, format);
        }
        using (var font = Fonts.FontAt(16f, FontStyle.Bold))
        using (var brush = new SolidBrush(Color.FromArgb(alpha, 120, 72, 10)))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.DrawString(_rewardText, font, brush, new RectangleF(rect.X + 56, rect.Y, rect.Width - 70, rect.Height), format);
        }
    }

    // ---- test ----------------------------------------------------------

    private void PaintProgress(Graphics g)
    {
        int width = AnswerRect(0).Width;
        var bar = new Rectangle((Width - width) / 2, Height - 54, width, 8);
        PaintProgressBar(g, bar, _questions.Length, _index, _answers, _topic.Top, _topic.Bottom);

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
        using (var tagBrush = new SolidBrush(Theme.Tune(_topic.Bottom)))
        using (var promptFont = Fonts.FontAt(21f, FontStyle.Bold))
        using (var promptBrush = new SolidBrush(AppColors.Title))
        {
            g.DrawString(_topic.Title, tagFont, tagBrush, new PointF(x, anim.Y + 20f));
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

        // Misto na kresleni - pri kazde otazce nove a prazdne.
        if (_pad != null)
        {
            _pad.Paint(g, PadRect(), _topic.Top, _topic.Bottom);
        }
    }

    private void PaintHint(Graphics g)
    {
        Rectangle card = QuestionCardRect();
        Rectangle last = AnswerRect(_questions[_index].Options.Length - 1);
        int top = last.Bottom + 22;
        int height = Math.Min(HintHeight(), Height - 70 - top);
        if (height < 48) return;
        var rect = new Rectangle(card.X, top, card.Width, height);

        PaintCard(g, rect, 18f, AppColors.AccentSoft, Theme.Mix(AppColors.AccentSoft, Theme.Outline, 0.5f), 10);

        var icon = new Rectangle(rect.X + 22, rect.Y + 12, 28, 28);
        PaintBadge(g, icon, _topic.Bottom, "?", Color.White, 15f);

        using (var headFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var headBrush = new SolidBrush(AppColors.Title))
        using (var textFont = Fonts.FontAt(13f, FontStyle.Regular))
        using (var textBrush = new SolidBrush(AppColors.Body))
        {
            int x = icon.Right + 16;
            int width = rect.Right - x - 24;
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
    }

    private void PaintAnswer(Graphics g, int index, QuizQuestion q)
    {
        Rectangle rect = AnswerRect(index);
        bool chosen = _answers[_index] == index;
        bool correct = q.Correct == index;
        bool reveal = _answered;
        float h = reveal ? 0f : Ease.Out(_answerHover[index]);

        Color fill;
        Color border;
        Color text;
        if (reveal && correct)
        {
            fill = AppColors.CorrectSoft;
            border = AppColors.Correct;
            text = AppColors.Correct;
        }
        else if (reveal && chosen)
        {
            fill = AppColors.WrongSoft;
            border = AppColors.Wrong;
            text = AppColors.Wrong;
        }
        else
        {
            // Hover plynule micha bile (v tmavem rezimu tmave) a jemnou modrou - zadny skok barev.
            fill = Ease.Mix(Theme.ButtonFill, Theme.ButtonFillHover, h);
            border = Ease.Mix(Theme.ButtonBorder, Theme.ButtonBorderHover, h);
            text = AppColors.Title;
        }

        PaintCard(g, rect, 16f, fill, border, 16 + (int)(h * 8f));

        // Pri hoveru se objevi barevny prouzek vlevo - plynule, se sirkou podle hoveru.
        if (h > 0.02f)
        {
            int stripeWidth = Math.Max(1, (int)(4f * h));
            var stripe = new Rectangle(rect.X + 1, rect.Y + 10, stripeWidth, rect.Height - 20);
            using (var path = StartForm.RoundedRect(stripe, 2f))
            using (var brush = new SolidBrush(Theme.Tune(_topic.Top)))
            {
                g.FillPath(brush, path);
            }
        }

        var letter = new Rectangle(rect.X + 16, rect.Y + (rect.Height - 34) / 2, 34, 34);
        using (var letterFill = new SolidBrush(reveal && correct ? AppColors.Correct : (reveal && chosen ? AppColors.Wrong : AppColors.AccentSoft)))
        using (var letterText = new SolidBrush(reveal && (correct || chosen) ? Color.White : Theme.Tune(_topic.Bottom)))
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
        Rectangle rect = FeedbackPanelRect(ok);
        _feedbackRect = rect;

        PaintCard(g, rect, 18f, ok ? AppColors.CorrectSoft : AppColors.WrongSoft,
            ok ? Color.FromArgb(160, AppColors.Correct) : Color.FromArgb(160, AppColors.Wrong), 10);

        // Ikona je zarovnana s textem odpovedi (kolecko pismena je v odpovedich
        // od leveho okraje 16 px, text potom zacina na 66 px).
        var icon = new Rectangle(rect.X + 22, rect.Y + 16, 32, 32);
        PaintBadge(g, icon, ok ? AppColors.Correct : AppColors.Wrong, ok ? "\u2713" : "\u2717", Color.White, 15f);

        int x = icon.Right + 16;
        int textWidthFinal = rect.Right - x - 24;
        using (var headFont = Fonts.FontAt(16f, FontStyle.Bold))
        using (var headBrush = new SolidBrush(ok ? AppColors.Correct : AppColors.Wrong))
        using (var bodyFont = Fonts.FontAt(14f, FontStyle.Regular))
        using (var bodyBrush = new SolidBrush(AppColors.Body))
        {
            string title = ok
                ? "Spr\u00E1vn\u011B! \u2605"
                : "Je\u0161t\u011B ne. Nic se ned\u011Bje \u2013 tady je d\u016Fvod:";
            g.DrawString(title, headFont, headBrush, new PointF(x, rect.Y + 18f));

            // Kdyz je odpoved spatne, rekni, co bylo vybrano a co je spravne.
            int bodyTop = 48;
            if (!ok)
            {
                int chosen = _answers[_index];
                if (chosen >= 0 && chosen < q.Options.Length)
                {
                    using (var chosenFont = Fonts.FontAt(13.5f, FontStyle.Regular))
                    using (var chosenBrush = new SolidBrush(AppColors.Wrong))
                    {
                        string chosenText = "Tv\u00E1 odpov\u011B\u010F: " + q.Options[chosen];
                        g.DrawString(chosenText, chosenFont, chosenBrush,
                            new RectangleF(x, rect.Y + bodyTop, textWidthFinal, 22f));
                    }
                    bodyTop += 24;
                }
            }

            // Kratke "Proc:" uvozi vysvetleni, aby bylo jasne, ze jde o duvod, ne jen odpoved.
            using (var whyFont = Fonts.FontAt(13.5f, FontStyle.Bold))
            using (var whyBrush = new SolidBrush(AppColors.Body))
            {
                g.DrawString("Pro\u010D:", whyFont, whyBrush, new PointF(x, rect.Y + bodyTop));
            }
            bodyTop += 22;

            string text = TileGridScreen.WrapText(g, q.Explain, bodyFont, textWidthFinal);
            float lineHeight = bodyFont.GetHeight(g);
            int lines = text.Split('\n').Length;
            g.DrawString(text, bodyFont, bodyBrush,
                new RectangleF(x, rect.Y + bodyTop, textWidthFinal, lineHeight * lines + 4f));

            float correctY = rect.Y + bodyTop + lineHeight * lines + 14f;
            string correct = "Spr\u00E1vn\u011B: " + q.Options[q.Correct];
            using (var correctFont = Fonts.FontAt(14f, FontStyle.Bold))
            using (var correctBrush = new SolidBrush(AppColors.Correct))
            {
                g.DrawString(correct, correctFont, correctBrush,
                    new RectangleF(x, correctY, textWidthFinal, 24f));
            }
        }

        // Tlacitko pro pokracovani - misto "klikni kamkoliv" je to jasne tlacitko.
        Rectangle next = FeedbackButtonRect();
        string buttonText = _index >= _questions.Length - 1 ? "Zobrazit v\u00FDsledek" : "Dal\u0161\u00ED ot\u00E1zka  \u203A";
        float buttonHover = _feedbackButtonHover;
        PaintActionButton(g, next, buttonText, true, buttonHover);
    }

    /// <summary>Tlacitko "Dalsi otazka" (nebo "Zobrazit vysledek") pod vysvetlenim.</summary>
    public Rectangle FeedbackButtonRect()
    {
        Rectangle panel = FeedbackPanelRect(_answers[_index] == _questions[_index].Correct);
        if (panel.Height <= 0) return Rectangle.Empty;
        int width = Math.Min(260, panel.Width - 48);
        int height = 46;
        // Tlacitko drzi slusny odstup od kraju panelu, aby jeho stin nevytekl ven.
        return new Rectangle(panel.Right - width - 28, panel.Bottom - height - 24, width, height);
    }

    /// <summary>
    /// Obdelnik panelu s vysvetlenim. Pocita se nezavisle na kresleni, aby tlacitko
    /// slo kliknout i tehdy, kdyz obrazovka jeste nebyla vykreslena.
    /// </summary>
    public Rectangle FeedbackPanelRect(bool ok)
    {
        QuizQuestion q = _questions[_index];
        Rectangle card = QuestionCardRect();
        Rectangle lastAnswer = AnswerRect(q.Options.Length - 1);
        int top = lastAnswer.Bottom + 22;
        int width = card.Width;

        float slide = (1f - _feedbackIntro) * 10f;
        int panelHeight;
        using (var g = CreateGraphics())
        using (var bodyFont = Fonts.FontAt(14f, FontStyle.Regular))
        {
            int textWidth = width - 80;
            string wrapped = TileGridScreen.WrapText(g, q.Explain, bodyFont, textWidth);
            float lineHeight = bodyFont.GetHeight(g);
            int lines = wrapped.Split('\n').Length;
            // Panel pocita s radkem navic (volba u spatne odpovedi), s "Proc:" a mistem pro tlacitko.
            int extraLine = (ok ? 0 : 24) + 22;
            panelHeight = 52 + extraLine + (int)(lineHeight * lines) + (int)lineHeight + 90;
        }
        panelHeight = Math.Max(100, Math.Min(panelHeight, Math.Max(100, Height - 70 - top)));
        return new Rectangle(card.X, top + (int)slide, width, panelHeight);
    }

    // ---- vysledek ------------------------------------------------------

    private void PaintResult(Graphics g)
    {
        int correct = CorrectCount();
        float accuracy = Accuracy();
        int stars = RewardSystem.Stars(accuracy);

        int width = Math.Min(Width - 160, 720);
        int height = Height - ContentTop - 108;
        var card = new Rectangle((Width - width) / 2, ContentTop + 8, width, height);
        PaintCard(g, card, 26f, AppColors.Card, AppColors.CardBorder, 30);

        // Hvezdicky jsou vycentrovane nad krouzkem a textem (leva cast karty).
        int columnWidth = card.Width;
        var starsRect = new RectangleF(card.X + columnWidth / 2f - 96, card.Y + 22, 192, 44);
        StarPainter.Paint(g, starsRect, stars, 3);

        // Krouzek s procenty.
        var ring = new Rectangle(card.X + 40, card.Y + 74, 148, 148);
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
            using (var arc = new Pen(ringColor, 13f))
            {
                arc.StartCap = LineCap.Round;
                arc.EndCap = LineCap.Round;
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
            string message = RewardSystem.ResultMessage(accuracy);
            string wrapped = TileGridScreen.WrapText(g, message, textFont, textWidth);
            g.DrawString(wrapped, textFont, textBrush, new RectangleF(textX, ring.Y + 56, textWidth, 90f));

            // Skore a nejlepsi serie - na stejne zarovnane ose jako text vys vys.
            using (var scoreFont = Fonts.FontAt(13f, FontStyle.Bold))
            using (var scoreBrush = new SolidBrush(Theme.Tune(_topic.Bottom)))
            {
                string score = "Body celkem: " + RewardSystem.TotalPoints;
                string best = "Nejdel\u0161\u00ED \u0159ada: " + RewardSystem.BestStreak;
                g.DrawString(score, scoreFont, scoreBrush, new RectangleF(textX, ring.Y + 126, textWidth, 22f));
                g.DrawString(best, scoreFont, scoreBrush, new RectangleF(textX, ring.Y + 152, textWidth, 22f));
            }
        }

        // Pas s pomerem spravnych a spatnych odpovedi.
        int bandY = ring.Bottom + 30;
        int bandWidth = card.Width - 80;
        var band = new Rectangle(card.X + 40, bandY, bandWidth, 14);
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

        PaintReview(g, card, bandY + 34);
        PaintRetry(g);
    }

    private void PaintReview(Graphics g, Rectangle card, int top)
    {
        var panel = new Rectangle(card.X + 22, top, card.Width - 44, Math.Max(60, card.Bottom - top - 26));
        PaintCard(g, panel, 18f, Theme.Panel, Theme.CardBorder, 10);

        int x = panel.X + 20;
        int headerY = panel.Y + 14;
        using (var labelFont = Fonts.FontAt(14f, FontStyle.Bold))
        using (var labelBrush = new SolidBrush(AppColors.Title))
        {
            g.DrawString("P\u0159ehled ot\u00E1zek", labelFont, labelBrush, new PointF(x, headerY));
        }

        int listTop = headerY + 28;
        int available = panel.Bottom - listTop - 12;
        int rows = _questions.Length;
        int rowHeight = Math.Max(14, Math.Min(26, available / Math.Max(rows, 1)));

        using (var numFont = Fonts.FontAt(12f, FontStyle.Regular))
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
                    new RectangleF(x, y, 24f, rowHeight), format);
                g.DrawString(ok ? "\u2713" : "\u2717", numFont, ok ? okBrush : badBrush,
                    new RectangleF(x + 24f, y, 18f, rowHeight), format);
                string prompt = _questions[i].Prompt.Replace("\n", " ");
                if (prompt.Length > 62)
                {
                    prompt = prompt.Substring(0, 61) + "\u2026";
                }
                g.DrawString(prompt, numFont, textBrush,
                    new RectangleF(x + 46f, y, panel.Width - 68f, rowHeight), format);
            }
        }
    }

    private void PaintRetry(Graphics g)
    {
        float hover = _finished && RetryRect().Contains(_mouse) ? 1f : 0f;
        PaintActionButton(g, RetryRect(), "Zp\u011Bt na u\u010Divo", false, hover);
    }
}
