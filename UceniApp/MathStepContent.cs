using System;
using System.Collections.Generic;

/// <summary>
/// Postupne priklady pro okruhy matematiky. Kazdy priklad ma zadani a kroky,
/// jak se k vysledku dojde - krok za krokem, se sipkami mezi kroky.
/// </summary>
public static class MathStepContent
{
    private static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }

    public static Dictionary<string, StepBank> Build(Dictionary<string, StepBank> banks)
    {
        banks["Line\u00E1rn\u00ED rovnice"] = Rovnice();
        banks["Procenta"] = Procenta();
        banks["V\u00FDrazy a vzorce"] = Vyrazy();
        banks["Mocniny a odmocniny"] = Mocniny();
        banks["Funkce"] = Funkce();
        banks["Geometrie"] = Geometrie();
        banks["Pythagorova v\u011Bta"] = Pythagoras();
        banks["Podobnost"] = Podobnost();
        banks["Statistika"] = Statistika();
        return banks;
    }

    private static StepBank Rovnice()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("2x + 3 = 11", "Zad\u00E1n\u00ED: vy\u0159e\u0161 rovnici",
                "x = 4",
                new[]
                {
                    "Ode\u010Dti voln\u00FD \u010Dlen od obou stran",
                    "Vyd\u011Bl nezn\u00E1mou",
                    "Zkou\u0161ka",
                },
                new[]
                {
                    "Od obou stran ode\u010Dteme 3: 2x = 11 - 3 = 8.",
                    "Ob\u011B strany vyd\u011Bl\u00EDme 2: x = 8 : 2 = 4.",
                    "Dosad\u00EDme: 2 \u00B7 4 + 3 = 8 + 3 = 11 - plat\u00ED.",
                }),
            Ex("3(x + 2) = 15", "Zad\u00E1n\u00ED: vy\u0159e\u0161 rovnici",
                "x = 3",
                new[]
                {
                    "Odstra\u0148 z\u00E1vorku",
                    "Vyd\u011Bl",
                    "Ode\u010Dti",
                },
                new[]
                {
                    "Nejprve m\u016F\u017Eeme vyd\u011Blit 3: x + 2 = 5.",
                    "Nebo rozn\u00E1sobit: 3x + 6 = 15 a ode\u010D\u00EDst 6: 3x = 9.",
                    "x = 9 : 3 = 3, zkou\u0161ka: 3 \u00B7 5 = 15.",
                }),
        });
    }

    private static StepBank Procenta()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Kolik je 20 % z 250?", "Zad\u00E1n\u00ED: v\u00FDpo\u010Det procent",
                "50",
                new[]
                {
                    "P\u0159eve\u010F procenta na \u010D\u00EDslo",
                    "Vyn\u00E1sob",
                    "Zkontroluj odhadem",
                },
                new[]
                {
                    "20 % = 20 : 100 = 0,2.",
                    "0,2 \u00B7 250 = 50.",
                    "20 % je p\u011Btina z 250, a 250 : 5 = 50 - sed\u00ED.",
                }),
            Ex("Cena 800 K\u010D, sleva 15 %. Kolik zaplat\u00ED\u0161?", "Zad\u00E1n\u00ED: v\u00FDpo\u010Det slevy",
                "680 K\u010D",
                new[]
                {
                    "Zjisti, kolik je sleva",
                    "Ode\u010Dti od ceny",
                    "Nebo po\u010D\u00EDtej z 85 %",
                },
                new[]
                {
                    "Sleva 15 % z 800 = 0,15 \u00B7 800 = 120 K\u010D.",
                    "800 - 120 = 680 K\u010D.",
                    "Stejn\u011B: 85 % z 800 = 0,85 \u00B7 800 = 680 K\u010D.",
                }),
        });
    }

    private static StepBank Vyrazy()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("(a + b)\u00B2", "Zad\u00E1n\u00ED: rozn\u00E1sob vzorec",
                "a\u00B2 + 2ab + b\u00B2",
                new[]
                {
                    "Rozn\u00E1sob z\u00E1vorku",
                    "Se\u010Dti stejn\u00E9 \u010Dleny",
                    "Zap\u00ED\u0161i v\u00FDsledek",
                },
                new[]
                {
                    "(a + b)(a + b) = a\u00B2 + ab + ba + b\u00B2.",
                    "ab + ba = 2ab.",
                    "V\u00FDsledek: a\u00B2 + 2ab + b\u00B2.",
                }),
            Ex("3x + 2x", "Zad\u00E1n\u00ED: zjednodu\u0161 v\u00FDraz",
                "5x",
                new[]
                {
                    "Zjisti, jestli m\u00E1 \u010Dleny stejn\u00E9 prom\u011Bnn\u00E9",
                    "Se\u010Dti koeficienty",
                },
                new[]
                {
                    "3x i 2x maj\u00ED stejn\u00FD \u010Dlen x - daj\u00ED se s\u010D\u00EDtat.",
                    "3 + 2 = 5, tak\u017Ee 3x + 2x = 5x.",
                }),
        });
    }

    private static StepBank Mocniny()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("2\u00B3 \u00B7 2\u2074", "Zad\u00E1n\u00ED: zjednodu\u0161 sou\u010Din mocnin",
                "2\u2077",
                new[]
                {
                    "Zjisti z\u00E1klad",
                    "Se\u010Dti exponenty",
                    "Zap\u00ED\u0161i v\u00FDraz",
                },
                new[]
                {
                    "U obou mocnin je z\u00E1klad 2.",
                    "P\u0159i n\u00E1soben\u00ED se exponenty s\u010D\u00EDtaj\u00ED: 3 + 4 = 7.",
                    "2\u00B3 \u00B7 2\u2074 = 2\u2077.",
                }),
            Ex("\u221A144", "Zad\u00E1n\u00ED: vypo\u010Dti odmocninu",
                "12",
                new[]
                {
                    "Zkus d\u011Blitelnost",
                    "Zkus odmocn\u011Bnce",
                    "Ov\u011B\u0159",
                },
                new[]
                {
                    "144 = 12 \u00B7 12.",
                    "Zkus 12: 12 \u00B7 12 = 144 - sed\u00ED.",
                    "\u221A144 = 12, proto\u017Ee 12\u00B2 = 144.",
                }),
        });
    }

    private static StepBank Funkce()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("y = 2x + 1, x = 3", "Zad\u00E1n\u00ED: vypo\u010Dti hodnotu funkce",
                "y = 7",
                new[]
                {
                    "Dosa\u010F x",
                    "Vyn\u00E1sob",
                    "P\u0159i\u010Dti",
                },
                new[]
                {
                    "Dosad\u00EDme x = 3: y = 2 \u00B7 3 + 1.",
                    "2 \u00B7 3 = 6.",
                    "6 + 1 = 7, tak\u017Ee y = 7.",
                }),
            Ex("y = 3x - 2", "Zad\u00E1n\u00ED: jak\u00FD je pr\u016Fse\u010D\u00EDk s osou y?",
                "bod [0, -2]",
                new[]
                {
                    "Za x dosa\u010F 0",
                    "Vypo\u010Dti y",
                    "Zap\u00ED\u0161i bod",
                },
                new[]
                {
                    "Pr\u016Fse\u010D\u00EDk s osou y m\u00E1 x = 0.",
                    "y = 3 \u00B7 0 - 2 = -2.",
                    "Bod je [0, -2].",
                }),
        });
    }

    private static StepBank Geometrie()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("obd\u00E9ln\u00EDk 4 \u00D7 5 cm", "Zad\u00E1n\u00ED: vypo\u010Dti obvod a obsah",
                "obvod 18 cm, obsah 20 cm\u00B2",
                new[]
                {
                    "Napi\u0161 vzorec pro obvod",
                    "Dosa\u010F rozm\u011Bry",
                    "Stejn\u011B pro obsah",
                },
                new[]
                {
                    "Obvod obd\u00E9ln\u00EDku = 2 \u00B7 (a + b), obsah = a \u00B7 b.",
                    "Obvod = 2 \u00B7 (4 + 5) = 2 \u00B7 9 = 18 cm.",
                    "Obsah = 4 \u00B7 5 = 20 cm\u00B2.",
                }),
            Ex("troj\u00FAheln\u00EDk z\u00E1kladna 6, v\u00FD\u0161ka 4", "Zad\u00E1n\u00ED: vypo\u010Dti obsah",
                "12",
                new[]
                {
                    "Napi\u0161 vzorec",
                    "Dosa\u010F",
                    "Vypo\u010Dti",
                },
                new[]
                {
                    "Obsah troj\u00FAheln\u00EDku = (z\u00E1kladna \u00B7 v\u00FD\u0161ka) : 2.",
                    "(6 \u00B7 4) : 2 = 24 : 2.",
                    "24 : 2 = 12.",
                }),
        });
    }

    private static StepBank Pythagoras()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("odv\u011Bsny 3 a 4, jak\u00E1 je p\u0159epona?", "Zad\u00E1n\u00ED: Pythagorova v\u011Bta",
                "c = 5",
                new[]
                {
                    "Napi\u0161 vzorec",
                    "Dosa\u010F odv\u011Bsny",
                    "Odmocni",
                },
                new[]
                {
                    "c\u00B2 = a\u00B2 + b\u00B2.",
                    "c\u00B2 = 3\u00B2 + 4\u00B2 = 9 + 16 = 25.",
                    "c = \u221A25 = 5.",
                }),
            Ex("p\u0159epona 13, odv\u011Bsna 5, jak\u00E1 je druh\u00E1?", "Zad\u00E1n\u00ED: Pythagorova v\u011Bta",
                "b = 12",
                new[]
                {
                    "Napi\u0161 vzorec",
                    "Vyj\u00E1d\u0159i nezn\u00E1mou",
                    "Vypo\u010Dti",
                },
                new[]
                {
                    "13\u00B2 = 5\u00B2 + b\u00B2.",
                    "b\u00B2 = 169 - 25 = 144.",
                    "b = \u221A144 = 12.",
                }),
        });
    }

    private static StepBank Podobnost()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("troj\u00FAheln\u00EDky 3-4-5 a 6-8-?", "Zad\u00E1n\u00ED: dopl\u0148 chyb\u011Bj\u00EDc\u00ED stranu",
                "10",
                new[]
                {
                    "Zjisti pom\u011Br prvn\u00EDch stran",
                    "Zjisti pom\u011Br zbyku",
                    "Dopl\u0148",
                },
                new[]
                {
                    "Pom\u011Br 6 : 3 = 2, tedy druh\u00FD troj\u00FAheln\u00EDk je dvakr\u00E1t v\u011Bt\u0161\u00ED.",
                    "Druh\u00E1 strana 8 = 2 \u00B7 4, zbytkem je strana 5.",
                    "Chyb\u011Bj\u00EDc\u00ED strana = 2 \u00B7 5 = 10.",
                }),
            Ex("pom\u011Br 1 : 2", "Zad\u00E1n\u00ED: kolikr\u00E1t je v\u011Bt\u0161\u00ED obsah?",
                "4\u00D7",
                new[]
                {
                    "Zjisti pom\u011Br d\u00E9lek",
                    "Zjisti pom\u011Br obsah\u016F",
                },
                new[]
                {
                    "D\u00E9lky rostou dvakr\u00E1t.",
                    "Obsah roste druhou mocninou pom\u011Bru: 2\u00B2 = 4, tedy 4\u00D7.",
                }),
        });
    }

    private static StepBank Statistika()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("zn\u00E1mky 1, 2, 2, 3, 4", "Zad\u00E1n\u00ED: vypo\u010Dti pr\u016Fm\u011Br",
                "2,4",
                new[]
                {
                    "Se\u010Dti hodnoty",
                    "Spo\u010D\u00EDtej hodnoty",
                    "Vyd\u011Bl",
                },
                new[]
                {
                    "1 + 2 + 2 + 3 + 4 = 12.",
                    "Hodnot je p\u011Bt.",
                    "Pr\u016Fm\u011Br = 12 : 5 = 2,4.",
                }),
            Ex("2, 3, 7, 8, 9", "Zad\u00E1n\u00ED: najdi medi\u00E1n",
                "7",
                new[]
                {
                    "Se\u0159a\u010F hodnoty",
                    "Najdi prost\u0159edn\u00ED hodnotu",
                },
                new[]
                {
                    "Hodnoty jsou u\u017E se\u0159azen\u00E9: 2, 3, 7, 8, 9.",
                    "Prost\u0159edn\u00ED (t\u0159et\u00ED) hodnota z p\u011Bti je 7 - to je medi\u00E1n.",
                }),
        });
    }
}
