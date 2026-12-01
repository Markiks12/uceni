using System;
using System.Collections.Generic;

/// <summary>
/// Postupne priklady pro okruhy chemie. Kazdy priklad ma zadani a kroky, jak
/// se k vysledku dojde - krok za krokem, se sipkami mezi kroky.
/// </summary>
public static class ChemistryStepContent
{
    private static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }

    public static Dictionary<string, StepBank> Build(Dictionary<string, StepBank> banks)
    {
        banks["Chemie - \u00FAvod"] = Uvod();
        banks["Slo\u017Een\u00ED l\u00E1tky"] = Slozeni();
        banks["Prvky"] = Prvky();
        banks["Slou\u010Deniny"] = Slouceniny();
        banks["N\u00E1zvoslov\u00ED"] = Nazvoslovi();
        banks["N\u00E1zvoslov\u00ED sol\u00ED"] = SaltStepContent.Build();
        banks["Chemick\u00E9 reakce"] = Reakce();
        banks["Kyseliny a z\u00E1sady"] = KyselinyBaze();
        banks["Sm\u011Bsi a roztoky"] = Smichane();
        banks["Organick\u00E9 l\u00E1tky"] = OrganickaLatky();
        return banks;
    }

    private static StepBank Uvod()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("led \u2013 voda \u2013 p\u00E1ra", "Zad\u00E1n\u00ED: o jak\u00E9 zm\u011Bny jde?",
                "zm\u011Bny skupenstv\u00ED (fyzik\u00E1ln\u00ED)",
                new[]
                {
                    "Zjisti, jestli se m\u011Bn\u00ED l\u00E1tka",
                    "Zjisti, co se m\u011Bn\u00ED",
                    "Ur\u010Di typ zm\u011Bny",
                },
                new[]
                {
                    "Voda z\u016Fst\u00E1v\u00E1 vodou - l\u00E1tka se nem\u011Bn\u00ED.",
                    "M\u011Bn\u00ED se jen skupenstv\u00ED: pevn\u00E1 (led), kapaln\u00E1 (voda), plynn\u00E1 (p\u00E1ra).",
                    "Jde o fyzik\u00E1ln\u00ED zm\u011Bny - zm\u011Bny skupenstv\u00ED.",
                }),
            Ex("sp\u00E1len\u00ED pap\u00EDru", "Zad\u00E1n\u00ED: je to fyzik\u00E1ln\u00ED nebo chemick\u00E1 zm\u011Bna?",
                "chemick\u00E1 zm\u011Bna",
                new[]
                {
                    "Zjisti, jestli vznik\u00E1 nov\u00E1 l\u00E1tka",
                    "Zjisti, jestli se n\u011Bco z\u00EDsk\u00E1v\u00E1",
                    "Ur\u010Di typ zm\u011Bny",
                },
                new[]
                {
                    "P\u0159i sp\u00E1len\u00ED vznik\u00E1 popel a kou\u0159 - to jsou nov\u00E9 l\u00E1tky.",
                    "Pap\u00EDr se ned\u00E1 vr\u00E1tit do p\u016Fvodn\u00EDho stavu.",
                    "Kdy\u017E vznik\u00E1 nov\u00E1 l\u00E1tka, je to chemick\u00E1 zm\u011Bna.",
                }),
        });
    }

    private static StepBank Slozeni()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("H\u2082O", "Zad\u00E1n\u00ED: z \u010Deho se skl\u00E1d\u00E1 voda?",
                "2 atomy vod\u00EDku a 1 atom kysl\u00EDku",
                new[]
                {
                    "P\u0159e\u010Dti vzorec",
                    "Zjisti, co ozna\u010Duj\u00ED symboly",
                    "Se\u010Dti atomy",
                },
                new[]
                {
                    "Vzorec H\u2082O: H je vod\u00EDk, O je kysl\u00EDk.",
                    "Doln\u00ED \u010D\u00EDslice 2 za H znamen\u00E1 dva atomy vod\u00EDku.",
                    "Kysl\u00EDk je 1 atom - celkem 2 vod\u00EDky a 1 kysl\u00EDk.",
                }),
            Ex("sm\u011Bs vody a oleje", "Zad\u00E1n\u00ED: je to slou\u010Denina nebo sm\u011Bs?",
                "sm\u011Bs",
                new[]
                {
                    "Zjisti, jestli jde o jednu l\u00E1tku",
                    "Zjisti, jak\u00E9 l\u00E1tky to jsou",
                    "Ur\u010Di, jestli je to sm\u011Bs",
                },
                new[]
                {
                    "Sm\u011Bs obsahuje v\u00EDc l\u00E1tek vedle sebe (voda + olej).",
                    "Slou\u010Denina je jedna l\u00E1tka s pevn\u00FDm slo\u017Een\u00EDm (jako H\u2082O).",
                    "Voda a olej se daj\u00ED od sebe odd\u011Blit, tak\u017Ee je to sm\u011Bs.",
                }),
        });
    }

    private static StepBank Prvky()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Fe", "Zad\u00E1n\u00ED: jak\u00FD prvek to je?",
                "\u017Eelezo",
                new[]
                {
                    "P\u0159e\u010Dti symbol",
                    "Najdi prvek v tabulce",
                    "Ur\u010Di n\u00E1zev",
                },
                new[]
                {
                    "Symbol Fe je z latinsk\u00E9ho n\u00E1zvu ferrum.",
                    "Fe najde\u0161 v periodick\u00E9 tabulce - je to kov.",
                    "Fe = \u017Eelezo.",
                }),
            Ex("Na", "Zad\u00E1n\u00ED: jak\u00FD prvek to je a jakou m\u00E1 proton\u00E1?",
                "sod\u00EDk, 11 proton\u016F",
                new[]
                {
                    "P\u0159e\u010Dti symbol",
                    "Zjisti protonov\u00E9 \u010D\u00EDslo",
                    "Ur\u010Di n\u00E1zev",
                },
                new[]
                {
                    "Na je z latinsk\u00E9ho natrium.",
                    "V tabulce je Na protonov\u00E9 \u010D\u00EDslo 11.",
                    "Na = sod\u00EDk s 11 protony.",
                }),
        });
    }

    private static StepBank Slouceniny()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("CO\u2082", "Zad\u00E1n\u00ED: jak\u00FD je n\u00E1zev a oxid?",
                "oxid uhli\u010Dit\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec",
                    "Zjisti aniont",
                    "Ur\u010Di n\u00E1zev",
                },
                new[]
                {
                    "CO\u2082 = C (uhl\u00EDk) + O\u2082 (kysl\u00EDk).",
                    "Oxid je slou\u010Denina kysl\u00EDku s jin\u00FDm prvkem - je tu kysl\u00EDk.",
                    "Kysl\u00EDk + uhl\u00EDk = oxid uhli\u010Dit\u00FD.",
                }),
            Ex("Fe\u2082O\u2083", "Zad\u00E1n\u00ED: jak\u00FD oxid to je?",
                "oxid \u017Eelezit\u00FD",
                new[]
                {
                    "Zjisti prvky",
                    "Zjisti mocenstv\u00ED \u017Eeleza",
                    "Ur\u010Di n\u00E1zev",
                },
                new[]
                {
                    "Fe\u2082O\u2083 = \u017Eelezo + kysl\u00EDk - oxid \u017Eeleza.",
                    "Kysl\u00EDk m\u00E1 mocenstv\u00ED II, t\u0159i kysl\u00EDky = III, proto \u017Eelezo m\u00E1 mocenstv\u00ED III.",
                    "Mocenstv\u00ED III = \u017Eelezit\u00FD, tak\u017Ee oxid \u017Eelezit\u00FD.",
                }),
        });
    }

    private static StepBank Nazvoslovi()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("NaCl", "Zad\u00E1n\u00ED: jak\u00FD je n\u00E1zev?",
                "chlorid sodn\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec",
                    "Zjisti aniont",
                    "Zjisti kationt",
                },
                new[]
                {
                    "NaCl = Na (sod\u00EDk) + Cl (chlor).",
                    "Cl\u207B je chlorid (koncovka -id).",
                    "Sod\u00EDk m\u00E1 mocenstv\u00ED I, tak\u017Ee sodn\u00FD.",
                }),
            Ex("CaO", "Zad\u00E1n\u00ED: jak\u00FD je n\u00E1zev?",
                "oxid v\u00E1penat\u00FD",
                new[]
                {
                    "Rozd\u011Bl vzorec",
                    "Zjisti oxid",
                    "Zjisti kationt",
                },
                new[]
                {
                    "CaO = Ca (v\u00E1pn\u00EDk) + O (kysl\u00EDk).",
                    "Kysl\u00EDk s jin\u00FDm prvkem je oxid.",
                    "V\u00E1pn\u00EDk m\u00E1 mocenstv\u00ED II, tak\u017Ee v\u00E1penat\u00FD.",
                }),
        });
    }

    private static StepBank Reakce()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("2 H\u2082 + O\u2082 \u2192 2 H\u2082O", "Zad\u00E1n\u00ED: jsou atomy vyrovnan\u00E9?",
                "ano, 4 H a 2 O na obou stran\u00E1ch",
                new[]
                {
                    "Se\u010Dti atomy vlevo",
                    "Se\u010Dti atomy vpravo",
                    "Porovnej",
                },
                new[]
                {
                    "Vlevo: 2 \u00D7 H\u2082 = 4 vod\u00EDky, O\u2082 = 2 kysl\u00EDky.",
                    "Vpravo: 2 \u00D7 H\u2082O = 4 vod\u00EDky + 2 kysl\u00EDky.",
                    "Ob\u011B strany maj\u00ED 4 H a 2 O - reakce je vyrovnan\u00E1.",
                }),
            Ex("spalov\u00E1n\u00ED", "Zad\u00E1n\u00ED: jak\u00FD typ reakce je spalov\u00E1n\u00ED?",
                "exotermick\u00E1 (uvol\u0148uje teplo)",
                new[]
                {
                    "Zjisti, jestli se teplo uvol\u0148uje nebo spot\u0159ebov\u00E1v\u00E1",
                    "Ur\u010Di typ",
                },
                new[]
                {
                    "P\u0159i spalov\u00E1n\u00ED se uvol\u0148uje teplo a sv\u011Btlo.",
                    "Kdy\u017E se teplo uvol\u0148uje, je reakce exotermick\u00E1.",
                }),
        });
    }

    private static StepBank KyselinyBaze()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("HCl", "Zad\u00E1n\u00ED: je to kyselina nebo z\u00E1sada?",
                "kyselina chlorovod\u00EDkov\u00E1",
                new[]
                {
                    "Zjisti, jestli je tam vod\u00EDk na za\u010D\u00E1tku",
                    "Zjisti typ",
                    "Ur\u010Di n\u00E1zev",
                },
                new[]
                {
                    "Vzorec za\u010D\u00EDn\u00E1 H - to je vod\u00EDk.",
                    "L\u00E1tky za\u010D\u00EDnaj\u00EDc\u00ED H jsou kyseliny (HCl, H\u2082SO\u2084).",
                    "HCl = kyselina chlorovod\u00EDkov\u00E1.",
                }),
            Ex("NaOH", "Zad\u00E1n\u00ED: je to kyselina nebo z\u00E1sada?",
                "z\u00E1sada (hydroxid sodn\u00FD)",
                new[]
                {
                    "Zjisti, jestli obsahuje OH",
                    "Zjisti typ",
                },
                new[]
                {
                    "Vzorec kon\u010D\u00ED na OH - to je hydroxidov\u00E1 skupina.",
                    "L\u00E1tky s OH jsou hydroxidy = z\u00E1sady. NaOH = hydroxid sodn\u00FD.",
                }),
        });
    }

    private static StepBank Smichane()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("cukr ve vod\u011B", "Zad\u00E1n\u00ED: kdo je rozpou\u0161t\u011Bdlo a kdo rozpu\u0161t\u011Bn\u00E1 l\u00E1tka?",
                "voda je rozpou\u0161t\u011Bdlo, cukr je rozpu\u0161t\u011Bn\u00E1 l\u00E1tka",
                new[]
                {
                    "Zjisti, \u010Deho je v\u00EDc",
                    "Zjisti, co se rozpustilo",
                    "Ur\u010Di role",
                },
                new[]
                {
                    "Vody je obvykle v\u00EDc - ta je rozpou\u0161t\u011Bdlo.",
                    "Cukr se rozpustil ve vod\u011B - je rozpu\u0161t\u011Bn\u00E1 l\u00E1tka.",
                    "Voda = rozpou\u0161t\u011Bdlo, cukr = rozpu\u0161t\u011Bn\u00E1 l\u00E1tka.",
                }),
            Ex("20 g soli ve 100 g vody", "Zad\u00E1n\u00ED: jak\u00E1 je hmotnostn\u00ED procentualita?",
                "asi 16,7 %",
                new[]
                {
                    "Se\u010Dti hmotnost sm\u011Bsi",
                    "Vyd\u011Bl sol\u00ED celkovou hmotnost\u00ED",
                    "P\u0159eve\u010F na procenta",
                },
                new[]
                {
                    "Celkem 20 g + 100 g = 120 g.",
                    "20 : 120 = 0,1667.",
                    "0,1667 \u00D7 100 = 16,7 % soli.",
                }),
        });
    }

    private static StepBank OrganickaLatky()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("CH\u2084", "Zad\u00E1n\u00ED: jak\u00FD uhlovod\u00EDk to je?",
                "methan",
                new[]
                {
                    "Zjisti po\u010Det uhl\u00EDk\u016F",
                    "Zjisti, co to je",
                    "Ur\u010Di n\u00E1zev",
                },
                new[]
                {
                    "CH\u2084 m\u00E1 jeden uhl\u00EDk a \u010Dty\u0159i vod\u00EDky.",
                    "Uhlovod\u00EDk z jednoho uhl\u00EDku s vod\u00EDkem je methan.",
                    "CH\u2084 = methan, hlavn\u00ED slo\u017Eka zemn\u00EDho plynu.",
                }),
            Ex("C\u2082H\u2085OH", "Zad\u00E1n\u00ED: je to uhlovod\u00EDk nebo jin\u00E1 organick\u00E1 l\u00E1tka?",
                "alkohol (ethanol)",
                new[]
                {
                    "Zjisti, jestli je tam jen uhl\u00EDk a vod\u00EDk",
                    "Zjisti, jak\u00E1 skupina je na konci",
                },
                new[]
                {
                    "Vzorec m\u00E1 i kysl\u00EDk (O), tak\u017Ee to nen\u00ED \u010Dist\u00FD uhlovod\u00EDk.",
                    "Skupina OH na konci = alkohol. C\u2082H\u2085OH = ethanol.",
                }),
        });
    }
}
