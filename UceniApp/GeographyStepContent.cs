using System;
using System.Collections.Generic;

/// <summary>
/// Postupne priklady pro okruhy zemepisu: mereni na mape, vypocet vzdalenosti,
/// podnebne pasy a prace s cisly - krok za krokem se sipkami.
/// </summary>
public static class GeographyStepContent
{
    private static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }

    public static Dictionary<string, StepBank> Build(Dictionary<string, StepBank> banks)
    {
        banks["Planeta Zem\u011B"] = Planeta();
        banks["Mapy a m\u011B\u0159\u00EDtko"] = Mapy();
        banks["Atmosf\u00E9ra"] = Atmosfera();
        banks["Hydrosf\u00E9ra"] = Hydrosfera();
        banks["Litosf\u00E9ra"] = Litosfera();
        banks["Biosf\u00E9ra"] = Biosfera();
        banks["Sv\u011Btad\u00EDly"] = Svetadily();
        banks["\u010Cesko"] = Cesko();
        banks["Hospod\u00E1\u0159stv\u00ED"] = Hospodarstvi();
        return banks;
    }

    private static StepBank Planeta()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Den a noc", "Zad\u00E1n\u00ED: pro\u010D se st\u0159\u00EDd\u00E1 den a noc",
                "Zem\u011B se ot\u00E1\u010D\u00ED kolem osy",
                new[]
                {
                    "Koule",
                    "Ot\u00E1\u010Den\u00ED",
                    "Sv\u011Btlo",
                },
                new[]
                {
                    "Zem\u011B je koule, kterou osv\u011Btluje Slunce.",
                    "Zem\u011B se ot\u00E1\u010D\u00ED kolem sv\u00E9 osy za 24 hodin.",
                    "Osv\u011Btlen\u00E1 \u010D\u00E1st m\u00E1 den, odv\u00E1cen\u00E1 \u010D\u00E1st m\u00E1 noc.",
                }),
            Ex("Ro\u010Dn\u00ED obdob\u00ED", "Zad\u00E1n\u00ED: pro\u010D se m\u011Bn\u00ED ro\u010Dn\u00ED obdob\u00ED",
                "Naklon\u011Bn\u00E1 zemsk\u00E1 osa",
                new[]
                {
                    "Ob\u011Bh",
                    "Naklon\u011Bn\u00ED",
                    "L\u00E9to a zima",
                },
                new[]
                {
                    "Zem\u011B ob\u00EDh\u00E1 Slunce za 365 dn\u016F.",
                    "Osa Zem\u011B je naklon\u011Bn\u00E1 - v pr\u016Fb\u011Bhu roku se m\u011Bn\u00ED jej\u00ED sklon ke Slunci.",
                    "Kdy\u017E je severn\u00ED polokoule p\u0159iklon\u011Bn\u00E1, je l\u00E9to; kdy\u017E odklon\u011Bn\u00E1, je zima.",
                }),
            Ex("P\u0159estupn\u00FD rok", "Zad\u00E1n\u00ED: pro\u010D m\u00E1 jeden rok 366 dn\u016F",
                "Ob\u011Bh trv\u00E1 365 dn\u016F a 6 hodin",
                new[]
                {
                    "Ob\u011Bh",
                    "Zlomek dne",
                    "P\u0159estupn\u00FD rok",
                },
                new[]
                {
                    "Zem\u011B ob\u011Bhne Slunce za 365 dn\u016F a asi 6 hodin.",
                    "Za \u010Dty\u0159i roky se nasb\u00EDr\u00E1 24 hodin - jeden cel\u00FD den.",
                    "Proto jednou za \u010Dty\u0159i roky p\u0159id\u00E1me 29. \u00FAnor a rok m\u00E1 366 dn\u016F.",
                }),
        });
    }

    private static StepBank Mapy()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("M\u011B\u0159\u00EDtko 1:50 000", "Zad\u00E1n\u00ED: kolik je 1 cm na map\u011B",
                "1 cm = 500 m",
                new[]
                {
                    "Z\u00E1pis",
                    "P\u0159evod",
                    "V\u00FDsledek",
                },
                new[]
                {
                    "M\u011B\u0159\u00EDtko 1:50 000 znamen\u00E1, \u017Ee 1 cm na map\u011B je 50 000 cm ve skute\u010Dnosti.",
                    "50 000 cm p\u0159evedeme na metry: d\u011Bl\u00EDme 100.",
                    "50 000 : 100 = 500 m. Jeden centimetr je p\u016Fl kilometru.",
                }),
            Ex("Vzd\u00E1lenost na map\u011B", "Zad\u00E1n\u00ED: 3 cm na map\u011B 1:100 000",
                "3 km",
                new[]
                {
                    "M\u011B\u0159\u00EDtko",
                    "P\u0159epo\u010Det",
                    "V\u00FDsledek",
                },
                new[]
                {
                    "1 cm na map\u011B = 100 000 cm = 1 km ve skute\u010Dnosti.",
                    "Zm\u011B\u0159ili jsme 3 cm.",
                    "3 \u00B7 1 km = 3 km. M\u011Bsta jsou od sebe 3 km.",
                }),
            Ex("Vrstevnice", "Zad\u00E1n\u00ED: co znamenaj\u00ED hust\u00E9 vrstevnice",
                "Strm\u00FD svah",
                new[]
                {
                    "V\u00FD\u0161ka",
                    "Vzd\u00E1lenost",
                    "Sklon",
                },
                new[]
                {
                    "Vrstevnice spojuj\u00ED m\u00EDsta se stejnou nadmo\u0159skou v\u00FD\u0161kou.",
                    "Kdy\u017E jsou dv\u011B vrstevnice bl\u00EDzko u sebe, v\u00FD\u0161ka roste na kr\u00E1tk\u00E9 vzd\u00E1lenosti.",
                    "Velk\u00FD rozd\u00EDl v\u00FD\u0161ky na mal\u00E9 vzd\u00E1lenosti znamen\u00E1 strm\u00FD svah.",
                }),
        });
    }

    private static StepBank Atmosfera()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Slo\u017Een\u00ED vzduchu", "Zad\u00E1n\u00ED: z \u010Deho se skl\u00E1d\u00E1 vzduch",
                "78 % dus\u00EDk a 21 % kysl\u00EDk",
                new[]
                {
                    "Sm\u011Bs",
                    "Hlavn\u00ED plyny",
                    "Zbytek",
                },
                new[]
                {
                    "Vzduch je sm\u011Bs mnoha plyn\u016F.",
                    "Nejv\u00EDc je dus\u00EDku (78 %) a kysl\u00EDku (21 %).",
                    "Zbytek tvo\u0159\u00ED oxid uhli\u010Dit\u00FD, argon a dal\u0161\u00ED plyny.",
                }),
            Ex("Vznik v\u011Btru", "Zad\u00E1n\u00ED: pro\u010D fouk\u00E1 v\u00EDtr",
                "Rozd\u00EDl tlaku vzduchu",
                new[]
                {
                    "Tlak",
                    "Proud\u011Bn\u00ED",
                    "V\u00EDtr",
                },
                new[]
                {
                    "Na r\u016Fzn\u00FDch m\u00EDstech je r\u016Fzn\u00FD atmosf\u00E9rick\u00FD tlak.",
                    "Vzduch se p\u0159esouv\u00E1 z m\u00EDsta s vy\u0161\u0161\u00EDm tlaku do m\u00EDsta s ni\u017E\u0161\u00EDm tlakem.",
                    "Toto proud\u011Bn\u00ED vzduchu c\u00EDt\u00EDme jako v\u00EDtr.",
                }),
            Ex("Sklen\u00EDkov\u00FD efekt", "Zad\u00E1n\u00ED: pro\u010D je na Zemi teplo",
                "Plyny zadr\u017Euj\u00ED teplo",
                new[]
                {
                    "Slunce",
                    "Teplo",
                    "Plyny",
                },
                new[]
                {
                    "Slunce oh\u0159\u00EDv\u00E1 povrch Zem\u011B.",
                    "Povrch vys\u00EDl\u00E1 teplo zp\u011Bt do atmosf\u00E9ry.",
                    "Sklen\u00EDkov\u00E9 plyny (CO2) \u010D\u00E1st tepla zadr\u017E\u00ED - bez nich by byla Zem\u011B mraziv\u00E1.",
                }),
        });
    }

    private static StepBank Hydrosfera()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Kolob\u011Bh vody", "Zad\u00E1n\u00ED: jak putuje voda z mo\u0159e na pevninu",
                "Vypa\u0159ov\u00E1n\u00ED, oblaka, d\u00E9\u0161\u0165",
                new[]
                {
                    "Vypa\u0159ov\u00E1n\u00ED",
                    "Oblaka",
                    "Sra\u017Eky",
                },
                new[]
                {
                    "Slunce vypa\u0159uje vodu z oce\u00E1n\u016F a \u0159ek.",
                    "P\u00E1ra stoup\u00E1, chladne a vznikaj\u00ED oblaka.",
                    "Z oblak\u016F pr\u0161\u00ED nebo sn\u011B\u017E\u00ED - voda se vrac\u00ED do \u0159ek, jezer a mo\u0159e.",
                }),
            Ex("Tok \u0159eky", "Zad\u00E1n\u00ED: kudy te\u010De \u0159eka",
                "Od pramene k \u00FAst\u00ED",
                new[]
                {
                    "Pramen",
                    "Tok",
                    "\u00DAst\u00ED",
                },
                new[]
                {
                    "\u0158eka vznik\u00E1 v prameni - \u010Dasto v hor\u00E1ch.",
                    "Te\u010De dol\u016F ze svahu a spojuje se s p\u0159\u00EDtoky.",
                    "Kon\u010D\u00ED v \u00FAst\u00ED, kde se v\u00E9v\u00E1 do mo\u0159e nebo jezera.",
                }),
            Ex("Sladk\u00E1 voda", "Zad\u00E1n\u00ED: kde je v\u011Bt\u0161ina sladk\u00E9 vody",
                "V ledovc\u00EDch",
                new[]
                {
                    "Voda na Zemi",
                    "Sladk\u00E1 voda",
                    "Led",
                },
                new[]
                {
                    "V\u011Bt\u0161ina vody na Zemi je v oce\u00E1nech a je slan\u00E1.",
                    "Sladk\u00E9 vody je jen asi 2,5 %.",
                    "V\u011Bt\u0161ina sladk\u00E9 vody je zmrzl\u00E1 v ledovc\u00EDch a pol\u00E1rn\u00EDch ledech.",
                }),
        });
    }

    private static StepBank Litosfera()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Vrstvy Zem\u011B", "Zad\u00E1n\u00ED: z \u010Deho se skl\u00E1d\u00E1 Zem\u011B",
                "J\u00E1dro, pl\u00E1\u0161\u0165 a k\u016Fra",
                new[]
                {
                    "J\u00E1dro",
                    "Pl\u00E1\u0161\u0165",
                    "K\u016Fra",
                },
                new[]
                {
                    "Uprost\u0159ed je hork\u00E9 j\u00E1dro.",
                    "Kolem j\u00E1dra je pl\u00E1\u0161\u0165, po kter\u00E9m se pohybuj\u00ED tektonick\u00E9 desky.",
                    "Povrch je tenk\u00E1 k\u016Fra - na n\u00ED \u017Eijeme.",
                }),
            Ex("Zem\u011Bt\u0159esen\u00ED", "Zad\u00E1n\u00ED: pro\u010D vznik\u00E1 zem\u011Bt\u0159esen\u00ED",
                "Pohyb tektonick\u00FDch desek",
                new[]
                {
                    "Desky",
                    "Nap\u011Bt\u00ED",
                    "Uvoln\u011Bn\u00ED",
                },
                new[]
                {
                    "Litosf\u00E9ra je rozlomen\u00E1 na desky, kter\u00E9 se posouvaj\u00ED.",
                    "Tam, kde se desky t\u0159enou, se hromad\u00ED nap\u011Bt\u00ED.",
                    "Kdy\u017E se desky trhnou, uvoln\u00ED se energie - zem\u011Bt\u0159esen\u00ED.",
                }),
            Ex("Sopka", "Zad\u00E1n\u00ED: jak vznik\u00E1 sopka",
                "Magma pronikne na povrch",
                new[]
                {
                    "Magma",
                    "Kom\u00EDn",
                    "L\u00E1va",
                },
                new[]
                {
                    "V pl\u00E1\u0161ti je roztaven\u00E1 hornina - magma.",
                    "Magma stoup\u00E1 sope\u010Dn\u00FDm kom\u00EDnem do k\u016Fry.",
                    "Na povrch vylet\u00ED jako l\u00E1va, popel a plyny - vznik\u00E1 sopka.",
                }),
        });
    }

    private static StepBank Biosfera()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Potravn\u00ED \u0159et\u011Bzec", "Zad\u00E1n\u00ED: jak jdou za sebou \u017Eivo\u010Dichov\u00E9",
                "Rostlina, bylino\u017Eravec, pred\u00E1tor",
                new[]
                {
                    "Rostliny",
                    "Bylino\u017Eravci",
                    "Pred\u00E1to\u0159i",
                },
                new[]
                {
                    "Rostliny si d\u011Blaj\u00ED potravu ze slunce - jsou na za\u010D\u00E1tku \u0159et\u011Bzce.",
                    "Bylino\u017Eravci jako srnec jed\u00ED rostliny.",
                    "Pred\u00E1to\u0159i jako li\u0161ka lov\u00ED bylino\u017Eravce.",
                }),
            Ex("Biomy", "Zad\u00E1n\u00ED: jak se d\u011Bl\u00ED krajina podle podneb\u00ED",
                "Prales, step, tundra, pou\u0161\u0165",
                new[]
                {
                    "Podneb\u00ED",
                    "Rostliny",
                    "Biom",
                },
                new[]
                {
                    "Podneb\u00ED ur\u010Duje, kolik je tepla a vody.",
                    "Podle toho rostou r\u016Fzn\u00E9 rostliny a \u017Eij\u00ED r\u016Fzn\u00E1 zv\u00ED\u0159ata.",
                    "Velk\u00E9 oblasti se stejn\u00FDm podneb\u00EDm a rostlinstvem se naz\u00FDvaj\u00ED biomy.",
                }),
            Ex("P\u016Fda", "Zad\u00E1n\u00ED: jak vznik\u00E1 p\u016Fda",
                "Zv\u011Btr\u00E1n\u00ED hornin a rozpad rostlin",
                new[]
                {
                    "Hornina",
                    "Zv\u011Btr\u00E1v\u00E1n\u00ED",
                    "Humus",
                },
                new[]
                {
                    "P\u016Fda vznik\u00E1 na povrchu hornin.",
                    "Voda, mr\u00E1z a v\u00EDtr horninu postupn\u011B rozru\u0161uj\u00ED - zv\u011Btr\u00E1v\u00E1n\u00ED.",
                    "Kdy\u017E se rozpadnou mrtv\u00E9 rostliny, vznik\u00E1 humus a \u00FArodn\u00E1 p\u016Fda.",
                }),
        });
    }

    private static StepBank Svetadily()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Nejv\u011Bt\u0161\u00ED sv\u011Btad\u00EDly", "Zad\u00E1n\u00ED: kter\u00E1 sv\u011Btad\u00EDly jsou nejv\u011Bt\u0161\u00ED",
                "Asie, Afrika, Amerika",
                new[]
                {
                    "Asie",
                    "Afrika",
                    "Amerika",
                },
                new[]
                {
                    "Asie je nejv\u011Bt\u0161\u00ED sv\u011Btad\u00EDl a \u017Eije v n\u011Bm nejv\u00EDc lid\u00ED.",
                    "Afrika je druh\u00E1 - m\u00E1 Saharu a Nil.",
                    "Amerika je t\u0159et\u00ED - d\u011Bl\u00ED se na Severn\u00ED a Ji\u017En\u00ED.",
                }),
            Ex("Hory sv\u011Bta", "Zad\u00E1n\u00ED: kde je nejvy\u0161\u0161\u00ED hora",
                "Mount Everest v Asii",
                new[]
                {
                    "Himal\u00E1je",
                    "Everest",
                    "V\u00FD\u0161ka",
                },
                new[]
                {
                    "Nejvy\u0161\u0161\u00ED poho\u0159\u00ED je Himal\u00E1j v Asii.",
                    "Nejvy\u0161\u0161\u00ED hora je Mount Everest.",
                    "M\u011B\u0159\u00ED 8849 m nad mo\u0159em.",
                }),
            Ex("Oce\u00E1ny", "Zad\u00E1n\u00ED: jak se jmenuj\u00ED oce\u00E1ny",
                "Tich\u00FD, Atlantsk\u00FD, Indick\u00FD a dva ledov\u00E9",
                new[]
                {
                    "Nejv\u011Bt\u0161\u00ED",
                    "Dal\u0161\u00ED",
                    "Ledov\u00E9",
                },
                new[]
                {
                    "Nejv\u011Bt\u0161\u00ED je Tich\u00FD oce\u00E1n.",
                    "Pak Atlantsk\u00FD a Indick\u00FD oce\u00E1n.",
                    "Na severu je Severn\u00ED ledov\u00FD oce\u00E1n, na jihu Ji\u017En\u00ED ledov\u00FD u Antarktidy.",
                }),
        });
    }

    private static StepBank Cesko()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Soused\u00E9 \u010Ceska", "Zad\u00E1n\u00ED: se kter\u00FDmi st\u00E1ty soused\u00ED \u010Cesko",
                "Polsko, N\u011Bmecko, Rakousko, Slovensko",
                new[]
                {
                    "Sever",
                    "Z\u00E1pad a jih",
                    "V\u00FDchod",
                },
                new[]
                {
                    "Na severu soused\u00ED \u010Cesko s Polskem.",
                    "Na z\u00E1pad\u011B s N\u011Bmeckem, na jihu s Rakouskem.",
                    "Na v\u00FDchod\u011B se Slovenskem - dohromady \u010Dty\u0159i soused\u00E9.",
                }),
            Ex("\u0158eky \u010Ceska", "Zad\u00E1n\u00ED: kam te\u010Dou hlavn\u00ED \u0159eky",
                "Labe sever, Morava v\u00FDchod, Odra do Polska",
                new[]
                {
                    "Vltava",
                    "Labe",
                    "Morava a Odra",
                },
                new[]
                {
                    "Vltava prot\u00E9k\u00E1 Prahou a v\u00E9v\u00E1 se do Labe.",
                    "Labe te\u010De na sever do N\u011Bmecka a do Severn\u00EDho mo\u0159e.",
                    "Morava te\u010De na v\u00FDchod do Dunaje, Odra na sever do Polska.",
                }),
            Ex("Nejvy\u0161\u0161\u00ED hora", "Zad\u00E1n\u00ED: jak je vysok\u00E1 Sn\u011B\u017Eka",
                "1603 m",
                new[]
                {
                    "Krkono\u0161e",
                    "Sn\u011B\u017Eka",
                    "V\u00FD\u0161ka",
                },
                new[]
                {
                    "Sn\u011B\u017Eka le\u017E\u00ED v Krkono\u0161\u00EDch na severn\u00ED hranici.",
                    "Je to nejvy\u0161\u0161\u00ED hora \u010Cesk\u00E9 republiky.",
                    "M\u011B\u0159\u00ED 1603 m nad mo\u0159em.",
                }),
        });
    }

    private static StepBank Hospodarstvi()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Tri sektory", "Zad\u00E1n\u00ED: do kter\u00E9ho sektoru pat\u0159\u00ED pr\u016Fmysl",
                "Druhotn\u00FD sektor",
                new[]
                {
                    "Prvotn\u00ED",
                    "Druhotn\u00FD",
                    "T\u0159et\u00ED",
                },
                new[]
                {
                    "Prvotn\u00ED sektor t\u011B\u017E\u00ED suroviny - zem\u011Bd\u011Blstv\u00ED a t\u011B\u017Eba.",
                    "Druhotn\u00FD sektor suroviny zpracov\u00E1v\u00E1 - pr\u016Fmysl a v\u00FDroba.",
                    "T\u0159et\u00ED sektor poskytuje slu\u017Eby - \u0161koly, obchody a doprava.",
                }),
            Ex("Cena zbo\u017E\u00ED", "Zad\u00E1n\u00ED: pro\u010D je obchod d\u016Fle\u017Eit\u00FD",
                "Spojuje v\u00FDrobce a z\u00E1kazn\u00EDky",
                new[]
                {
                    "V\u00FDroba",
                    "P\u0159eprava",
                    "Prodej",
                },
                new[]
                {
                    "Tov\u00E1rna vyrob\u00ED zbo\u017E\u00ED, ale lid\u00E9 jsou daleko.",
                    "Doprava p\u0159eveze zbo\u017E\u00ED do m\u011Bst a obchod\u016F.",
                    "Obchod zbo\u017E\u00ED prod\u00E1 - spojuje v\u00FDrobce se z\u00E1kazn\u00EDkem.",
                }),
            Ex("Cestovn\u00ED ruch", "Zad\u00E1n\u00ED: co p\u0159in\u00E1\u0161\u00ED turistika",
                "Pracovn\u00ED m\u00EDsta a pen\u00EDze",
                new[]
                {
                    "Turist\u00E9",
                    "Slu\u017Eby",
                    "P\u0159\u00EDjmy",
                },
                new[]
                {
                    "Turist\u00E9 p\u0159ij\u00ED\u017Ed\u011Bj\u00ED za pam\u00E1tkami a p\u0159\u00EDrodou.",
                    "Pot\u0159ebuj\u00ED hotely, restaurace a pr\u016Fvodce - vznikaj\u00ED pracovn\u00ED m\u00EDsta.",
                    "Pen\u00EDze od turist\u016F z\u016Fst\u00E1vaj\u00ED v regionu a pom\u00E1haj\u00ED lidem.",
                }),
        });
    }
}
