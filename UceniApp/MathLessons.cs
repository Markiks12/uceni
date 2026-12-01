using System;
using System.Drawing;

/// <summary>
/// Ucebni obsah matematiky pro 9. tridu: rovnice, procenta, vyrazy, mocniny
/// a odmocniny, funkce, geometrie, podobnost, Pythagorova veta a statistika.
/// </summary>
public static class MathLessons
{
    private static QuizQuestion Q(string prompt, string[] options, string explain)
    {
        return new QuizQuestion(prompt, options, 0, explain);
    }

    // ---- 1) Linearni rovnice -------------------------------------------

    public static LessonTopic Rovnice()
    {
        return new LessonTopic(
            "Line\u00E1rn\u00ED rovnice",
            "Rovnice o jedn\u00E9 nezn\u00E1m\u00E9, \u00FApravy a zkou\u0161ka",
            "Tip: rovnice je jako v\u00E1hy - kdy\u017E d\u011Bl\u00E1\u0161 n\u011Bco na jedn\u00E9 stran\u011B, mus\u00ED\u0161 ud\u011Blat tot\u00E9\u017E na druh\u00E9.",
            new[]
            {
                "Co je rovnice",
                "\u00DApravy rovnice",
                "V\u00FDpo\u010Det nezn\u00E1m\u00E9",
                "N\u00E1soben\u00ED a d\u011Blen\u00ED",
                "Zkou\u0161ka",
                "Rovnice se zlomky",
            },
            new[]
            {
                "Rovnice je z\u00E1pis, \u017Ee dv\u011B strany se rovnaj\u00ED. P\u0159\u00EDklad: 2x + 3 = 11. Nezn\u00E1m\u00E1 je x.",
                "P\u0159i\u010Dteme nebo ode\u010Dteme stejn\u00E9 \u010D\u00EDslo na obou stran\u00E1ch. Rovnice z\u016Fstane platn\u00E1 - jako v\u00E1hy v rovnov\u00E1ze.",
                "Nezn\u00E1mou nech\u00E1me na jedn\u00E9 stran\u011B, \u010D\u00EDsla p\u0159esuneme na druhou. U 2x + 3 = 11 ode\u010Dteme 3 a dostaneme 2x = 8.",
                "Kdy\u017E je u nezn\u00E1m\u00E9 n\u00E1sobek, vyd\u011Bl\u00EDme ob\u011B strany t\u00EDmto \u010D\u00EDslem. 2x = 8, x = 4.",
                "Zkou\u0161ka: dosad\u00EDme v\u00FDsledek do p\u016Fvodn\u00ED rovnice. 2 \u00B7 4 + 3 = 11, tak\u017Ee rovnice plat\u00ED.",
                "Ve zlomc\u00EDch se nejd\u0159\u00EDv zbav\u00EDme jmenovatel\u016F - celou rovnici vyn\u00E1sob\u00EDme spole\u010Dn\u00FDm jmenovatelem.",
            },
            RovniceBank(),
            TopicColors.Top(0), TopicColors.Bottom(0), true);
    }

    public static QuizQuestion[] RovniceBank()
    {
        return new QuizQuestion[]
        {
            Q("Vy\u0159e\u0161 rovnici x + 5 = 12.",
                new[] { "x = 7", "x = 17", "x = 5" },
                "Od obou stran ode\u010Dteme 5: x = 12 - 5 = 7."),
            Q("Vy\u0159e\u0161 rovnici 3x = 21.",
                new[] { "x = 7", "x = 18", "x = 24" },
                "Ob\u011B strany vyd\u011Bl\u00EDme 3: x = 21 : 3 = 7."),
            Q("Vy\u0159e\u0161 rovnici 2x + 3 = 11.",
                new[] { "x = 4", "x = 7", "x = 5" },
                "Nejprve ode\u010Dteme 3: 2x = 8, potom d\u011Bl\u00EDme 2: x = 4."),
            Q("Vy\u0159e\u0161 rovnici 4x - 4 = 12.",
                new[] { "x = 4", "x = 2", "x = 16" },
                "P\u0159i\u010Dteme 4: 4x = 16, d\u011Bl\u00EDme 4: x = 4."),
            Q("Vy\u0159e\u0161 rovnici x/2 = 6.",
                new[] { "x = 12", "x = 3", "x = 8" },
                "Ob\u011B strany vyn\u00E1sob\u00EDme 2: x = 12."),
            Q("Co ud\u011Bl\u00E1me, kdy\u017E p\u0159i\u010Dteme 4 k ob\u011Bma stran\u00E1m rovnice?",
                new[] { "Rovnice z\u016Fstane platn\u00E1", "Rovnice p\u0159estane platit", "Zm\u011Bn\u00ED se nezn\u00E1m\u00E1" },
                "Ob\u011B strany se zv\u011Bt\u0161\u00ED stejn\u011B, tak\u017Ee rovnost plat\u00ED d\u00E1l."),
            Q("Jak vypad\u00E1 spr\u00E1vn\u00E1 zkou\u0161ka u rovnice 2x + 3 = 11 pro x = 4?",
                new[] { "2 \u00B7 4 + 3 = 11", "2 \u00B7 3 + 4 = 11", "2 + 4 + 3 = 11" },
                "Do p\u016Fvodn\u00ED rovnice dosad\u00EDme v\u00FDsledek: 2 \u00B7 4 + 3 = 11, co\u017E plat\u00ED."),
            Q("Vy\u0159e\u0161 rovnici 5x + 10 = 35.",
                new[] { "x = 5", "x = 9", "x = 25" },
                "Ode\u010Dteme 10: 5x = 25, d\u011Bl\u00EDme 5: x = 5."),
            Q("Rovnice 2x = -8 m\u00E1 \u0159e\u0161en\u00ED:",
                new[] { "x = -4", "x = 4", "x = -16" },
                "D\u011Bl\u00EDme 2: x = -8 : 2 = -4."),
            Q("Kolik je x v rovnici x - 7 = -2?",
                new[] { "x = 5", "x = -9", "x = 9" },
                "P\u0159i\u010Dteme 7: x = -2 + 7 = 5."),
            Q("Vy\u0159e\u0161 rovnici 3(x + 2) = 15.",
                new[] { "x = 3", "x = 7", "x = 1" },
                "Vyd\u011Bl\u00EDme 3: x + 2 = 5, ode\u010Dteme 2: x = 3."),
            Q("Rovnice 6x = 0 m\u00E1 \u0159e\u0161en\u00ED:",
                new[] { "x = 0", "x = 6", "\u017D\u00E1dn\u00E9 \u0159e\u0161en\u00ED" },
                "Nula d\u011Blen\u00E1 \u010D\u00EDmkoliv je nula, tak\u017Ee x = 0."),
            Q("Vy\u0159e\u0161 rovnici 10 - x = 4.",
                new[] { "x = 6", "x = 14", "x = -6" },
                "P\u0159esuneme: -x = 4 - 10 = -6, tak\u017Ee x = 6."),
            Q("Kdy rovnice nem\u00E1 \u0159e\u0161en\u00ED?",
                new[] { "Kdy\u017E po \u00FAprav\u00E1ch vyjde nepravdiv\u00FD v\u00FDrok, nap\u0159. 3 = 5", "Kdy\u017E je x z\u00E1porn\u00E9", "Kdy\u017E je v rovnici zlomek" },
                "Nap\u0159. 2x + 1 = 2x + 4 po \u00FAprav\u011B d\u00E1 1 = 4, co\u017E nen\u00ED pravda, proto nem\u00E1 \u0159e\u0161en\u00ED."),
            Q("Jak\u00FD krok je spr\u00E1vn\u00FD p\u0159i \u0159e\u0161en\u00ED rovnice 2x + 3 = 11 jako prvn\u00ED?",
                new[] { "Ode\u010D\u00EDst 3 na obou stran\u00E1ch", "Vyd\u011Blit 11 dvojkou", "P\u0159i\u010D\u00EDst 2 na obou stran\u00E1ch" },
                "Nejd\u0159\u00EDv se zbav\u00EDme s\u010D\u00EDtance 3, teprve potom d\u011Bl\u00EDme n\u00E1sobkem."),
Q("Vy\u0159e\u0161 rovnici 5(x - 2) = 3x + 8.",
    new[] { "x = 9", "x = 3", "x = 7" },
    "Rozn\u00E1sob\u00EDme: 5x - 10 = 3x + 8. Ode\u010Dteme 3x: 2x - 10 = 8. P\u0159i\u010Dteme 10: 2x = 18, tak\u017Ee x = 9."),
Q("Vy\u0159e\u0161 rovnici x/3 + 2 = 5.",
    new[] { "x = 9", "x = 15", "x = 3" },
    "Ode\u010Dteme 2: x/3 = 3. Vyn\u00E1sob\u00EDme 3: x = 9."),
Q("Rovnice 2x + 3 = 2x + 7 m\u00E1 kolik \u0159e\u0161en\u00ED?",
    new[] { "\u017D\u00E1dn\u00E9", "Pr\u00E1v\u011B jedno", "Nekone\u010Dn\u011B mnoho" },
    "Po ode\u010Dten\u00ED 2x vyjde 3 = 7, co\u017E nen\u00ED pravda. Rovnice proto nem\u00E1 \u017E\u00E1dn\u00E9 \u0159e\u0161en\u00ED."),
Q("Vy\u0159e\u0161 rovnici 0,5x + 4 = 7.",
    new[] { "x = 6", "x = 3", "x = 14" },
    "Ode\u010Dteme 4: 0,5x = 3. Vyn\u00E1sob\u00EDme 2: x = 6."),
Q("Vy\u0159e\u0161 rovnici 7 - 2x = 1.",
    new[] { "x = 3", "x = 4", "x = 8" },
    "P\u0159esuneme: -2x = 1 - 7 = -6. Vyd\u011Bl\u00EDme -2: x = 3."),
Q("Vy\u0159e\u0161 rovnici -3(x + 1) = 6.",
    new[] { "x = -3", "x = 3", "x = -1" },
    "Vyd\u011Bl\u00EDme -3: x + 1 = -2. Ode\u010Dteme 1: x = -3."),
Q("Vy\u0159e\u0161 rovnici (x + 1)/2 = (x - 1)/3.",
    new[] { "x = -5", "x = 5", "x = 1" },
    "Vyn\u00E1sob\u00EDme 6: 3(x + 1) = 2(x - 1). Rozn\u00E1sob\u00EDme: 3x + 3 = 2x - 2. Ode\u010Dteme 2x: x + 3 = -2, tak\u017Ee x = -5."),

        };
    }

    // ---- 2) Procenta ---------------------------------------------------

    public static LessonTopic Procenta()
    {
        return new LessonTopic(
            "Procenta",
            "V\u00FDpo\u010Det \u010D\u00E1sti, z\u00E1kladu, slev a \u00FArok\u016F",
            "Tip: jedno procento znamen\u00E1 jedna setina. Sto procent je cel\u00FD z\u00E1klad - celek.",
            new[]
            {
                "Co zna\u010D\u00ED procento",
                "V\u00FDpo\u010Det procent",
                "Z\u00E1klad a \u010D\u00E1st",
                "Sleva",
                "Nav\u00FD\u0161en\u00ED ceny",
                "\u00DAroky",
            },
            new[]
            {
                "Procento je \u010D\u00E1st z celku. Zna\u010D\u00ED se %. 1 % = 1/100 = 0,01. 25 % = 0,25.",
                "Procentov\u00E1 \u010D\u00E1st = z\u00E1klad \u00B7 po\u010Det procent : 100. Nap\u0159. 30 % ze 200 = 200 \u00B7 30 : 100.",
                "Z\u00E1klad je celek (100 %). \u010C\u00E1st je \u010D\u00E1st tohoto celku. Kdy\u017E zn\u00E1me \u010D\u00E1st i po\u010Det procent, z\u00E1klad dopo\u010D\u00EDt\u00E1me d\u011Blen\u00EDm.",
                "Sleva 20 % znamen\u00E1, \u017Ee cena klesne o 20 %. Zaplat\u00EDme 80 % z p\u016Fvodn\u00ED ceny.",
                "Zdra\u017Een\u00ED o 10 % znamen\u00E1, \u017Ee k cen\u011B p\u0159ipo\u010Dteme jej\u00EDch 10 %, tedy plat\u00EDme 110 %.",
                "\u00DArok je \u010D\u00E1st z vlo\u017Een\u00E9 nebo p\u016Fj\u010Den\u00E9 \u010D\u00E1stky za ur\u010Ditou dobu, obvykle za rok.",
            },
            ProcentaBank(),
            TopicColors.Top(1), TopicColors.Bottom(1), true);
    }

    public static QuizQuestion[] ProcentaBank()
    {
        return new QuizQuestion[]
        {
            Q("Kolik je 10 % z 200?",
                new[] { "20", "2", "200" },
                "10 % = 0,1. 200 \u00B7 0,1 = 20."),
            Q("Kolik je 50 % ze 80?",
                new[] { "40", "8", "160" },
                "50 % je polovina: 80 : 2 = 40."),
            Q("Kolik je 25 % ze 400?",
                new[] { "100", "25", "200" },
                "25 % = 0,25. 400 \u00B7 0,25 = 100."),
            Q("Kolik je 1 % z 750?",
                new[] { "7,5", "75", "0,75" },
                "1 % = 0,01. 750 \u00B7 0,01 = 7,5."),
            Q("Cena 500 K\u010D se slevou 20 %. Kolik zaplat\u00EDme?",
                new[] { "400 K\u010D", "480 K\u010D", "300 K\u010D" },
                "Sleva je 100 K\u010D, zaplat\u00EDme 500 - 100 = 400 K\u010D."),
            Q("V\u00FDrobek za 300 K\u010D zdra\u017E\u00ED o 10 %. Jak\u00E1 je nov\u00E1 cena?",
                new[] { "330 K\u010D", "310 K\u010D", "360 K\u010D" },
                "10 % z 300 = 30 K\u010D, nov\u00E1 cena je 300 + 30 = 330 K\u010D."),
            Q("Kolik procent je 30 z celku 150?",
                new[] { "20 %", "30 %", "5 %" },
                "30 : 150 \u00B7 100 = 20 %."),
            Q("Kolik procent je 40 ze 200?",
                new[] { "20 %", "40 %", "25 %" },
                "40 : 200 \u00B7 100 = 20 %."),
            Q("Z\u00E1klad je 100 %, \u010D\u00E1st je 15. Kolik je to procent?",
                new[] { "15 %", "1,5 %", "150 %" },
                "15 ze 100 je p\u0159\u00EDmo 15 %."),
            Q("Cena 250 K\u010D se sni\u017Eu\u00ED o 10 %. Kolik zaplat\u00EDme?",
                new[] { "225 K\u010D", "240 K\u010D", "275 K\u010D" },
                "10 % z 250 = 25 K\u010D, zaplat\u00EDme 250 - 25 = 225 K\u010D."),
            Q("Kolik je 100 % z \u010D\u00EDsla 64?",
                new[] { "64", "6,4", "0,64" },
                "100 % je cel\u00FD z\u00E1klad - \u010D\u00EDslo samotn\u00E9."),
            Q("Kolik je 75 % z \u010D\u00EDsla 80?",
                new[] { "60", "40", "75" },
                "75 % = 0,75. 80 \u00B7 0,75 = 60."),
            Q("Kdy\u017E zaplat\u00EDme slevu 30 %, jak\u00E1 \u010D\u00E1st ceny zb\u00FDv\u00E1?",
                new[] { "70 %", "30 %", "130 %" },
                "100 % - 30 % = 70 % p\u016Fvodn\u00ED ceny."),
            Q("Kolik je 5 % z 1200?",
                new[] { "60", "600", "12" },
                "5 % = 0,05. 1200 \u00B7 0,05 = 60."),
            Q("\u00DArok 3 % ro\u010Dn\u011B z 10 000 K\u010D je za rok:",
                new[] { "300 K\u010D", "30 K\u010D", "1000 K\u010D" },
                "3 % z 10 000 = 10 000 \u00B7 0,03 = 300 K\u010D."),
            Q("Kolik je 200 % z 50?",
                new[] { "100", "50", "25" },
                "200 % = dvojn\u00E1sobek: 50 \u00B7 2 = 100."),
            Q("Kolik je 0,5 % z 1000?",
                new[] { "5", "50", "0,5" },
                "0,5 % = 0,005. 1000 \u00B7 0,005 = 5."),
Q("Cena 800 K\u010D se zv\u00FD\u0161\u00ED o 15 %. Kolik stoj\u00ED po zdra\u017Een\u00ED?",
    new[] { "920 K\u010D", "880 K\u010D", "120 K\u010D" },
    "15 % z 800 = 120. Nov\u00E1 cena je 800 + 120 = 920 K\u010D."),
Q("Z 250 \u017E\u00E1k\u016F jich 60 % chod\u00ED do krou\u017Eku. Kolik \u017E\u00E1k\u016F ho nenav\u0161t\u011Bvuje?",
    new[] { "100", "150", "60" },
    "60 % z 250 = 150, kte\u0159\u00ED chod\u00ED. Zb\u00FDv\u00E1 250 - 150 = 100."),
Q("Cena klesla z 500 K\u010D na 400 K\u010D. O kolik procent \u0161la dol\u016F?",
    new[] { "20 %", "25 %", "100 %" },
    "Zm\u011Bna je 100 K\u010D. 100/500 = 0,2, tj. 20 %."),
Q("Kolik je 1 promile z 4000?",
    new[] { "4", "40", "400" },
    "Promile je tis\u00EDcina: 4000 / 1000 = 4."),
Q("Jak\u00E9 \u010D\u00EDslo je 150 % z 60?",
    new[] { "90", "40", "210" },
    "150/100 \u00B7 60 = 1,5 \u00B7 60 = 90."),

        };
    }

    // ---- 3) Vyrazy a vzorce --------------------------------------------

    public static LessonTopic Vyrazy()
    {
        return new LessonTopic(
            "V\u00FDrazy a vzorce",
            "Slovn\u00ED v\u00FDrazy, vzorce a rozklad na sou\u010Din",
            "Tip: vzorce (a + b)\u00B2 a a\u00B2 - b\u00B2 pom\u00E1haj\u00ED po\u010D\u00EDtat rychleji - nau\u010D se je a pozn\u00E1vej v p\u0159\u00EDkladech.",
            new[]
            {
                "Slovn\u00ED v\u00FDraz",
                "\u00DAprava v\u00FDraz\u016F",
                "(a + b)\u00B2",
                "(a - b)\u00B2",
                "a\u00B2 - b\u00B2",
                "Vyt\u00FDk\u00E1n\u00ED",
            },
            new[]
            {
                "V\u00FDraz se skl\u00E1d\u00E1 z \u010D\u00EDsel, prom\u011Bnn\u00FDch a po\u010Detn\u00EDch operac\u00ED. Nap\u0159. 2x + 5 je v\u00FDraz.",
                "S\u010D\u00EDtance se stejn\u00FDm p\u00EDsmenem m\u016F\u017Eeme s\u010D\u00EDtat: 3x + 4x = 7x. Jin\u00E9 s\u010D\u00EDtance z\u016Fstanou odd\u011Blen\u00E9.",
                "(a + b)\u00B2 = a\u00B2 + 2ab + b\u00B2. Druh\u00E1 mocnina sou\u010Dtu m\u00E1 t\u0159i \u010Dleny a prost\u0159edn\u00ED je dvojn\u00E1sobek sou\u010Dinu.",
                "(a - b)\u00B2 = a\u00B2 - 2ab + b\u00B2. Prost\u0159edn\u00ED \u010Dlen je z\u00E1porn\u00FD, ale posledn\u00ED b\u00B2 je v\u017Edy kladn\u00E9.",
                "a\u00B2 - b\u00B2 = (a + b)(a - b). Rozd\u00EDl dvou mocnin se rozlo\u017E\u00ED na sou\u010Din sou\u010Dtu a rozd\u00EDlu.",
                "Spole\u010Dn\u00FD \u010Dinitel se vyt\u00FDk\u00E1 p\u0159ed z\u00E1vorku. 4x + 8 = 4(x + 2).",
            },
            VyrazyBank(),
            TopicColors.Top(2), TopicColors.Bottom(2), true);
    }

    public static QuizQuestion[] VyrazyBank()
    {
        return new QuizQuestion[]
        {
            Q("Zjednodu\u0161: 3x + 4x.",
                new[] { "7x", "12x", "7x\u00B2" },
                "S\u010D\u00EDtance se stejn\u00FDm p\u00EDsmenem s\u010D\u00EDt\u00E1me: 3 + 4 = 7, tak\u017Ee 7x."),
            Q("Zjednodu\u0161: 5a + 2b + 3a.",
                new[] { "8a + 2b", "10ab", "5a + 5b" },
                "Se\u010Dteme jen stejnou prom\u011Bnnou: 5a + 3a = 8a, b z\u016Fstane. V\u00FDsledek 8a + 2b."),
            Q("Rozvi\u0148 (a + b)\u00B2.",
                new[] { "a\u00B2 + 2ab + b\u00B2", "a\u00B2 + b\u00B2", "a\u00B2 + ab + b\u00B2" },
                "Vzorec pro sou\u010Det ve druh\u00E9 mocnin\u011B: a\u00B2 + 2ab + b\u00B2."),
            Q("Rozvi\u0148 (a - b)\u00B2.",
                new[] { "a\u00B2 - 2ab + b\u00B2", "a\u00B2 - b\u00B2", "a\u00B2 + 2ab + b\u00B2" },
                "Vzorec pro rozd\u00EDl ve druh\u00E9 mocnin\u011B: a\u00B2 - 2ab + b\u00B2."),
            Q("Rozlo\u017E a\u00B2 - b\u00B2.",
                new[] { "(a + b)(a - b)", "(a - b)\u00B2", "(a + b)\u00B2" },
                "Rozd\u00EDl dvou mocnin: a\u00B2 - b\u00B2 = (a + b)(a - b)."),
            Q("Kolik je (x + 3)\u00B2?",
                new[] { "x\u00B2 + 6x + 9", "x\u00B2 + 9", "x\u00B2 + 3x + 9" },
                "a = x, b = 3: x\u00B2 + 2 \u00B7 x \u00B7 3 + 9 = x\u00B2 + 6x + 9."),
            Q("Vytkni spole\u010Dn\u00FD \u010Dinitel: 4x + 8.",
                new[] { "4(x + 2)", "2(2x + 4)", "8(x + 1)" },
                "Oba \u010Dleny maj\u00ED \u010Dinitele 4: 4x + 8 = 4(x + 2)."),
            Q("Jak\u00FD je v\u00FDsledek 2x \u00B7 3x?",
                new[] { "6x\u00B2", "6x", "5x\u00B2" },
                "\u010C\u00EDsla n\u00E1sob\u00EDme (2 \u00B7 3) a p\u00EDsmena s\u010D\u00EDt\u00E1me v exponentu: x \u00B7 x = x\u00B2."),
            Q("Kolik je (x - 2)\u00B2?",
                new[] { "x\u00B2 - 4x + 4", "x\u00B2 - 4", "x\u00B2 + 4x + 4" },
                "a = x, b = 2: x\u00B2 - 2 \u00B7 x \u00B7 2 + 4 = x\u00B2 - 4x + 4."),
            Q("Rozlo\u017E x\u00B2 - 9.",
                new[] { "(x + 3)(x - 3)", "(x - 3)\u00B2", "(x + 9)(x - 1)" },
                "9 = 3\u00B2, tak\u017Ee x\u00B2 - 9 = (x + 3)(x - 3)."),
            Q("Zjednodu\u0161: 2(x + 4) + 3x.",
                new[] { "5x + 8", "5x + 4", "2x + 12" },
                "Rozn\u00E1sob\u00EDme: 2x + 8 + 3x = 5x + 8."),
            Q("Kolik je (2x + 1)\u00B2?",
                new[] { "4x\u00B2 + 4x + 1", "2x\u00B2 + 1", "4x\u00B2 + 1" },
                "a = 2x, b = 1: 4x\u00B2 + 2 \u00B7 2x \u00B7 1 + 1 = 4x\u00B2 + 4x + 1."),
            Q("Vytkni \u010Dinitel: 6a + 9b.",
                new[] { "3(2a + 3b)", "6(a + 3b)", "9(2a + b)" },
                "Spole\u010Dn\u00FD d\u011Blitel 6 a 9 je 3: 6a + 9b = 3(2a + 3b)."),
            Q("Kolik je x \u00B7 x \u00B7 x?",
                new[] { "x\u00B3", "3x", "x\u00B2" },
                "Sou\u010Din t\u0159\u00ED stejnych \u010Dinitel\u016F je x na t\u0159et\u00ED."),
            Q("Zjednodu\u0161: 7y - 2y.",
                new[] { "5y", "9y", "5y\u00B2" },
                "Ode\u010Dteme koeficienty: 7 - 2 = 5, v\u00FDsledek 5y."),
        };
    }

    // ---- 4) Mocniny a odmocniny -----------------------------------------

    public static LessonTopic Mocniny()
    {
        return new LessonTopic(
            "Mocniny a odmocniny",
            "Druh\u00E1 mocnina, odmocnina, pravidla po\u010D\u00EDt\u00E1n\u00ED",
            "Tip: odmocnina je opak mocniny. Kdy\u017E 4\u00B2 = 16, pak odmocnina ze 16 je 4.",
            new[]
            {
                "Druh\u00E1 mocnina",
                "Odmocnina",
                "Z\u00E1porn\u00E1 \u010D\u00EDsla",
                "Mocniny deseti",
                "N\u00E1soben\u00ED mocnin",
                "D\u011Blen\u00ED mocnin",
            },
            new[]
            {
                "Druh\u00E1 mocnina \u010D\u00EDsla a je a \u00B7 a, zna\u010D\u00ED se a\u00B2. Nap\u0159. 5\u00B2 = 25.",
                "Odmocnina z \u010D\u00EDsla a je \u010D\u00EDslo, kter\u00E9 po umocn\u011Bn\u00ED na druhou d\u00E1 a. Odmocnina z 49 je 7.",
                "Z\u00E1porn\u00E1 \u010D\u00EDsla umoc\u0148ujeme stejn\u011B: (-3)\u00B2 = 9. Mocnina z\u00E1porn\u00E9ho \u010D\u00EDsla je kladn\u00E1.",
                "10\u00B2 = 100, 10\u00B3 = 1000. Mocniny deseti pom\u00E1haj\u00ED s velk\u00FDmi \u010D\u00EDsly.",
                "P\u0159i n\u00E1soben\u00ED mocnin se stejn\u00FDm z\u00E1kladem se exponenty s\u010D\u00EDtaj\u00ED: a\u00B2 \u00B7 a\u00B3 = a\u2075.",
                "P\u0159i d\u011Blen\u00ED mocnin se stejn\u00FDm z\u00E1kladem se exponenty ode\u010D\u00EDtaj\u00ED: a\u2075 : a\u00B2 = a\u00B3.",
            },
            MocninyBank(),
            TopicColors.Top(3), TopicColors.Bottom(3), true);
    }

    public static QuizQuestion[] MocninyBank()
    {
        return new QuizQuestion[]
        {
            Q("Kolik je 6\u00B2?",
                new[] { "36", "12", "66" },
                "6\u00B2 = 6 \u00B7 6 = 36."),
            Q("Kolik je odmocnina z 49?",
                new[] { "7", "24,5", "14" },
                "7 \u00B7 7 = 49, tak\u017Ee odmocnina z 49 je 7."),
            Q("Kolik je 9\u00B2?",
                new[] { "81", "18", "90" },
                "9\u00B2 = 9 \u00B7 9 = 81."),
            Q("Kolik je (-4)\u00B2?",
                new[] { "16", "-16", "-8" },
                "(-4) \u00B7 (-4) = 16 - sou\u010Din dvou z\u00E1porn\u00FDch \u010D\u00EDsel je kladn\u00FD."),
            Q("Kolik je odmocnina z 64?",
                new[] { "8", "32", "16" },
                "8 \u00B7 8 = 64, tak\u017Ee odmocnina z 64 je 8."),
            Q("Kolik je 10\u00B3?",
                new[] { "1000", "100", "300" },
                "10 \u00B7 10 \u00B7 10 = 1000."),
            Q("Kolik je 2\u00B2 \u00B7 2\u00B3?",
                new[] { "2\u2075 = 32", "2\u2076 = 64", "2\u00B9 = 2" },
                "Exponenty se s\u010D\u00EDtaj\u00ED: 2 + 3 = 5, tak\u017Ee 2\u2075 = 32."),
            Q("Kolik je 3\u2074 : 3\u00B2?",
                new[] { "3\u00B2 = 9", "3\u2076", "3\u00B2 = 6" },
                "Exponenty se ode\u010D\u00EDtaj\u00ED: 4 - 2 = 2, tak\u017Ee 3\u00B2 = 9."),
            Q("Kolik je odmocnina z 100?",
                new[] { "10", "50", "20" },
                "10 \u00B7 10 = 100, tak\u017Ee odmocnina z 100 je 10."),
            Q("Kolik je 12\u00B2?",
                new[] { "144", "24", "124" },
                "12 \u00B7 12 = 144."),
            Q("Kolik je 5\u00B2 + 3\u00B2?",
                new[] { "34", "64", "16" },
                "5\u00B2 = 25, 3\u00B2 = 9, sou\u010Det 25 + 9 = 34."),
            Q("Kolik je odmocnina z 81?",
                new[] { "9", "10", "18" },
                "9 \u00B7 9 = 81, tak\u017Ee odmocnina z 81 je 9."),
            Q("Je odmocnina ze z\u00E1porn\u00E9ho \u010D\u00EDsla cel\u00E9 \u010D\u00EDslo?",
                new[] { "Ne, odmocnina ze z\u00E1porn\u00E9ho \u010D\u00EDsla \u010D\u00EDslem nen\u00ED", "Ano, nap\u0159. odmocnina z -4 je 2", "Ano, je nula" },
                "N\u011Bjak\u00E9 \u010D\u00EDslo na druhou nem\u016F\u017Ee vyj\u00EDt z\u00E1porn\u00E9, tak\u017Ee odmocnina ze z\u00E1porn\u00E9ho \u010D\u00EDsla neexistuje v re\u00E1ln\u00FDch \u010D\u00EDslech."),
            Q("Kolik je 7\u00B2?",
                new[] { "49", "14", "77" },
                "7 \u00B7 7 = 49."),
            Q("Kolik je 2\u2075?",
                new[] { "32", "10", "25" },
                "2 \u00B7 2 \u00B7 2 \u00B7 2 \u00B7 2 = 32."),
            Q("Kolik je odmocnina z 144?",
                new[] { "12", "72", "24" },
                "12 \u00B7 12 = 144."),
            Q("Kolik je 4\u00B3?",
                new[] { "64", "12", "16" },
                "4 \u00B7 4 \u00B7 4 = 64."),
            Q("Kolik je x\u00B2 \u00B7 x\u2074?",
                new[] { "x\u2076", "x\u2078", "2x\u00B2" },
                "Exponenty se s\u010D\u00EDtaj\u00ED: 2 + 4 = 6, v\u00FDsledek x\u2076."),
        };
    }

    // ---- 5) Funkce -----------------------------------------------------

    public static LessonTopic Funkce()
    {
        return new LessonTopic(
            "Funkce",
            "P\u0159edpis, tabulka, graf a line\u00E1rn\u00ED funkce",
            "Tip: funkce p\u0159i\u0159azuje ka\u017Ed\u00E9mu x pr\u00E1v\u011B jedno y. Graf je pak mno\u017Eina bod\u016F se sou\u0159adnicemi [x; y].",
            new[]
            {
                "Co je funkce",
                "P\u0159edpis funkce",
                "Tabulka hodnot",
                "Graf funkce",
                "Line\u00E1rn\u00ED funkce",
                "Rostouc\u00ED a klesaj\u00EDc\u00ED",
            },
            new[]
            {
                "Funkce je pravidlo, kter\u00E9 ka\u017Ed\u00E9mu \u010D\u00EDslu z defini\u010Dn\u00EDho oboru p\u0159i\u0159ad\u00ED pr\u00E1v\u011B jedno \u010D\u00EDslo.",
                "P\u0159\u00EDklad p\u0159edpisu: f(x) = 2x + 1. Dosad\u00EDme x a dostaneme y, nap\u0159. f(3) = 7.",
                "Tabulka hodnot ukazuje n\u011Bkolik dvojic x a y. Z t\u011Bchto bod\u016F se d\u00E1 zakreslit graf.",
                "Graf funkce je soubor bod\u016F [x; f(x)] v rovin\u011B. U line\u00E1rn\u00ED funkce je to p\u0159\u00EDmka.",
                "Line\u00E1rn\u00ED funkce m\u00E1 tvar y = ax + b. Graf je p\u0159\u00EDmka, a ur\u010Duje sklon a b pr\u016Fse\u010D\u00EDk s osou y.",
                "Kdy\u017E je a kladn\u00E9, funkce roste. Kdy\u017E je a z\u00E1porn\u00E9, funkce kles\u00E1.",
            },
            FunkceBank(),
            TopicColors.Top(4), TopicColors.Bottom(4), true);
    }

    public static QuizQuestion[] FunkceBank()
    {
        return new QuizQuestion[]
        {
            Q("Funkce f(x) = 2x + 1. Kolik je f(3)?",
                new[] { "7", "6", "5" },
                "Dosad\u00EDme x = 3: 2 \u00B7 3 + 1 = 7."),
            Q("Jak\u00FD je graf line\u00E1rn\u00ED funkce?",
                new[] { "P\u0159\u00EDmka", "Kru\u017Enice", "Parabola" },
                "Line\u00E1rn\u00ED funkce m\u00E1 jako graf p\u0159\u00EDmku."),
            Q("Funkce f(x) = x\u00B2. Kolik je f(4)?",
                new[] { "16", "8", "4" },
                "Dosad\u00EDme: 4 \u00B7 4 = 16."),
            Q("Line\u00E1rn\u00ED funkce y = ax + b. Co ur\u010Duje \u010D\u00EDslo a?",
                new[] { "Sklon p\u0159\u00EDmky", "Pr\u016Fse\u010D\u00EDk s osou x", "Po\u010Datek" },
                "\u010C\u00EDslo a ur\u010Duje sklon: kladn\u00E9 roste, z\u00E1porn\u00E9 kles\u00E1."),
            Q("Funkce f(x) = 3x - 2. Kolik je f(0)?",
                new[] { "-2", "0", "3" },
                "Dosad\u00EDme x = 0: 3 \u00B7 0 - 2 = -2."),
            Q("Kdy funkce roste?",
                new[] { "Kdy\u017E se s v\u011Bt\u0161\u00EDm x zv\u011Bt\u0161uje i y", "Kdy\u017E se y nem\u011Bn\u00ED", "Kdy\u017E x je z\u00E1porn\u00E9" },
                "Rostouc\u00ED funkce: v\u011Bt\u0161\u00ED x d\u00E1v\u00E1 v\u011Bt\u0161\u00ED y."),
            Q("Funkce f(x) = 5x. Kolik je f(2)?",
                new[] { "10", "7", "25" },
                "Dosad\u00EDme x = 2: 5 \u00B7 2 = 10."),
            Q("Co je defini\u010Dn\u00ED obor funkce?",
                new[] { "V\u0161echna x, pro kter\u00E1 je funkce definovan\u00E1", "V\u0161echna y na grafu", "Pr\u016Fse\u010D\u00EDk s osou y" },
                "Defini\u010Dn\u00ED obor jsou v\u0161echna \u010D\u00EDsla x, do kter\u00FDch sm\u00EDme funkci dosazovat."),
            Q("Funkce f(x) = x + 6. Kolik je f(1)?",
                new[] { "7", "6", "5" },
                "Dosad\u00EDme x = 1: 1 + 6 = 7."),
            Q("Funkce y = -2x + 3 je:",
                new[] { "Klesaj\u00EDc\u00ED", "Rostouc\u00ED", "Konstantn\u00ED" },
                "Koeficient a = -2 je z\u00E1porn\u00FD, tak\u017Ee funkce kles\u00E1."),
            Q("Funkce f(x) = 4x + 1. Kolik je f(2)?",
                new[] { "9", "8", "6" },
                "4 \u00B7 2 + 1 = 9."),
            Q("Bod grafu funkce m\u00E1 sou\u0159adnice:",
                new[] { "[x; y]", "[y; x]", "[x; x]" },
                "Do bodu zapisujeme nejprve x a potom y: [x; y]."),
            Q("Funkce f(x) = x\u00B2 + 1. Kolik je f(3)?",
                new[] { "10", "7", "16" },
                "3\u00B2 + 1 = 9 + 1 = 10."),
            Q("Kolik je f(-1) u funkce f(x) = 2x + 5?",
                new[] { "3", "7", "-3" },
                "2 \u00B7 (-1) + 5 = -2 + 5 = 3."),
            Q("Funkce f(x) = 7x. Jak\u00FD je f(3)?",
                new[] { "21", "10", "343" },
                "7 \u00B7 3 = 21."),
        };
    }

    // ---- 6) Geometrie --------------------------------------------------

    public static LessonTopic Geometrie()
    {
        return new LessonTopic(
            "Geometrie",
            "Obvody a obsahy rovinnych obrazc\u016F",
            "Tip: obvod je d\u00E9lka kolem obrazce, obsah je velikost plochy uvnit\u0159. Obvod v metrech, obsah v metrech \u010Dtvere\u010Dn\u00FDch.",
            new[]
            {
                "Obvod",
                "Obsah",
                "Troj\u00FAheln\u00EDk",
                "Obd\u00E9ln\u00EDk",
                "\u010Ctverec",
                "Kruh",
            },
            new[]
            {
                "Obvod je celkov\u00E1 d\u00E9lka hranice obrazce. U obd\u00E9ln\u00EDka je to 2 \u00B7 (a + b).",
                "Obsah je velikost plochy. U obd\u00E9ln\u00EDka je a \u00B7 b, u \u010Dtverce a\u00B2.",
                "Obsah troj\u00FAheln\u00EDku = (z\u00E1kladna \u00B7 v\u00FD\u0161ka) : 2. Sou\u010Det \u00FAhl\u016F je v\u017Edy 180\u00B0.",
                "Obd\u00E9ln\u00EDk: protilehl\u00E9 strany stejn\u011B dlouh\u00E9, \u00FAhly prav\u00E9. Obvod 2(a + b), obsah a \u00B7 b.",
                "\u010Ctverec: v\u0161echny strany stejn\u011B dlouh\u00E9. Obvod 4a, obsah a \u00B7 a.",
                "Kruh: obvod = 2\u03C0r, obsah = \u03C0r\u00B2. \u010C\u00EDslo \u03C0 je p\u0159ibli\u017En\u011B 3,14.",
            },
            GeometrieBank(),
            TopicColors.Top(5), TopicColors.Bottom(5), true);
    }

    public static QuizQuestion[] GeometrieBank()
    {
        return new QuizQuestion[]
        {
            Q("Obsah obd\u00E9ln\u00EDka 5 cm \u00D7 3 cm je:",
                new[] { "15 cm\u00B2", "16 cm\u00B2", "8 cm\u00B2" },
                "Obsah obd\u00E9ln\u00EDka = a \u00B7 b = 5 \u00B7 3 = 15 cm\u00B2."),
            Q("Obsah \u010Dtverce se stranou 4 cm je:",
                new[] { "16 cm\u00B2", "8 cm\u00B2", "4 cm\u00B2" },
                "Obsah \u010Dtverce = a\u00B2 = 4 \u00B7 4 = 16 cm\u00B2."),
            Q("Obvod \u010Dtverce se stranou 6 cm je:",
                new[] { "24 cm", "12 cm", "36 cm" },
                "Obvod \u010Dtverce = 4a = 4 \u00B7 6 = 24 cm."),
            Q("Sou\u010Det vnit\u0159n\u00EDch \u00FAhl\u016F troj\u00FAheln\u00EDku je:",
                new[] { "180\u00B0", "90\u00B0", "360\u00B0" },
                "V ka\u017Ed\u00E9m troj\u00FAheln\u00EDku je sou\u010Det \u00FAhl\u016F v\u017Edy 180\u00B0."),
            Q("Obsah kruhu s polom\u011Brem 3 cm je p\u0159ibli\u017En\u011B:",
                new[] { "28,26 cm\u00B2", "9,42 cm\u00B2", "18,84 cm\u00B2" },
                "Obsah = \u03C0r\u00B2 = 3,14 \u00B7 9 = 28,26 cm\u00B2."),
            Q("Obvod obd\u00E9ln\u00EDka 4 cm \u00D7 2 cm je:",
                new[] { "12 cm", "8 cm", "16 cm" },
                "Obvod = 2(a + b) = 2 \u00B7 (4 + 2) = 12 cm."),
            Q("Obsah troj\u00FAheln\u00EDku se z\u00E1kladnou 8 cm a v\u00FD\u0161kou 5 cm je:",
                new[] { "20 cm\u00B2", "40 cm\u00B2", "13 cm\u00B2" },
                "Obsah = (z\u00E1kladna \u00B7 v\u00FD\u0161ka) : 2 = (8 \u00B7 5) : 2 = 20 cm\u00B2."),
            Q("Kolik je p\u0159ibli\u017En\u011B \u010D\u00EDslo \u03C0?",
                new[] { "3,14", "2,14", "1,73" },
                "P\u0159i v\u00FDpo\u010Dtech se pou\u017E\u00EDv\u00E1 p\u0159ibli\u017En\u00E1 hodnota \u03C0 = 3,14."),
            Q("Obvod kruhu s polom\u011Brem 2 cm je p\u0159ibli\u017En\u011B:",
                new[] { "12,56 cm", "6,28 cm", "4 cm" },
                "Obvod = 2\u03C0r = 2 \u00B7 3,14 \u00B7 2 = 12,56 cm."),
            Q("\u010Ctverec m\u00E1 v\u0161echny strany:",
                new[] { "Stejn\u011B dlouh\u00E9", "R\u016Fzn\u011B dlouh\u00E9", "Jen dv\u011B stejn\u011B dlouh\u00E9" },
                "\u010Ctverec m\u00E1 \u010Dty\u0159i stejn\u011B dlouh\u00E9 strany a prav\u00E9 \u00FAhly."),
            Q("Obsah obd\u00E9ln\u00EDka 10 m \u00D7 4 m je:",
                new[] { "40 m\u00B2", "28 m\u00B2", "14 m\u00B2" },
                "10 \u00B7 4 = 40 m\u00B2."),
            Q("Obvod troj\u00FAheln\u00EDku se stranami 3, 4 a 5 cm je:",
                new[] { "12 cm", "10 cm", "20 cm" },
                "Obvod = sou\u010Det stran = 3 + 4 + 5 = 12 cm."),
            Q("Obd\u00E9ln\u00EDk m\u00E1 \u00FAhly:",
                new[] { "V\u0161echny prav\u00E9 (90\u00B0)", "V\u0161echny ostr\u00E9", "Dva prav\u00E9 a dva tup\u00E9" },
                "V\u0161echny \u010Dty\u0159i \u00FAhly obd\u00E9ln\u00EDka jsou prav\u00E9."),
            Q("Obsah \u010Dtverce se stranou 7 cm je:",
                new[] { "49 cm\u00B2", "28 cm\u00B2", "14 cm\u00B2" },
                "7 \u00B7 7 = 49 cm\u00B2."),
            Q("Polom\u011Br kruhu je:",
                new[] { "Polovina pr\u016Fm\u011Bru", "Dvojn\u00E1sobek pr\u016Fm\u011Bru", "Stejn\u00FD jako obvod" },
                "Polom\u011Br r je vzd\u00E1lenost od st\u0159edu ke kru\u017Enici, tedy polovina pr\u016Fm\u011Bru."),
        };
    }

    // ---- 7) Pythagorova veta --------------------------------------------

    public static LessonTopic Pythagoras()
    {
        return new LessonTopic(
            "Pythagorova v\u011Bta",
            "Pravo\u00FAhl\u00FD troj\u00FAheln\u00EDk a v\u00FDpo\u010Det stran",
            "Tip: Pythagorova v\u011Bta plat\u00ED jen v pravo\u00FAhl\u00E9m troj\u00FAheln\u00EDku. P\u0159epona je nejdel\u0161\u00ED strana proti prav\u00E9mu \u00FAhlu.",
            new[]
            {
                "Pravo\u00FAhl\u00FD troj\u00FAheln\u00EDk",
                "V\u011Bta",
                "P\u0159epona",
                "Odv\u011Bsny",
                "V\u00FDpo\u010Det p\u0159epony",
                "V\u00FDpo\u010Det odv\u011Bsny",
            },
            new[]
            {
                "Pravo\u00FAhl\u00FD troj\u00FAheln\u00EDk m\u00E1 jeden \u00FAhel prav\u00FD (90\u00B0). Strana proti prav\u00E9mu \u00FAhlu se naz\u00FDv\u00E1 p\u0159epona.",
                "Pythagorova v\u011Bta: a\u00B2 + b\u00B2 = c\u00B2, kde c je p\u0159epona a a, b jsou odv\u011Bsny.",
                "P\u0159eponu vypo\u010D\u00EDt\u00E1me jako odmocninu ze sou\u010Dtu druh\u00FDch mocnin odv\u011Bsen: c = odmocnina(a\u00B2 + b\u00B2).",
                "Odv\u011Bsny sv\u00EDraj\u00ED prav\u00FD \u00FAhel. Jejich druh\u00E9 mocniny se s\u010D\u00EDtaj\u00ED.",
                "P\u0159\u00EDklad: a = 3, b = 4, pak c\u00B2 = 9 + 16 = 25, tak\u017Ee c = 5.",
                "Odv\u011Bsnu dopo\u010D\u00EDt\u00E1me z p\u0159epony: a\u00B2 = c\u00B2 - b\u00B2. Tak\u00E9 se pou\u017E\u00EDv\u00E1 pro zji\u0161t\u011Bn\u00ED prav\u00E9ho \u00FAhlu.",
            },
            PythagorasBank(),
            TopicColors.Top(0), TopicColors.Bottom(0), true);
    }

    public static QuizQuestion[] PythagorasBank()
    {
        return new QuizQuestion[]
        {
            Q("Pythagorova v\u011Bta z\u00ED:",
                new[] { "a\u00B2 + b\u00B2 = c\u00B2", "a + b = c", "a \u00B7 b = c\u00B2" },
                "V pravo\u00FAhl\u00E9m troj\u00FAheln\u00EDku plat\u00ED a\u00B2 + b\u00B2 = c\u00B2."),
            Q("Pravo\u00FAhl\u00FD troj\u00FAheln\u00EDk s odv\u011Bsny 3 a 4. Kolik je p\u0159epona?",
                new[] { "5", "7", "12" },
                "c\u00B2 = 3\u00B2 + 4\u00B2 = 9 + 16 = 25, tak\u017Ee c = 5."),
            Q("Odv\u011Bsny 6 a 8. Kolik je p\u0159epona?",
                new[] { "10", "14", "48" },
                "c\u00B2 = 36 + 64 = 100, tak\u017Ee c = 10."),
            Q("P\u0159epona 13, jedna odv\u011Bsna 5. Kolik je druh\u00E1 odv\u011Bsna?",
                new[] { "12", "8", "18" },
                "a\u00B2 = 13\u00B2 - 5\u00B2 = 169 - 25 = 144, tak\u017Ee a = 12."),
            Q("Kde je p\u0159epona v pravo\u00FAhl\u00E9m troj\u00FAheln\u00EDku?",
                new[] { "Proti prav\u00E9mu \u00FAhlu", "P\u0159ilehl\u00E1 prav\u00E9mu \u00FAhlu", "Nejkr\u00E1t\u0161\u00ED strana" },
                "P\u0159epona je v\u017Edy strana proti prav\u00E9mu \u00FAhlu - nejdel\u0161\u00ED stran\u011B."),
            Q("Odv\u011Bsny 5 a 12. Kolik je p\u0159epona?",
                new[] { "13", "17", "60" },
                "c\u00B2 = 25 + 144 = 169, tak\u017Ee c = 13."),
            Q("Odv\u011Bsny 8 a 15. Kolik je p\u0159epona?",
                new[] { "17", "23", "120" },
                "c\u00B2 = 64 + 225 = 289, tak\u017Ee c = 17."),
            Q("P\u0159epona 10, odv\u011Bsna 6. Kolik je druh\u00E1 odv\u011Bsna?",
                new[] { "8", "4", "16" },
                "a\u00B2 = 100 - 36 = 64, tak\u017Ee a = 8."),
            Q("Plat\u00ED Pythagorova v\u011Bta v ka\u017Ed\u00E9m troj\u00FAheln\u00EDku?",
                new[] { "Ne, jen v pravo\u00FAhl\u00E9m", "Ano, v ka\u017Ed\u00E9m", "Jen v rovnoramenn\u00E9m" },
                "V\u011Bta plat\u00ED jen tehdy, kdy\u017E m\u00E1 troj\u00FAheln\u00EDk prav\u00FD \u00FAhel."),
            Q("Odv\u011Bsny 9 a 12. Kolik je p\u0159epona?",
                new[] { "15", "21", "108" },
                "c\u00B2 = 81 + 144 = 225, tak\u017Ee c = 15."),
            Q("P\u0159epona 25, odv\u011Bsna 7. Kolik je druh\u00E1 odv\u011Bsna?",
                new[] { "24", "18", "32" },
                "a\u00B2 = 625 - 49 = 576, tak\u017Ee a = 24."),
            Q("Jak velk\u00FD je prav\u00FD \u00FAhel?",
                new[] { "90\u00B0", "180\u00B0", "45\u00B0" },
                "Prav\u00FD \u00FAhel m\u00E1 90 stup\u0148\u016F."),
            Q("Odv\u011Bsny 1 a 1. Kolik je p\u0159epona p\u0159ibli\u017En\u011B?",
                new[] { "1,41", "2", "1,73" },
                "c\u00B2 = 1 + 1 = 2, tak\u017Ee c = odmocnina ze 2, co\u017E je p\u0159ibli\u017En\u011B 1,41."),
        };
    }

    // ---- 8) Podobnost --------------------------------------------------

    public static LessonTopic Podobnost()
    {
        return new LessonTopic(
            "Podobnost",
            "Podobn\u00E9 troj\u00FAheln\u00EDky, m\u011B\u0159\u00EDtko a pom\u011Br",
            "Tip: podobn\u00E9 obrazce maj\u00ED stejn\u00E9 \u00FAhly a strany ve stejn\u00E9m pom\u011Bru. M\u011B\u0159\u00EDtko mapy 1 : 50 000 znamen\u00E1 1 cm na map\u011B je 50 000 cm ve skute\u010Dnosti.",
            new[]
            {
                "Podobn\u00E9 obrazce",
                "Pom\u011Br stran",
                "M\u011B\u0159\u00EDtko mapy",
                "V\u00FDpo\u010Det d\u00E9lky",
                "Zv\u011Bt\u0161en\u00ED a zmen\u0161en\u00ED",
                "Podobnost troj\u00FAheln\u00EDk\u016F",
            },
            new[]
            {
                "Podobn\u00E9 obrazce maj\u00ED stejn\u00FD tvar, ale mohou m\u00EDt jinou velikost. Maj\u00ED stejn\u00E9 \u00FAhly.",
                "Odpov\u00EDdaj\u00EDc\u00ED si strany maj\u00ED stejn\u00FD pom\u011Br. Kdy\u017E jeden troj\u00FAheln\u00EDk je dvakr\u00E1t v\u011Bt\u0161\u00ED, jsou v\u0161echny strany dvakr\u00E1t del\u0161\u00ED.",
                "M\u011B\u0159\u00EDtko 1 : 100 000 znamen\u00E1, \u017Ee 1 cm na map\u011B odpov\u00EDd\u00E1 100 000 cm (1 km) ve skute\u010Dnosti.",
                "Kdy\u017E zn\u00E1me pom\u011Br, d\u00E9lku ve skute\u010Dnosti dopo\u010D\u00EDt\u00E1me vyn\u00E1soben\u00EDm. Nap\u0159. 3 cm na map\u011B 1 : 10 000 = 30 000 cm = 300 m.",
                "Zv\u011Bt\u0161en\u00ED v pom\u011Bru 2 : 1 znamen\u00E1 dvojn\u00E1sobnou velikost. Zmen\u0161en\u00ED pou\u017E\u00EDv\u00E1 pom\u011Br men\u0161\u00ED ne\u017E 1.",
                "Dva troj\u00FAheln\u00EDky jsou podobn\u00E9, kdy\u017E maj\u00ED stejn\u00E9 \u00FAhly. P\u00E1rov\u00E1n\u00ED stran se d\u011Bl\u00E1 podle \u00FAhl\u016F.",
            },
            PodobnostBank(),
            TopicColors.Top(1), TopicColors.Bottom(1), true);
    }

    public static QuizQuestion[] PodobnostBank()
    {
        return new QuizQuestion[]
        {
            Q("Podobn\u00E9 obrazce maj\u00ED:",
                new[] { "Stejn\u00E9 \u00FAhly a strany v pom\u011Bru", "Stejn\u00E9 strany", "R\u016Fzn\u00E9 \u00FAhly" },
                "Podobn\u00E9 obrazce maj\u00ED stejn\u00FD tvar - stejn\u00E9 \u00FAhly a strany ve stejn\u00E9m pom\u011Bru."),
            Q("M\u011B\u0159\u00EDtko mapy 1 : 10 000. Kolik centimetr\u016F ve skute\u010Dnosti odpov\u00EDd\u00E1 1 cm na map\u011B?",
                new[] { "10 000 cm", "100 cm", "1000 cm" },
                "1 : 10 000 znamen\u00E1 10 000 cm ve skute\u010Dnosti."),
            Q("M\u011B\u0159\u00EDtko 1 : 50 000. 2 cm na map\u011B je ve skute\u010Dnosti:",
                new[] { "100 000 cm = 1 km", "50 000 cm", "25 000 cm" },
                "2 cm \u00B7 50 000 = 100 000 cm = 1 km."),
            Q("Kdy\u017E je jeden troj\u00FAheln\u00EDk dvakr\u00E1t v\u011Bt\u0161\u00ED, jak\u00FD je pom\u011Br stran?",
                new[] { "1 : 2", "1 : 4", "2 : 3" },
                "V\u0161echny strany jsou dvakr\u00E1t del\u0161\u00ED, tak\u017Ee pom\u011Br je 1 : 2."),
            Q("Kter\u00E9 troj\u00FAheln\u00EDky jsou podobn\u00E9?",
                new[] { "Se stejn\u00FDmi \u00FAhly", "Se stejn\u00FDm obvodem", "Se stejn\u00FDm obsahem" },
                "Podobnost troj\u00FAheln\u00EDk\u016F se pozn\u00E1 podle stejn\u00FDch \u00FAhl\u016F."),
            Q("M\u011B\u0159\u00EDtko 1 : 200 000. 5 cm na map\u011B je ve skute\u010Dnosti:",
                new[] { "1000 km", "10 km", "100 km" },
                "5 \u00B7 200 000 = 1 000 000 cm = 10 km."),
            Q("Zv\u011Bt\u0161en\u00ED v pom\u011Bru 3 : 1 znamen\u00E1:",
                new[] { "T\u0159ikr\u00E1t v\u011Bt\u0161\u00ED obraz", "T\u0159ikr\u00E1t men\u0161\u00ED obraz", "Stejn\u011B velk\u00FD obraz" },
                "Pom\u011Br 3 : 1 znamen\u00E1 nov\u00E1 velikost je 3 \u00D7 p\u016Fvodn\u00ED."),
            Q("Podobn\u00E9 jsou dva \u010Dtverce s r\u016Fznou stranou?",
                new[] { "Ano, \u010Dtverce jsou v\u017Edy podobn\u00E9", "Ne, maj\u00ED r\u016Fzn\u00FD obvod", "Jen kdy\u017E maj\u00ED stejn\u00FD obsah" },
                "V\u0161echny \u010Dtverce maj\u00ED stejn\u00E9 \u00FAhly a strany v pom\u011Bru, tak\u017Ee jsou podobn\u00E9."),
            Q("Kdy\u017E je pom\u011Br stran 1 : 3, kolikr\u00E1t v\u011Bt\u0161\u00ED je nov\u00FD obraz?",
                new[] { "T\u0159ikr\u00E1t", "Dev\u011Btk\u00E1t", "Jednou" },
                "Pom\u011Br 1 : 3 znamen\u00E1 t\u0159ikr\u00E1t v\u011Bt\u0161\u00ED obraz."),
            Q("M\u011B\u0159\u00EDtko 1 : 5 000. 4 cm na map\u011B je ve skute\u010Dnosti:",
                new[] { "200 m", "20 m", "2 km" },
                "4 \u00B7 5000 = 20 000 cm = 200 m."),
            Q("Co z\u016Fstane u podobn\u00FDch obrazc\u016F stejn\u00E9?",
                new[] { "Velikosti \u00FAhl\u016F", "D\u00E9lky stran", "Velikost obsahu" },
                "P\u0159i podobnosti se nem\u011Bn\u00ED \u00FAhly, pouze velikost."),
            Q("Pom\u011Br stran 2 : 5. Men\u0161\u00ED strana je 4 cm. Jak\u00E1 je v\u011Bt\u0161\u00ED?",
                new[] { "10 cm", "8 cm", "20 cm" },
                "4 : 2 \u00B7 5 = 10 cm."),
        };
    }

    // ---- 9) Statistika -------------------------------------------------

    public static LessonTopic Statistika()
    {
        return new LessonTopic(
            "Statistika",
            "Pr\u016Fm\u011Br, medi\u00E1n, modus a grafy",
            "Tip: pr\u016Fm\u011Br je sou\u010Det v\u0161ech hodnot d\u011Blen\u00FD jejich po\u010Dtem. Medi\u00E1n je prost\u0159edn\u00ED hodnota, kdy\u017E data se\u0159ad\u00EDme.",
            new[]
            {
                "Aritmetick\u00FD pr\u016Fm\u011Br",
                "Medi\u00E1n",
                "Modus",
                "Tabulka \u010Detnost\u00ED",
                "Sloupcov\u00FD graf",
                "Rozptyl hodnot",
            },
            new[]
            {
                "Aritmetick\u00FD pr\u016Fm\u011Br = sou\u010Det v\u0161ech hodnot : po\u010Det hodnot. P\u0159\u00EDklad: (2 + 4 + 6) : 3 = 4.",
                "Medi\u00E1n je prost\u0159edn\u00ED hodnota v se\u0159azen\u00E9m souboru. U sud\u00E9ho po\u010Dtu je to pr\u016Fm\u011Br dvou prost\u0159edn\u00EDch.",
                "Modus je hodnota, kter\u00E1 se v souboru vyskytuje nej\u010Dast\u011Bji.",
                "Tabulka \u010Detnost\u00ED ukazuje, kolikr\u00E1t se ka\u017Ed\u00E1 hodnota objevila.",
                "Sloupcov\u00FD graf zobrazuje \u010Detnosti sloupci. V\u00FD\u0161ka sloupce odpov\u00EDd\u00E1 po\u010Dtu.",
                "Rozptyl hodnot je rozd\u00EDl mezi nejv\u011Bt\u0161\u00ED a nejmen\u0161\u00ED hodnotou. Ukazuje, jak jsou data r\u016Fznorod\u00E1.",
            },
            StatistikaBank(),
            TopicColors.Top(2), TopicColors.Bottom(2), true);
    }

    public static QuizQuestion[] StatistikaBank()
    {
        return new QuizQuestion[]
        {
            Q("Jak\u00FD je pr\u016Fm\u011Br \u010D\u00EDsel 4, 6 a 8?",
                new[] { "6", "4", "18" },
                "Sou\u010Det 4 + 6 + 8 = 18, d\u011Bl\u00EDme 3: pr\u016Fm\u011Br je 6."),
            Q("Jak\u00FD je medi\u00E1n \u010D\u00EDsel 1, 3, 5, 7, 9?",
                new[] { "5", "3", "7" },
                "Prost\u0159edn\u00ED hodnota se\u0159azen\u00E9ho souboru je 5."),
            Q("Jak\u00FD je pr\u016Fm\u011Br \u010D\u00EDsel 2, 4, 6, 8?",
                new[] { "5", "4", "20" },
                "Sou\u010Det 20, d\u011Bl\u00EDme 4: pr\u016Fm\u011Br je 5."),
            Q("Jak se po\u010D\u00EDt\u00E1 aritmetick\u00FD pr\u016Fm\u011Br?",
                new[] { "Sou\u010Det hodnot : po\u010Det hodnot", "Nejv\u011Bt\u0161\u00ED : nejmen\u0161\u00ED", "Sou\u010Det hodnot \u00B7 po\u010Det" },
                "Pr\u016Fm\u011Br = sou\u010Det v\u0161ech hodnot d\u011Blen\u00FD jejich po\u010Dtem."),
            Q("Jak\u00FD je medi\u00E1n \u010D\u00EDsel 2, 4, 6, 8?",
                new[] { "5", "4", "6" },
                "U sud\u00E9ho po\u010Dtu je medi\u00E1n pr\u016Fm\u011Br dvou prost\u0159edn\u00EDch: (4 + 6) : 2 = 5."),
            Q("Co je modus?",
                new[] { "Nej\u010Dast\u011Bji se vyskytuj\u00EDc\u00ED hodnota", "Prost\u0159edn\u00ED hodnota", "Pr\u016Fm\u011Br" },
                "Modus je hodnota s nejv\u011Bt\u0161\u00ED \u010Detnost\u00ED."),
            Q("Data 1, 2, 2, 3, 3, 3. Jak\u00FD je modus?",
                new[] { "3", "2", "1" },
                "Nej\u010Dast\u011Bji (t\u0159ikr\u00E1t) se vyskytuje \u010D\u00EDslo 3."),
            Q("Jak\u00FD je rozptyl \u010D\u00EDsel 3, 9 a 10?",
                new[] { "7", "3", "10" },
                "Rozptyl = nejv\u011Bt\u0161\u00ED - nejmen\u0161\u00ED = 10 - 3 = 7."),
            Q("Pr\u016Fm\u011Br \u010D\u00EDsel 10, 20 je:",
                new[] { "15", "30", "10" },
                "(10 + 20) : 2 = 15."),
            Q("Co zobrazuje sloupcov\u00FD graf?",
                new[] { "\u010Cetnosti hodnot", "Pr\u016Fm\u011Br", "Rozptyl" },
                "Sloupcov\u00FD graf ukazuje, kolikr\u00E1t se jednotliv\u00E9 hodnoty vyskytly."),
            Q("Medi\u00E1n se ur\u010Duje z:",
                new[] { "Se\u0159azen\u00E9ho souboru", "Neuspo\u0159\u00E1dan\u00E9ho souboru", "Jen z pr\u016Fm\u011Bru" },
                "Nejd\u0159\u00EDv mus\u00EDme data se\u0159adit od nejmen\u0161\u00EDho po nejv\u011Bt\u0161\u00ED."),
            Q("Jak\u00FD je pr\u016Fm\u011Br \u010D\u00EDsel 5, 5, 5, 5?",
                new[] { "5", "20", "1" },
                "Sou\u010Det 20 d\u011Bl\u00EDme 4, pr\u016Fm\u011Br je 5."),
            Q("Jak\u00FD je medi\u00E1n \u010D\u00EDsel 2, 5, 9?",
                new[] { "5", "2", "9" },
                "Prost\u0159edn\u00ED hodnota je 5."),
        };
    }
}
