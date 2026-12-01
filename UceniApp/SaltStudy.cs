using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

/// <summary>
/// Jeden priklad do uceni soli. Ma zadani (vzorec nebo nazev) a kroky, ktere
/// ukazuji, jak se k vysledku dojde. Kazdy krok ma titulek a vysvetleni.
/// </summary>
public sealed class SaltExample
{
    public string Task;        // co je zadano (napr. "CaCl2" nebo "chlorid vapenaty")
    public string Answer;      // vysledek
    public string[] StepTitles;
    public string[] StepTexts;

    public SaltExample(string task, string answer, string[] stepTitles, string[] stepTexts)
    {
        Task = task;
        Answer = answer;
        StepTitles = stepTitles;
        StepTexts = stepTexts;
    }
}

/// <summary>
/// Banka prikladu pro soli - dva smeru: z vzorce na nazev a z nazvu na vzorec.
/// </summary>
public static class SaltExamples
{
    /// <summary>Z vzorce na nazev.</summary>
    public static SaltExample[] FromFormula()
    {
        return new SaltExample[]
        {
            new SaltExample("CaCl\u2082", "chlorid v\u00E1penat\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec na dva kation a anion",
                    "Zjisti aniont - podle n\u011Bj n\u00E1zev soli",
                    "Zjisti kationt a jeho \u010D\u00EDslo",
                },
                new[]
                {
                    "CaCl\u2082 = Ca (kationt) + 2 Cl (aniont). Kov je v\u017Edy na za\u010D\u00E1tku vzorce.",
                    "Cl\u207B je aniont kyseliny HCl, proto koncovka vzoru je -id (chlor-id).",
                    "Ca je v\u00E1pn\u00EDk a m\u00E1 mocenstv\u00ED II. Podle toho \u0159\u00EDk\u00E1me v\u00E1penat\u00FD.",
                }),
            new SaltExample("CaCO\u2083", "uhli\u010Ditan v\u00E1penat\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec na kation a anion",
                    "Zjisti aniont - koncovka n\u00E1zvu",
                    "Zjisti kationt a jeho koncovku",
                },
                new[]
                {
                    "CaCO\u2083 = Ca (kationt) + CO\u2083 (aniont).",
                    "CO\u2083\u00B2\u207B je aniont kyseliny H\u2082CO\u2083 - koncovka -it\u00E1n (uhli\u010D-it\u00E1n).",
                    "Ca je v\u00E1pn\u00EDk s mocenstv\u00EDm II - proto v\u00E1penat\u00FD.",
                }),
            new SaltExample("CuSO\u2084", "s\u00EDran m\u011B\u010Fnat\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec na kation a anion",
                    "Zjisti aniont - koncovka n\u00E1zvu",
                    "Zjisti kationt a jeho koncovku",
                },
                new[]
                {
                    "CuSO\u2084 = Cu (kationt) + SO\u2084 (aniont).",
                    "SO\u2084\u00B2\u207B je aniont kyseliny H\u2082SO\u2084 - koncovka -an (s\u00EDr-an).",
                    "Cu je m\u011B\u010F s mocenstv\u00EDm II - proto m\u011B\u010Fnat\u00FD.",
                }),
            new SaltExample("Al\u2082(SO\u2084)\u2083", "s\u00EDran hlinit\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec na kation a anion (pozor na z\u00E1vorky)",
                    "Zjisti aniont - koncovka n\u00E1zvu",
                    "Zjisti kationt a jeho koncovku",
                },
                new[]
                {
                    "Al\u2082(SO\u2084)\u2083 = 2 Al (kationt) + 3 SO\u2084 (aniont).",
                    "SO\u2084\u00B2\u207B je aniont kyseliny H\u2082SO\u2084 - s\u00EDr-an.",
                    "Al je hlin\u00EDk s mocenstv\u00EDm III - proto hlinit\u00FD.",
                }),
            new SaltExample("FeCl\u2083", "chlorid \u017Eelezit\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec na kation a anion",
                    "Zjisti aniont - koncovka n\u00E1zvu",
                    "Zjisti kationt a jeho mocenstv\u00ED",
                },
                new[]
                {
                    "FeCl\u2083 = Fe (kationt) + 3 Cl (aniont).",
                    "Cl\u207B je aniont kyseliny HCl - chlor-id.",
                    "Fe m\u00E1 tady mocenstv\u00ED III - \u017Eelezit\u00FD (mocenstv\u00ED II by bylo \u017Eeleznat\u00FD).",
                }),
        };
    }

    /// <summary>Z nazvu na vzorec.</summary>
    public static SaltExample[] FromName()
    {
        return new SaltExample[]
        {
            new SaltExample("chlorid v\u00E1penat\u00FD", "CaCl\u2082",
                new[]
                {
                    "Zjisti kationt z prvn\u00EDho slova",
                    "Zjisti aniont z druh\u00E9ho slova",
                    "Vyzna\u010D mocenstv\u00ED a vyrovnej vzorec",
                },
                new[]
                {
                    "V\u00E1penat\u00FD = v\u00E1pn\u00EDk Ca s mocenstv\u00EDm II (Ca\u00B2\u207A).",
                    "Chlorid = aniont Cl\u207B (z kyseliny HCl, mocenstv\u00ED I).",
                    "Ca\u00B2\u207A a Cl\u207B: na dv\u011B z\u00E1porn\u00E9 n\u00E1boje pot\u0159ebuje\u0161 dva Cl\u207B, proto CaCl\u2082.",
                }),
            new SaltExample("s\u00EDran hlinit\u00FD", "Al\u2082(SO\u2084)\u2083",
                new[]
                {
                    "Zjisti kationt z prvn\u00EDho slova",
                    "Zjisti aniont z druh\u00E9ho slova",
                    "Vyzna\u010D mocenstv\u00ED a vyrovnej vzorec",
                },
                new[]
                {
                    "Hlinit\u00FD = hlin\u00EDk Al s mocenstv\u00EDm III (Al\u00B3\u207A).",
                    "S\u00EDran = aniont SO\u2084\u00B2\u207B (mocenstv\u00ED II).",
                    "Al\u00B3\u207A a SO\u2084\u00B2\u207B: k\u0159\u00ED\u017Eem 2 \u00D7 Al a 3 \u00D7 SO\u2084 - Al\u2082(SO\u2084)\u2083.",
                }),
            new SaltExample("uhli\u010Ditan sodn\u00FD", "Na\u2082CO\u2083",
                new[]
                {
                    "Zjisti kationt z prvn\u00EDho slova",
                    "Zjisti aniont z druh\u00E9ho slova",
                    "Vyzna\u010D mocenstv\u00ED a vyrovnej vzorec",
                },
                new[]
                {
                    "Sodn\u00FD = sod\u00EDk Na s mocenstv\u00EDm I (Na\u207A).",
                    "Uhli\u010Ditan = aniont CO\u2083\u00B2\u207B (mocenstv\u00ED II).",
                    "Na\u207A a CO\u2083\u00B2\u207B: dva sod\u00EDky na dva z\u00E1porn\u00E9 n\u00E1boje - Na\u2082CO\u2083.",
                }),
            new SaltExample("chlorid \u017Eelezit\u00FD", "FeCl\u2083",
                new[]
                {
                    "Zjisti kationt z prvn\u00EDho slova",
                    "Zjisti aniont z druh\u00E9ho slova",
                    "Vyzna\u010D mocenstv\u00ED a vyrovnej vzorec",
                },
                new[]
                {
                    "\u017Delezit\u00FD = \u017Eelezo Fe s mocenstv\u00EDm III (Fe\u00B3\u207A).",
                    "Chlorid = aniont Cl\u207B (mocenstv\u00ED I).",
                    "Fe\u00B3\u207A a Cl\u207B: t\u0159i chloridy na t\u0159i plusy - FeCl\u2083.",
                }),
            new SaltExample("dusi\u010Dnan draseln\u00FD", "KNO\u2083",
                new[]
                {
                    "Zjisti kationt z prvn\u00EDho slova",
                    "Zjisti aniont z druh\u00E9ho slova",
                    "Vyzna\u010D mocenstv\u00ED a vyrovnej vzorec",
                },
                new[]
                {
                    "Draseln\u00FD = drasl\u00EDk K s mocenstv\u00EDm I (K\u207A).",
                    "Dusi\u010Dnan = aniont NO\u2083\u207B (mocenstv\u00ED I).",
                    "K\u207A a NO\u2083\u207B: jeden kationt + jeden aniont - KNO\u2083.",
                }),
        };
    }
}
