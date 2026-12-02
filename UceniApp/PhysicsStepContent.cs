using System;
using System.Collections.Generic;

/// <summary>
/// Postupne priklady pro okruhy fyziky. Kazdy priklad ma zadani a kroky,
/// jak se k vysledku dojde - krok za krokem, se sipkami mezi kroky.
/// </summary>
public static class PhysicsStepContent
{
    private static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }

    public static Dictionary<string, StepBank> Build(Dictionary<string, StepBank> banks)
    {
        banks["Pohyb a s\u00EDla"] = Pohyb();
        banks["Tlak a vztlak"] = Tlak();
        banks["Pr\u00E1ce a energie"] = Prace();
        banks["Elekt\u0159ina"] = Elektrina();
        banks["Elektrick\u00E9 obvody"] = Obvody();
        banks["Magnetismus"] = Magnetismus();
        banks["Vln\u011Bn\u00ED a zvuk"] = Vlneni();
        banks["Sv\u011Btlo a optika"] = Optika();
        banks["Astronomie"] = Astronomie();
        return banks;
    }

    private static StepBank Pohyb()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("120 m za 20 s", "Zad\u00E1n\u00ED: v\u00FDpo\u010Det rychlosti",
                "v = 6 m/s",
                new[]
                {
                    "Zapi\u0161, co zn\u00E1\u0161",
                    "Pou\u017Eij vzorec",
                    "Dosa\u010F a spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Dr\u00E1ha s = 120 m, \u010Das t = 20 s. Hled\u00E1me rychlost v.",
                    "Rychlost = dr\u00E1ha d\u011Blen\u00E1 \u010Dasem: v = s : t.",
                    "v = 120 : 20 = 6 m/s. T\u011Bleso uraz\u00ED 6 metr\u016F za sekundu.",
                }),
            Ex("Cyklista jede 12 m/s po dobu 5 s", "Zad\u00E1n\u00ED: v\u00FDpo\u010Det dr\u00E1hy",
                "s = 60 m",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Vzorec pro dr\u00E1hu",
                    "Dosa\u010F a spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Rychlost v = 12 m/s, \u010Das t = 5 s. Hled\u00E1me dr\u00E1hu s.",
                    "Dr\u00E1ha = rychlost kr\u00E1t \u010Das: s = v \u00B7 t.",
                    "s = 12 \u00B7 5 = 60 m.",
                }),
            Ex("Auto ujede 90 km za 30 min", "Zad\u00E1n\u00ED: pr\u016Fm\u011Brn\u00E1 rychlost",
                "v = 180 km/h",
                new[]
                {
                    "P\u0159eve\u010F \u010Das na hodiny",
                    "Vzorec",
                    "Spo\u010D\u00EDtej pr\u016Fm\u011Brnou rychlost",
                },
                new[]
                {
                    "30 minut je 0,5 h.",
                    "Pr\u016Fm\u011Brn\u00E1 rychlost = cel\u00E1 dr\u00E1ha : cel\u00FD \u010Das.",
                    "v = 90 : 0,5 = 180 km/h.",
                }),
        });
    }

    private static StepBank Tlak()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("S\u00EDla 200 N na plochu 4 m\u00B2", "Zad\u00E1n\u00ED: v\u00FDpo\u010Det tlaku",
                "p = 50 Pa",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Vzorec pro tlak",
                    "Dosa\u010F a spo\u010D\u00EDtej",
                },
                new[]
                {
                    "S\u00EDla F = 200 N, plocha S = 4 m\u00B2. Hled\u00E1me tlak p.",
                    "Tlak = s\u00EDla d\u011Blen\u00E1 plochou: p = F : S.",
                    "p = 200 : 4 = 50 Pa.",
                }),
            Ex("Kostka o stran\u011B 1 m a hmotnosti 10 kg", "Zad\u00E1n\u00ED: tlak kostky na podlahu",
                "p = 100 Pa",
                new[]
                {
                    "Spo\u010D\u00EDtej t\u00EDhu",
                    "Spo\u010D\u00EDtej plochu",
                    "Vyd\u011Bl s\u00EDlu plochou",
                },
                new[]
                {
                    "T\u00EDhov\u00E1 s\u00EDla F = m \u00B7 g = 10 \u00B7 10 = 100 N.",
                    "Kostka stoj\u00ED na plo\u0161e S = 1 m \u00B7 1 m = 1 m\u00B2.",
                    "p = 100 : 1 = 100 Pa.",
                }),
            Ex("T\u011Bleso pono\u0159en\u00E9 0,001 m\u00B3 ve vod\u011B", "Zad\u00E1n\u00ED: vztlakov\u00E1 s\u00EDla",
                "10 N",
                new[]
                {
                    "Hmotnost vytla\u010Den\u00E9 vody",
                    "T\u00EDha vody",
                    "Vztlak",
                },
                new[]
                {
                    "Hustota vody je 1000 kg/m\u00B3, objem 0,001 m\u00B3 - hmotnost 1 kg.",
                    "T\u00EDha t\u00E9to vody je m \u00B7 g = 1 \u00B7 10 = 10 N.",
                    "Podle Archim\u00E9dova z\u00E1kona je vztlak stejn\u011B velk\u00FD jako t\u00EDha vytla\u010Den\u00E9 vody - 10 N.",
                }),
        });
    }

    private static StepBank Prace()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("S\u00EDla 50 N, dr\u00E1ha 4 m", "Zad\u00E1n\u00ED: vykonan\u00E1 pr\u00E1ce",
                "W = 200 J",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Vzorec",
                    "Dosa\u010F a spo\u010D\u00EDtej",
                },
                new[]
                {
                    "S\u00EDla F = 50 N, dr\u00E1ha s = 4 m. Hled\u00E1me pr\u00E1ci W.",
                    "Pr\u00E1ce = s\u00EDla kr\u00E1t dr\u00E1ha: W = F \u00B7 s.",
                    "W = 50 \u00B7 4 = 200 J.",
                }),
            Ex("Pr\u00E1ce 600 J za 3 s", "Zad\u00E1n\u00ED: v\u00FDkon",
                "P = 200 W",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Vzorec pro v\u00FDkon",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Pr\u00E1ce W = 600 J, \u010Das t = 3 s.",
                    "V\u00FDkon = pr\u00E1ce d\u011Blen\u00E1 \u010Dasem: P = W : t.",
                    "P = 600 : 3 = 200 W.",
                }),
            Ex("T\u011Bleso 2 kg a v\u00FD\u0161ka 3 m", "Zad\u00E1n\u00ED: polo\u017Een\u00E1 energie",
                "E = 60 J",
                new[]
                {
                    "Vzorec pro polo\u017Eenou energii",
                    "Zapi\u0161 hodnoty",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Polo\u017Een\u00E1 energie: E = m \u00B7 g \u00B7 h, kde g = 10 N/kg.",
                    "Hmotnost m = 2 kg, v\u00FD\u0161ka h = 3 m.",
                    "E = 2 \u00B7 10 \u00B7 3 = 60 J.",
                }),
        });
    }

    private static StepBank Elektrina()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Nap\u011Bt\u00ED 20 V, odpor 10 \u03A9", "Zad\u00E1n\u00ED: elektrick\u00FD proud",
                "I = 2 A",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Ohm\u016Fv z\u00E1kon",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Nap\u011Bt\u00ED U = 20 V, odpor R = 10 \u03A9.",
                    "Ohm\u016Fv z\u00E1kon: proud = nap\u011Bt\u00ED d\u011Blen\u00E9 odporem, I = U : R.",
                    "I = 20 : 10 = 2 A.",
                }),
            Ex("Nap\u011Bt\u00ED 12 V, proud 0,5 A", "Zad\u00E1n\u00ED: elektrick\u00FD v\u00FDkon",
                "P = 6 W",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Vzorec pro v\u00FDkon",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Nap\u011Bt\u00ED U = 12 V, proud I = 0,5 A.",
                    "Elektrick\u00FD v\u00FDkon = nap\u011Bt\u00ED kr\u00E1t proud, P = U \u00B7 I.",
                    "P = 12 \u00B7 0,5 = 6 W.",
                }),
            Ex("Proud 2 A za 3 s", "Zad\u00E1n\u00ED: p\u0159em\u011Bna n\u00E1boje",
                "Q = 6 C",
                new[]
                {
                    "Vzorec",
                    "Zapi\u0161 hodnoty",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "N\u00E1boj = proud kr\u00E1t \u010Das: Q = I \u00B7 t.",
                    "Proud I = 2 A, \u010Das t = 3 s.",
                    "Q = 2 \u00B7 3 = 6 C.",
                }),
        });
    }

    private static StepBank Obvody()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("R1 = 4 \u03A9 a R2 = 6 \u03A9 s\u00E9riov\u011B", "Zad\u00E1n\u00ED: celkov\u00FD odpor",
                "R = 10 \u03A9",
                new[]
                {
                    "Zjisti zapojen\u00ED",
                    "Vzorec pro s\u00E9rii",
                    "Se\u010Dti odpory",
                },
                new[]
                {
                    "Rezistory jsou za sebou - s\u00E9riov\u00E9 zapojen\u00ED.",
                    "V s\u00E9rii plat\u00ED R = R1 + R2.",
                    "R = 4 + 6 = 10 \u03A9.",
                }),
            Ex("R1 = 4 \u03A9 a R2 = 4 \u03A9 paraleln\u011B", "Zad\u00E1n\u00ED: celkov\u00FD odpor",
                "R = 2 \u03A9",
                new[]
                {
                    "Zjisti zapojen\u00ED",
                    "Vzorec pro paraleln\u00ED",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Rezistory jsou vedle sebe - paraleln\u00ED zapojen\u00ED.",
                    "Plat\u00ED 1/R = 1/R1 + 1/R2, u stejn\u00FDch odpor\u016F je v\u00FDsledek polovina.",
                    "1/R = 1/4 + 1/4 = 1/2, tak\u017Ee R = 2 \u03A9.",
                }),
            Ex("Nap\u011Bt\u00ED 6 V, odpor 3 \u03A9", "Zad\u00E1n\u00ED: proud v obvodu",
                "I = 2 A",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Ohm\u016Fv z\u00E1kon",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Nap\u011Bt\u00ED U = 6 V a celkov\u00FD odpor R = 3 \u03A9.",
                    "I = U : R.",
                    "I = 6 : 3 = 2 A.",
                }),
        });
    }

    private static StepBank Magnetismus()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Pro\u010D se dva magnety p\u0159itahuj\u00ED?", "Zad\u00E1n\u00ED: ur\u010Di chov\u00E1n\u00ED p\u00F3l\u016F",
                "Opa\u010Dn\u00E9 p\u00F3ly se p\u0159itahuj\u00ED",
                new[]
                {
                    "Ur\u010Di p\u00F3ly",
                    "Pravidlo p\u016Fsoben\u00ED",
                    "V\u00FDsledek",
                },
                new[]
                {
                    "Jeden magnet m\u00E1 severn\u00ED p\u00F3l oto\u010Den\u00FD k ji\u017En\u00EDmu p\u00F3lu druh\u00E9ho.",
                    "Stejn\u00E9 p\u00F3ly se odpuzuj\u00ED, opa\u010Dn\u00E9 se p\u0159itahuj\u00ED.",
                    "Severn\u00ED a ji\u017En\u00ED p\u00F3l se p\u0159itahuj\u00ED - magnety se p\u0159ibli\u017Euj\u00ED.",
                }),
            Ex("C\u00EDvka s proudem", "Zad\u00E1n\u00ED: vytvo\u0159 elektromagnet",
                "Elektromagnet s magnetick\u00FDm polem",
                new[]
                {
                    "Navin\u00ED \u017Eelezn\u00E9 j\u00E1dro",
                    "P\u0159ipoj c\u00EDvku ke zdroji",
                    "Vznik magnetick\u00E9 pole",
                },
                new[]
                {
                    "Kolem \u017Eelezn\u00E9ho j\u00E1dra se navine m\u011Bd\u011Bn\u00FD dr\u00E1t v mnoha z\u00E1vitech.",
                    "Konce dr\u00E1tu se p\u0159ipoj\u00ED ke zdroji proudu - baterii nebo zdroji nap\u011Bt\u00ED.",
                    "Proudem v c\u00EDvce vznik\u00E1 magnetick\u00E9 pole. Po vypnut\u00ED proudu pole zmiz\u00ED.",
                }),
        });
    }

    private static StepBank Vlneni()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Vlnov\u00E1 d\u00E9lka 2 m, frekvence 50 Hz", "Zad\u00E1n\u00ED: rychlost vln\u011Bn\u00ED",
                "v = 100 m/s",
                new[]
                {
                    "Zapi\u0161 hodnoty",
                    "Vzorec",
                    "Spo\u010D\u00EDtej",
                },
                new[]
                {
                    "Vlnov\u00E1 d\u00E9lka \u03BB = 2 m, frekvence f = 50 Hz.",
                    "Rychlost vln\u011Bn\u00ED: v = \u03BB \u00B7 f.",
                    "v = 2 \u00B7 50 = 100 m/s.",
                }),
            Ex("Blesk a hrom po 3 s", "Zad\u00E1n\u00ED: vzd\u00E1lenost bou\u0159ky",
                "asi 1020 m",
                new[]
                {
                    "V\u00EDme rychlost zvuku",
                    "Zm\u011B\u0159 \u010Das",
                    "Vypo\u010D\u00EDtej vzd\u00E1lenost",
                },
                new[]
                {
                    "Zvuk let\u00ED ve vzduchu asi 340 m/s.",
                    "Od blesku k hromu ub\u011Bhly 3 s.",
                    "s = v \u00B7 t = 340 \u00B7 3 = 1020 m. Bou\u0159ka je p\u0159ibli\u017En\u011B kilometr daleko.",
                }),
        });
    }

    private static StepBank Optika()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Paprsek dopad\u00E1 na zrcadlo pod \u00FAhlem 30\u00B0", "Zad\u00E1n\u00ED: \u00FAhel odrazu",
                "30\u00B0",
                new[]
                {
                    "Zapi\u0161 \u00FAhel dopadu",
                    "Z\u00E1kon odrazu",
                    "V\u00FDsledek",
                },
                new[]
                {
                    "\u00DAhel dopadu m\u011B\u0159\u00EDme od kolmice k zrcadlu - v\u00FDsledek je 30\u00B0.",
                    "\u00DAhel odrazu se rovn\u00E1 \u00FAhlu dopadu.",
                    "Paprsek se odraz\u00ED pod \u00FAhlem 30\u00B0 na druh\u00E9 stran\u011B kolmice.",
                }),
            Ex("Sv\u011Btlo p\u0159ech\u00E1z\u00ED ze vzduchu do vody", "Zad\u00E1n\u00ED: co se stane s paprskem",
                "Paprsek se l\u00E1me ke kolmici",
                new[]
                {
                    "Zjisti ob\u011B prost\u0159ed\u00ED",
                    "Porovnej rychlosti",
                    "Ur\u010Di sm\u011Br lomu",
                },
                new[]
                {
                    "Sv\u011Btlo p\u0159ech\u00E1z\u00ED ze vzduchu (rychlej\u0161\u00ED) do vody (pomalej\u0161\u00ED).",
                    "Ve vod\u011B se sv\u011Btlo zpomal\u00ED.",
                    "Paprsek se lom\u00ED ke kolmici - p\u0159\u00EDklad tu\u017Eky v \u010Daji vody.",
                }),
        });
    }

    private static StepBank Astronomie()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Po\u0159a\u010F planety od Slunce", "Zad\u00E1n\u00ED: zapamatuj si po\u0159ad\u00ED",
                "Merkur, Venu\u0161e, Zem\u011B, Mars, Jupiter, Saturn, Uran, Neptun",
                new[]
                {
                    "Nejbli\u017E\u0161\u00ED planety",
                    "Plynn\u00ED ob\u0159i",
                    "Posledn\u00ED planety",
                },
                new[]
                {
                    "Nejbl\u00ED\u017E ke Slunci jsou Merkur, Venu\u0161e, Zem\u011B a Mars.",
                    "Za nimi jsou velk\u00ED plynn\u00ED ob\u0159i: Jupiter a Saturn.",
                    "Nejvzd\u00E1len\u011Bj\u0161\u00ED jsou Uran a Neptun.",
                }),
            Ex("Pro\u010D je v l\u00E9t\u011B teplo?", "Zad\u00E1n\u00ED: vysv\u011Btli ro\u010Dn\u00ED obdob\u00ED",
                "Kv\u016Fli sklonu zemsk\u00E9 osy",
                new[]
                {
                    "Zemsk\u00E1 osa je naklon\u011Bn\u00E1",
                    "Severn\u00ED polokoule",
                    "V\u00FDsledek",
                },
                new[]
                {
                    "Zemsk\u00E1 osa je naklon\u011Bn\u00E1 v\u016F\u010Di rovin\u011B ob\u011Bhu kolem Slunce.",
                    "V l\u00E9t\u011B je severn\u00ED polokoule p\u0159iklon\u011Bn\u00E1 ke Slunci, slune\u010Dn\u00ED paprsky dopadaj\u00ED strm\u011Bji.",
                    "V\u00EDc energie dopad\u00E1 na plochu, proto se otepl\u00ED - ro\u010Dn\u00ED obdob\u00ED zp\u016Fsobuje sklon osy.",
                }),
        });
    }
}
