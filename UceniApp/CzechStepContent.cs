using System;
using System.Collections.Generic;

/// <summary>
/// Postupne priklady pro okruhy cestiny. Kazdy priklad ma zadani a kroky, jak
/// se k vysledku dojde - krok za krokem, se sipkami mezi kroky.
/// </summary>
public static class CzechStepContent
{
    private static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }

    public static Dictionary<string, StepBank> Build(Dictionary<string, StepBank> banks)
    {
        banks["Pravopis i/y"] = Pravopis();
        banks["Slovn\u00ED druhy"] = SlovniDruhy();
        banks["V\u011Btn\u00E1 skladba"] = VetnaSkladba();
        banks["Slovn\u00ED z\u00E1soba"] = SlovniZasoba();
        banks["Tvaroslov\u00ED"] = Tvaroslovi();
        banks["Souv\u011Bt\u00ED"] = Souveti();
        banks["Pravidla pravopisu"] = PravidlaPravopisu();
        banks["Liter\u00E1rn\u00ED teorie"] = LiterarniTeorie();
        banks["Slovesn\u00E9 t\u0159\u00EDdy"] = SlovesneTridy();
        banks["V\u011Btn\u00E9 \u010Dleny"] = VetneCleny();
        banks["Pravopisn\u00E1 cvi\u010Den\u00ED"] = PravopisnaCviceni();
        banks["Podstatn\u00E1 jm\u00E9na"] = PodstatnaJmena();
        return banks;
    }

    private static StepBank Pravopis()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("z\u00E1mek", "Zad\u00E1n\u00ED: dopl\u0148 i/y",
                "m\u011Bkk\u00E9 i",
                new[]
                {
                    "Zjisti, co za slovo to je",
                    "Pod\u00EDvej se na \u010De\u0161tinu",
                    "Zjisti vzor",
                    "Rozhodni i/y",
                },
                new[]
                {
                    "Z\u00E1mek je podstatn\u00E9 jm\u00E9no rodu mu\u017Esk\u00E9ho.",
                    "Pro mu\u017Esk\u00FD rod se koncovka \u0159\u00EDd\u00ED tvrd\u00FDmi vzory p\u00E1n, hrad, mu\u017E, stroj a m\u011Bkk\u00FDmi mu\u017E, stroj.",
                    "Z\u00E1mek m\u00E1 koncovku -ek, pat\u0159\u00ED ke vzoru \u201Ehrad\u201C (tvrd\u00E9mu).",
                    "Tvrd\u00E9 vzory maj\u00ED y (hrad-y, z\u00E1mk-y), proto se p\u00ED\u0161e z\u00E1mky.",
                }),
            Ex("m\u011Bkk\u00FD", "Zad\u00E1n\u00ED: dopl\u0148 \u011B/\u011B",
                "m\u011Bkk\u00FD",
                new[]
                {
                    "Zjisti, po kter\u00E9 souhl\u00E1sce p\u0159edch\u00E1z\u00ED",
                    "Zkontroluj, jestli je to obojetn\u00E1 souhl\u00E1ska",
                    "Rozhodni \u011B je nebo e",
                },
                new[]
                {
                    "\u011Ee p\u0159edch\u00E1z\u00ED m, po m se p\u00ED\u0161e \u011B.",
                    "M je souhl\u00E1ska, p\u0159ed n\u00ED se v \u010De\u0161tin\u011B p\u00ED\u0161e \u011B.",
                    "Slovo m\u011Bkk\u00FD se p\u00ED\u0161e s \u011B, ne s e.",
                }),
            Ex("v\u00FDjimka: \u010De\u0161tina", "Zad\u00E1n\u00ED: i/y ve slovech s v\u00FDjimkou",
                "v\u00FDjimkov\u00E1 slova maj\u00ED i po tvrd\u00FDch",
                new[]
                {
                    "Zjisti, jak\u00E9 souhl\u00E1sky jsou tvrd\u00E9",
                    "Zjisti, zda slovo nepat\u0159\u00ED mezi v\u00FDjimky",
                    "Zapamatuj si skupiny v\u00FDjimek",
                },
                new[]
                {
                    "Tvrd\u00E9 jsou h, ch, k, r a tak\u00E9 d, t, n (tvrd\u00E1 souhl\u00E1ska).",
                    "Po nich se obvykle p\u00ED\u0161e y, ale n\u011Bkter\u00E1 slova jsou v\u00FDjimkou a maj\u00ED i.",
                    "V\u00FDjimky jsou nap\u0159. vyjmenovan\u00E1 slova, ciz\u00ED slova, vlastn\u00ED jm\u00E9na - v nich p\u00ED\u0161eme i po tvrd\u00FDch souhl\u00E1sk\u00E1ch.",
                }),
        });
    }

    private static StepBank SlovniDruhy()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("rychl\u00FD", "Zad\u00E1n\u00ED: ur\u010Di slovn\u00ED druh",
                "p\u0159\u00EDdavn\u00E9 jm\u00E9no",
                new[]
                {
                    "Zjisti, jestli slovo ozna\u010Duje v\u011Bc, vlastnost nebo d\u011Bj",
                    "Zjisti, jestli se sklo\u0148uje nebo \u010Dasuje",
                    "Ur\u010Di druh",
                },
                new[]
                {
                    "Vlastnost (jak\u00FD je) ozna\u010Duj\u00ED p\u0159\u00EDdavn\u00E1 jm\u00E9na.",
                    "P\u0159\u00EDdavn\u00E9 jm\u00E9no se sklo\u0148uje (rychl\u00FD, rychl\u00E1, rychl\u00E9) a shoduje se s podstatn\u00FDm jm\u00E9nem.",
                    "Slovo rychl\u00FD je tedy p\u0159\u00EDdavn\u00E9 jm\u00E9no.",
                }),
            Ex("b\u011B\u017E\u00ED", "Zad\u00E1n\u00ED: ur\u010Di slovn\u00ED druh",
                "sloveso",
                new[]
                {
                    "Zjisti, jestli slovo ozna\u010Duje d\u011Bj nebo vlastnost",
                    "Zjisti, jestli se \u010Dasuje",
                    "Ur\u010Di druh",
                },
                new[]
                {
                    "D\u011Bj (co se d\u011Bje) ozna\u010Duj\u00ED slovesa.",
                    "Slovesa se \u010Dasuj\u00ED (b\u011B\u017E\u00EDm, b\u011B\u017E\u00ED\u0161...) a vyjad\u0159uj\u00ED osobu, \u010Das a zp\u016Fsob.",
                    "Slovo b\u011B\u017E\u00ED je sloveso.",
                }),
            Ex("v", "Zad\u00E1n\u00ED: ur\u010Di slovn\u00ED druh",
                "p\u0159\u00EDdavn\u00E9 jm\u00E9no? Ne - p\u0159edlo\u017Eka",
                new[]
                {
                    "Zjisti, jestli slovo m\u00E1 samo v\u00FDznam",
                    "Zjisti, jestli se poj\u00ED s jin\u00FDm slovem",
                    "Ur\u010Di druh",
                },
                new[]
                {
                    "P\u0159edlo\u017Eky samy o sob\u011B v\u00FDznam nemaj\u00ED, jen ukazuj\u00ED vztah (v, na, pod, u).",
                    "P\u0159edlo\u017Eka se v\u017Edy poj\u00ED se slovem, ke kter\u00E9mu pat\u0159\u00ED (v lese).",
                    "Slovo v je p\u0159edlo\u017Eka.",
                }),
        });
    }

    private static StepBank VetnaSkladba()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Petr \u010Dte knihu.", "Zad\u00E1n\u00ED: najdi podm\u011Bt a p\u0159\u00EDsudek",
                "podm\u011Bt: Petr, p\u0159\u00EDsudek: \u010Dte",
                new[]
                {
                    "Najdi sloveso ve v\u011Bt\u011B",
                    "Najdi, kdo d\u011Bj d\u011Bl\u00E1",
                    "Dopl\u0148 zbytek",
                },
                new[]
                {
                    "Sloveso je \u010Dte - vyjad\u0159uje d\u011Bj.",
                    "Kdo \u010Dte? Petr - to je podm\u011Bt.",
                    "Podm\u011Bt je Petr, p\u0159\u00EDsudek \u010Dte, p\u0159edm\u011Bt knihu.",
                }),
            Ex("D\u011Bti si hraj\u00ED na zahrad\u011B.", "Zad\u00E1n\u00ED: najdi podm\u011Bt a p\u0159\u00EDsudek",
                "podm\u011Bt: d\u011Bti, p\u0159\u00EDsudek: hraj\u00ED si",
                new[]
                {
                    "Najdi sloveso",
                    "Najdi, kdo d\u011Bj d\u011Bl\u00E1",
                    "Zjisti p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED",
                },
                new[]
                {
                    "Sloveso je hraj\u00ED si.",
                    "Kdo si hraje? D\u011Bti - podm\u011Bt.",
                    "Kde si hraj\u00ED? Na zahrad\u011B - p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED m\u00EDsta.",
                }),
        });
    }

    private static StepBank SlovniZasoba()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("d\u016Fm", "Zad\u00E1n\u00ED: najdi synonymum",
                "domov, staven\u00ED",
                new[]
                {
                    "Zjisti v\u00FDznam slova",
                    "Najdi slova se stejn\u00FDm v\u00FDznamem",
                    "Zkontroluj, jestli se hod\u00ED do v\u011Bty",
                },
                new[]
                {
                    "D\u016Fm je stavba k bydlen\u00ED.",
                    "Synonyma jsou slova se stejn\u00FDm nebo podobn\u00FDm v\u00FDznamem: domov, staven\u00ED, obydl\u00ED.",
                    "Synonymum mus\u00ED do v\u011Bty pasovat: \u201Ebydl\u00EDme v dom\u011B\u201C funguje stejn\u011B jako \u201Ebydl\u00EDme v domov\u011B\u201C.",
                }),
            Ex("sv\u011Btl\u00FD", "Zad\u00E1n\u00ED: najdi antonymum",
                "tmav\u00FD",
                new[]
                {
                    "Zjisti v\u00FDznam slova",
                    "Najdi slovo s opa\u010Dn\u00FDm v\u00FDznamem",
                    "Ov\u011B\u0159 opak",
                },
                new[]
                {
                    "Sv\u011Btl\u00FD znamen\u00E1, \u017Ee je tam hodn\u011B sv\u011Btla.",
                    "Opak je slovo, kter\u00E9 znamen\u00E1 \u017Ee je tam m\u00E1lo sv\u011Btla: tmav\u00FD.",
                    "Tmav\u00FD je prav\u00FD opak - a\u017E na jednu \u010D\u00E1st v\u011Bty nen\u00ED sv\u011Btlo.",
                }),
        });
    }

    private static StepBank Tvaroslovi()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("knihou", "Zad\u00E1n\u00ED: ur\u010Di p\u00E1d, \u010D\u00EDslo a rod",
                "7. p\u00E1d, jednotn\u00E9 \u010D\u00EDslo, \u017Eensk\u00FD rod",
                new[]
                {
                    "Najdi z\u00E1kladn\u00ED tvar",
                    "Zjisti rod",
                    "Zjisti \u010D\u00EDslo a p\u00E1d",
                },
                new[]
                {
                    "Z\u00E1kladn\u00ED tvar je kniha.",
                    "Kniha je \u017Eensk\u00FD rod (zakon\u010Den\u00E1 na -a).",
                    "Knihou = 7. p\u00E1d, jednotn\u00E9 \u010D\u00EDslo (s knihou).",
                }),
            Ex("s \u017E\u00E1ky", "Zad\u00E1n\u00ED: \u0159ekni \u010D\u00EDslo a p\u00E1d",
                "mno\u017En\u00E9 \u010D\u00EDslo, 7. p\u00E1d",
                new[]
                {
                    "Zjisti, jestli je jeden nebo v\u00EDc",
                    "Zjisti p\u00E1d podle p\u0159edlo\u017Eky",
                },
                new[]
                {
                    "\u017D\u00E1ky = v\u00EDc ne\u017E jeden \u017E\u00E1k, tak\u017Ee mno\u017En\u00E9 \u010D\u00EDslo.",
                    "P\u0159edlo\u017Eka s ukazuje 7. p\u00E1d (s k\u00FDm/\u010D\u00EDm).",
                }),
        });
    }

    private static StepBank Souveti()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Pr\u0161elo, tak\u017Ee jsme z\u016Fstali doma.", "Zad\u00E1n\u00ED: ur\u010Di, jestli je to souv\u011Bt\u00ED",
                "souv\u011Bt\u00ED (dv\u011B v\u011Bty)",
                new[]
                {
                    "Spo\u010D\u00EDtej slovesa",
                    "Zjisti, kolik je slovesn\u00FDch v\u011Bt",
                    "Ur\u010Di druh",
                },
                new[]
                {
                    "Slovesa: pr\u0161elo, z\u016Fstali - dv\u011B slovesa.",
                    "Ka\u017Ed\u00E9 sloveso m\u016F\u017Ee tvo\u0159it vlastn\u00ED v\u011Btu.",
                    "Jsou tu dv\u011B v\u011Bty spojen\u00E9 spojkou tak\u017Ee - je to souv\u011Bt\u00ED.",
                }),
            Ex("Pr\u0161elo, a proto jsme z\u016Fstali doma.", "Zad\u00E1n\u00ED: ur\u010Di pom\u011Br",
                "pom\u011Br p\u0159\u00ED\u010Dinn\u00FD",
                new[]
                {
                    "Najdi ob\u011B slovesn\u00E9 v\u011Bty",
                    "Zjisti, jak na sebe navazuj\u00ED",
                    "Ur\u010Di pom\u011Br",
                },
                new[]
                {
                    "Prv\u00ED v\u011Bta: pr\u0161elo. Druh\u00E1: z\u016Fstali jsme doma.",
                    "Prvn\u00ED v\u011Bta je p\u0159\u00ED\u010Dina, druh\u00E1 d\u016Fsledek.",
                    "Proto je pom\u011Br p\u0159\u00ED\u010Dinn\u00FD.",
                }),
        });
    }

    private static StepBank PravidlaPravopisu()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("sb\u011Bh", "Zad\u00E1n\u00ED: dopl\u0148 p\u0159edponu s-/z-",
                "s- = dohromady, z- = zm\u011Bna",
                new[]
                {
                    "Zjisti v\u00FDznam p\u0159edpony",
                    "P\u0159i\u0159a\u010F spr\u00E1vn\u00FD v\u00FDznam",
                    "Ov\u011B\u0159 p\u0159\u00EDkladem",
                },
                new[]
                {
                    "P\u0159edpona s- znamen\u00E1 dohromady nebo shora dol\u016F (sjet se, sb\u011Bh).",
                    "P\u0159edpona z- znamen\u00E1 zm\u011Bna nebo sm\u011Br ven (zm\u011Bnit, z\u016Fstat).",
                    "Sb\u011Bh = dohromady (s-), zm\u011Bna = zm\u011Bna (z-).",
                }),
            Ex("Pr\u0161elo a foukalo.", "Zad\u00E1n\u00ED: p\u00ED\u0161e se \u010D\u00E1rka p\u0159ed \u201Ea\u201C v souv\u011Bt\u00ED?",
                "ne, pokud nen\u00ED \u010D\u00E1rka v\u00FDznamov\u00E1",
                new[]
                {
                    "Najdi, jestli spojka a spojuje v\u011Bty rovnocenn\u011B",
                    "Zjisti, jestli v\u011Bty nemaj\u00ED sv\u016Fj vlastn\u00ED p\u0159\u00EDsudek",
                    "Rozhodni \u010D\u00E1rku",
                },
                new[]
                {
                    "Spojka a spojuje v\u011Bty pom\u011Bru slu\u010Dovac\u00EDm.",
                    "V pom\u011Bru slu\u010Dovac\u00EDm se \u010D\u00E1rka p\u0159ed a nep\u00ED\u0161e (\u201Epr\u0161elo a foukalo\u201C).",
                    "V jin\u00FDch pom\u011Brech (odporovac\u00ED) se \u010D\u00E1rka p\u00ED\u0161e: \u201Epr\u0161elo, ale nefoukalo\u201C.",
                }),
        });
    }

    private static StepBank LiterarniTeorie()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("\u201EHory jsou modr\u00E9.\u201C", "Zad\u00E1n\u00ED: ur\u010Di, jestli je v\u011Bta metafora",
                "ne, je to p\u0159irovn\u00E1n\u00ED/obraz",
                new[]
                {
                    "Zjisti, jestli jsou slova pou\u017Eit\u00E1 doslovn\u011B",
                    "Zjisti, jestli se srovn\u00E1vaj\u00ED dv\u011B v\u011Bci",
                    "Ur\u010Di prost\u0159edek",
                },
                new[]
                {
                    "Doslovn\u011B nejsou hory modr\u00E9 - je to obraz.",
                    "Obraz p\u0159en\u00E1\u0161\u00ED vlastnost z jed\u00E9 v\u011Bci na druhou.",
                    "Jde o metaforu/b\u00E1snick\u00FD obraz - v b\u00E1sni se s n\u00EDm pracuje jako s obrazem.",
                }),
            Ex("epika", "Zad\u00E1n\u00ED: vysv\u011Btli, co je epika",
                "literatura s d\u011Bjem",
                new[]
                {
                    "Zjisti, jestli m\u00E1 text d\u011Bj",
                    "Za\u0159a\u010F do druhu",
                    "Uve\u010F p\u0159\u00EDklad",
                },
                new[]
                {
                    "Epika vypr\u00E1v\u00ED p\u0159\u00EDb\u011Bh - m\u00E1 d\u011Bj a postavy.",
                    "Epika je tedy liter\u00E1rn\u00ED druh, kter\u00FD m\u00E1 d\u011Bj.",
                    "P\u0159\u00EDkladem je poh\u00E1dka, pov\u00EDdka nebo rom\u00E1n.",
                }),
        });
    }

    private static StepBank SlovesneTridy()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("n\u00E9st", "Zad\u00E1n\u00ED: za\u0159a\u010F sloveso do slovesn\u00E9 t\u0159\u00EDdy",
                "5. t\u0159\u00EDda",
                new[]
                {
                    "Najdi koncovku infinitivu",
                    "P\u0159i\u0159a\u010F koncovku k t\u0159\u00EDd\u011B",
                    "Ov\u011B\u0159 p\u0159\u00EDkladem",
                },
                new[]
                {
                    "Infinitiv n\u00E9st kon\u010D\u00ED na -st.",
                    "Koncovka -st pat\u0159\u00ED do 5. t\u0159\u00EDdy (nese, nesou).",
                    "Podle koncovky n\u00E9st = nese - je to 5. t\u0159\u00EDda.",
                }),
            Ex("ps\u00E1t", "Zad\u00E1n\u00ED: za\u0159a\u010F sloveso do slovesn\u00E9 t\u0159\u00EDdy",
                "3. t\u0159\u00EDda",
                new[]
                {
                    "Najdi koncovku infinitivu",
                    "Pod\u00EDvej se na 3. osobu",
                    "Ur\u010Di t\u0159\u00EDdu",
                },
                new[]
                {
                    "Infinitiv ps\u00E1t m\u00E1 dlouhou samohl\u00E1sku a koncovku -t.",
                    "3. osoba je p\u00ED\u0161e (p\u00ED\u0161u, p\u00ED\u0161e\u0161).",
                    "Podle 3. osoby p\u00ED\u0161e (zakon\u010Den\u00E9 na -e) pat\u0159\u00ED ps\u00E1t do 3. t\u0159\u00EDdy.",
                }),
        });
    }

    private static StepBank VetneCleny()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Bratr p\u00ED\u0161e dopis.", "Zad\u00E1n\u00ED: ur\u010Di v\u011Btn\u00E9 \u010Dleny",
                "podm\u011Bt: bratr, p\u0159\u00EDsudek: p\u00ED\u0161e, p\u0159edm\u011Bt: dopis",
                new[]
                {
                    "Najdi sloveso",
                    "Najdi podm\u011Bt",
                    "Najdi p\u0159edm\u011Bt",
                },
                new[]
                {
                    "Sloveso: p\u00ED\u0161e.",
                    "Kdo p\u00ED\u0161e? Bratr - podm\u011Bt.",
                    "Co p\u00ED\u0161e? Dopis - p\u0159edm\u011Bt (pt\u00E1me se 4. p\u00E1dem).",
                }),
            Ex("Ve\u010Der jsem u\u010Dil.", "Zad\u00E1n\u00ED: ur\u010Di p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED",
                "\u010Dasu: ve\u010Der",
                new[]
                {
                    "Najdi sloveso",
                    "Ptej se na okolnosti",
                    "Ur\u010Di druh p\u0159\u00EDslove\u010Dn\u00E9ho ur\u010Den\u00ED",
                },
                new[]
                {
                    "Sloveso: u\u010Dil jsem.",
                    "Kdy jsem u\u010Dil? Ve\u010Der - pt\u00E1me se na \u010Das.",
                    "Ve\u010Der je p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED \u010Dasu.",
                }),
        });
    }

    private static StepBank PravopisnaCviceni()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("p\u0159i\u0161el pozd\u011B", "Zad\u00E1n\u00ED: oprav pravopisnou chybu",
                "p\u0159i\u0161el pozd\u011B (spr\u00E1vn\u011B)",
                new[]
                {
                    "Najdi chybn\u00E9 slovo",
                    "Zjisti spr\u00E1vn\u00FD pravopis",
                    "Oprav a od\u016Fvodni",
                },
                new[]
                {
                    "\u201Epozd\u011B\u201C je napsan\u00E9 \u0161patn\u011B - spr\u00E1vn\u011B je pozd\u011B s \u011B.",
                    "Pozd\u011B pat\u0159\u00ED k p\u0159\u00EDdavn\u00E9mu jm\u00E9nu pozdn\u00ED, s \u011B.",
                    "Spr\u00E1vn\u011B: p\u0159i\u0161el pozd\u011B (s \u011B po z).",
                }),
            Ex("\u0159eka\u0165 \u2013 \u0159\u00EDkat", "Zad\u00E1n\u00ED: vyber spr\u00E1vn\u00FD tvar",
                "\u0159\u00EDkat",
                new[]
                {
                    "Zjisti, jestli je slovo infinitiv",
                    "Zjisti spr\u00E1vn\u00FD pravopis",
                },
                new[]
                {
                    "Infinitiv kon\u010D\u00ED na -t, v \u010De\u0161tin\u011B se p\u00ED\u0161e s dlouh\u00FDm \u00CD.",
                    "\u0158\u00EDkat (s \u00CD) je spr\u00E1vn\u011B.",
                }),
        });
    }

    private static StepBank PodstatnaJmena()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("m\u011Bsto", "Zad\u00E1n\u00ED: ur\u010Di rod, \u010D\u00EDslo a vzor",
                "st\u0159edn\u00ED rod, jednotn\u00E9 \u010D\u00EDslo, vzor m\u011Bsto",
                new[]
                {
                    "Zjisti rod podle koncovky",
                    "Zjisti \u010D\u00EDslo",
                    "Najdi vzor",
                },
                new[]
                {
                    "M\u011Bsto kon\u010D\u00ED na -o, tak\u017Ee st\u0159edn\u00ED rod.",
                    "M\u011Bsto je jeden objekt - jednotn\u00E9 \u010D\u00EDslo.",
                    "St\u0159edn\u00ED rod zakon\u010Den\u00FD na -o se sklo\u0148uje podle vzoru m\u011Bsto.",
                }),
            Ex("\u017Eena", "Zad\u00E1n\u00ED: ur\u010Di vzor",
                "\u017Eena",
                new[]
                {
                    "Zjisti rod",
                    "Zjisti koncovku",
                    "Najdi vzor",
                },
                new[]
                {
                    "\u017Dena je \u017Eensk\u00FD rod.",
                    "Kon\u010D\u00ED na -a.",
                    "\u017Densk\u00FD rod na -a se sklo\u0148uje podle vzoru \u017Eena.",
                }),
        });
    }
}
