using System;
using System.Drawing;

/// <summary>
/// Ucebni obsah chemie pro 9. tridu: slozeni latek, prvky, slouceniny,
/// nazvoslovi, nazvoslovi soli, reakce, kyseliny a zasady, smesi a organicke latky.
/// </summary>
public static class ChemistryLessons
{
    private static QuizQuestion Q(string prompt, string[] options, string explain)
    {
        return new QuizQuestion(prompt, options, 0, explain);
    }

    // ---- 1) Uvod do chemie ---------------------------------------------

    public static LessonTopic Uvod()
    {
        return new LessonTopic(
            "Chemie - \u00FAvod",
            "Co chemie zkoum\u00E1, laboratorn\u00ED pravidla a bezpe\u010Dnost",
            "Tip: chemie zkoum\u00E1 l\u00E1tky a jejich p\u0159em\u011Bny. V laborato\u0159i se nikdy neochutn\u00E1v\u00E1 a nep\u0159ivo\u0148uje p\u0159\u00EDmo k n\u00E1dob\u011B.",
            new[]
            {
                "Co chemie zkoum\u00E1",
                "L\u00E1tka a t\u011Bleso",
                "Laboratorn\u00ED pravidla",
                "Bezpe\u010Dnost",
                "Jednotky",
                "Skupenstv\u00ED",
            },
            new[]
            {
                "Chemie se zab\u00FDv\u00E1 slo\u017Een\u00EDm, vlastnostmi a p\u0159em\u011Bnou l\u00E1tek. Pat\u0159\u00ED mezi p\u0159\u00EDrodn\u00ED v\u011Bdy vedle fyziky a biologie.",
                "L\u00E1tka je to, z \u010Deho je t\u011Bleso slo\u017Eeno (voda, \u017Eelezo). T\u011Bleso je konkr\u00E9tn\u00ED p\u0159edm\u011Bt (sklenice vody, h\u0159eb\u00EDk).",
                "V laborato\u0159i se pracuje podle n\u00E1vodu, nos\u00ED se ochrann\u00E9 br\u00FDle a pl\u00E1\u0161\u0165, j\u00ED se jen mimo laborato\u0159.",
                "N\u00E1dobu s chemik\u00E1li\u00ED se nep\u0159ivo\u0148uje, neochutn\u00E1v\u00E1. Kyselina se \u0159ed\u00ED opatrn\u011B - lije se kyselina do vody.",
                "Hmotnost m\u011B\u0159\u00EDme v gramech (g), objem v mililitrech (ml) nebo litrech (l), teplotu ve stupn\u00EDch Celsia (\u00B0C).",
                "L\u00E1tka m\u016F\u017Ee b\u00FDt pevn\u00E1, kapaln\u00E1 nebo plynn\u00E1. Zm\u011Bna skupenstv\u00ED je fyzik\u00E1ln\u00ED d\u011Bj (t\u00E1n\u00ED, var, kondenzace).",
            },
            UvodBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] UvodBank()
    {
        return new QuizQuestion[]
        {
            Q("Co zkoum\u00E1 chemie?",
                new[] { "Slo\u017Een\u00ED a p\u0159em\u011Bny l\u00E1tek", "Pohyb t\u011Bles", "\u017Divot rostlin a \u017Eivo\u010Dich\u016F" },
                "Chemie se zab\u00FDv\u00E1 l\u00E1tkami a jejich p\u0159em\u011Bnami."),
            Q("\u010C\u00EDm je t\u011Bleso slo\u017Eeno?",
                new[] { "Z l\u00E1tek", "Z energie", "Z teploty" },
                "T\u011Bleso je slo\u017Eeno z l\u00E1tek (nap\u0159. sklenice z k\u0159emenn\u00E9ho p\u00EDsku)."),
            Q("Jak\u00E1 je jednotka hmotnosti v chemii?",
                new[] { "Gram (g)", "Metr (m)", "Sekunda (s)" },
                "Hmotnost m\u011B\u0159\u00EDme v gramech (g), objem v mililitrech."),
            Q("Kolik skupenstv\u00ED maj\u00ED l\u00E1tky?",
                new[] { "T\u0159i - pevn\u00E9, kapaln\u00E9, plynn\u00E9", "Dv\u011B - pevn\u00E9, kapaln\u00E9", "\u010Cty\u0159i" },
                "L\u00E1tky maj\u00ED t\u0159i skupenstv\u00ED: pevn\u00E9, kapaln\u00E9 a plynn\u00E9."),
            Q("Co se sm\u00ED d\u011Blat v laborato\u0159i?",
                new[] { "Pracovat podle n\u00E1vodu s ochrann\u00FDmi pom\u016Fckami", "Ochutn\u00E1vat chemik\u00E1lie", "P\u0159ivo\u0148ovat p\u0159\u00EDmo k n\u00E1dob\u011B" },
                "V laborato\u0159i se dodr\u017Euj\u00ED pravidla bezpe\u010Dnosti - chr\u00E1n\u00ED to zdrav\u00ED."),
            Q("Co znamen\u00E1 t\u00E1n\u00ED?",
                new[] { "P\u0159echod pevn\u00E9 l\u00E1tky na kapalnou", "P\u0159echod kapaliny na plyn", "Zm\u011Bna barvy" },
                "T\u00E1n\u00ED je p\u0159echod pevn\u00E9ho skupenstv\u00ED na kapaln\u00E9."),
            Q("Jak se \u0159ed\u00ED kyselina?",
                new[] { "Kyselina se lije do vody", "Voda se lije do kyseliny", "M\u00EDch\u00E1 se oboj\u00ED sou\u010Dasn\u011B" },
                "V\u017Edy se lije kyselina do vody - jinak hroz\u00ED prudk\u00E1 reakce a polit\u00ED."),
            Q("Je zm\u011Bna skupenstv\u00ED chemick\u00E1 reakce?",
                new[] { "Ne, je to fyzik\u00E1ln\u00ED d\u011Bj", "Ano, je chemick\u00E1", "Je to slou\u010Denina" },
                "P\u0159i zm\u011Bn\u011B skupenstv\u00ED se nem\u011Bn\u00ED slo\u017Een\u00ED l\u00E1tky - je to fyzik\u00E1ln\u00ED d\u011Bj."),
        };
    }

    // ---- 2) Slozeni latky ----------------------------------------------

    public static LessonTopic SlozeniLatky()
    {
        return new LessonTopic(
            "Slo\u017Een\u00ED l\u00E1tky",
            "Atomy, molekuly, prvky a slou\u010Deniny",
            "Tip: atom je nejmen\u0161\u00ED \u010D\u00E1st prvku. Molekula je skupina atom\u016F spojen\u00E1 chemickou vazbou. Slou\u010Denina m\u00E1 v\u00EDce ne\u017E jeden prvek.",
            new[]
            {
                "Atom",
                "Molekula",
                "Prvek",
                "Slou\u010Denina",
                "Sm\u011Bs",
                "Chemick\u00FD vzorec",
                "Chemick\u00E1 vazba",
            },
            new[]
            {
                "Atom je nejmen\u0161\u00ED \u010D\u00E1stice, kter\u00E1 si zachov\u00E1v\u00E1 vlastnosti prvku. Skl\u00E1d\u00E1 se z j\u00E1dra (protony a neutrony) a elektron\u016F.",
                "Molekula je skupina atom\u016F spojen\u00FDch chemickou vazbou (voda H\u2082O).",
                "Prvek m\u00E1 atomy jednoho druhu (kysl\u00EDk, \u017Eelezo). V periodick\u00E9 tabulce je kolem 118 prvk\u016F.",
                "Slou\u010Denina je l\u00E1tka z atom\u016F dvou nebo v\u00EDce prvk\u016F (voda H\u2082O, s\u016Fl NaCl).",
                "Sm\u011Bs m\u00E1 v\u00EDce l\u00E1tek, kter\u00E9 spolu chemicky nereaguj\u00ED (vzduch, slan\u00E1 voda).",
                "Chemick\u00FD vzorec vyjad\u0159uje slo\u017Een\u00ED: H\u2082O = dva atomy vod\u00EDku a jeden kysl\u00EDku.",
                "Chemick\u00E1 vazba dr\u017E\u00ED atomy u sebe. Iontov\u00E1 je mezi ionty (Na\u207A a Cl\u207B), kovalentn\u00ED je sd\u00EDlen\u00ED elektron\u016F.",
            },
            SlozeniBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] SlozeniBank()
    {
        return new QuizQuestion[]
        {
            Q("Je molekula men\u0161\u00ED ne\u017E atom?",
                new[] { "Ne, molekula je z atom\u016F", "Ano, je men\u0161\u00ED", "Jsou stejn\u011B velk\u00E9" },
                "Molekula se skl\u00E1d\u00E1 z atom\u016F - je v\u011Bt\u0161\u00ED ne\u017E atom."),
            Q("Jak\u00FD je chemick\u00FD vzorec vody?",
                new[] { "H\u2082O", "HO\u2082", "H\u2082O\u2082" },
                "Voda je H\u2082O - dva atomy vod\u00EDku a jeden kysl\u00EDku."),
            Q("Je vzduch sm\u011Bs?",
                new[] { "Ano", "Ne", "Je to slou\u010Denina" },
                "Vzduch je sm\u011Bs plynn\u00FDch l\u00E1tek (dus\u00EDk, kysl\u00EDk, oxid uhli\u010Dit\u00FD)."),
            Q("Kolik atom\u016F vod\u00EDku je v molekule H\u2082O?",
                new[] { "Dva", "Jeden", "T\u0159i" },
                "H\u2082O - \u010D\u00EDslo 2 za vod\u00EDkem znamen\u00E1 dva atomy."),
            Q("Jak\u00FD je chemick\u00FD vzorec kuchy\u0148sk\u00E9 soli (chlorid sodn\u00FD)?",
                new[] { "NaCl", "NaCl\u2082", "Na\u2082Cl" },
                "Chlorid sodn\u00FD je NaCl - jeden atom sod\u00EDku a jeden chloru."),
            Q("Co je prvek?",
                new[] { "L\u00E1tka z atom\u016F jednoho druhu", "Sm\u011Bs atom\u016F", "Slou\u010Denina" },
                "Prvek je l\u00E1tka z atom\u016F jednoho druhu (nap\u0159. kysl\u00EDk O\u2082, \u017Eelezo Fe)."),
            Q("Je oxid uhli\u010Dit\u00FD sm\u011Bs?",
                new[] { "Ne, je to slou\u010Denina", "Ano, je to sm\u011Bs", "Je to prvek" },
                "Oxid uhli\u010Dit\u00FD (CO\u2082) je slou\u010Denina - m\u00E1 dva prvky: uhl\u00EDk a kysl\u00EDk."),
            Q("Co je slou\u010Denina?",
                new[] { "L\u00E1tka z atom\u016F dvou a v\u00EDce prvk\u016F", "Sm\u011Bs dvou prvk\u016F", "Prvek ve vod\u011B" },
                "Slou\u010Denina je chemicky v\u00E1zan\u00E1 l\u00E1tka dvou nebo v\u00EDce prvk\u016F (H\u2082O, NaCl)."),
            Q("Kter\u00E1 \u010D\u00E1stice je nejmen\u0161\u00ED?",
                new[] { "Atom", "Molekula", "Sm\u011Bs" },
                "Atom je nejmen\u0161\u00ED \u010D\u00E1stice prvku - d\u011Bl\u00ED se jen na protony, neutrony a elektrony."),
            Q("Jak se naz\u00FDv\u00E1 \u010D\u00E1stice slo\u017Een\u00E1 z proton\u016F a neutron\u016F v atomu?",
                new[] { "J\u00E1dro", "Molekula", "Ion" },
                "J\u00E1dro atomu obsahuje protony a neutrony, kolem n\u011Bj ob\u00EDhaj\u00ED elektrony."),
            Q("Jak\u00FD je chemick\u00FD vzorec molekuly kysl\u00EDku?",
                new[] { "O\u2082", "O", "O\u2083" },
                "Kysl\u00EDk tvo\u0159\u00ED dvouatomov\u00E9 molekuly O\u2082. O\u2083 je ozon."),
        };
    }

    // ---- 3) Prvky ------------------------------------------------------

    public static LessonTopic Prvky()
    {
        return new LessonTopic(
            "Prvky",
            "Periodick\u00E1 tabulka, zna\u010Dky prvk\u016F a kovy",
            "Tip: zna\u010Dky prvk\u016F vyjad\u0159uj\u00ED n\u00E1zev (velk\u00E9 p\u00EDsmeno, u dvoup\u00EDsmenn\u00FDch druh\u00E9 mal\u00E9). Kovy vedou proud a teplo, nekovy v\u011Bt\u0161inou ne.",
            new[]
            {
                "Periodick\u00E1 tabulka",
                "Zna\u010Dky prvk\u016F",
                "Kovy a nekovy",
                "Vod\u00EDk a kysl\u00EDk",
                "Kovov\u00E9 vlastnosti",
                "Slitiny",
                "Halogeny",
            },
            new[]
            {
                "Periodick\u00E1 tabulka \u0159ad\u00ED prvky podle protonov\u00E9ho \u010D\u00EDsla. Skupiny jsou svisle, periody vodorovn\u011B.",
                "Ka\u017Ed\u00FD prvek m\u00E1 zna\u010Dku (Fe, O, Cu). Prvn\u00ED p\u00EDsmeno velk\u00E9, u dvoup\u00EDsmenn\u00FDch je druh\u00E9 mal\u00E9 (Cu, Ag).",
                "Kovy vedou proud a teplo, jsou kujn\u00E9 a leskl\u00E9 (Fe, Cu, Al). Nekovy nevedou (O, S, C).",
                "Vod\u00EDk (H) je nejleh\u010D\u00ED prvek, kysl\u00EDk (O) tvo\u0159\u00ED 21 % vzduchu.",
                "Kovy: \u017Eelezo Fe (magnetick\u00E9), m\u011B\u010F Cu (vodiv\u00E1), hlin\u00EDk Al (lehk\u00FD).",
                "Slitiny: ocel (Fe + C), mosaz (Cu + Zn), bronz (Cu + Sn). Rtu\u0165 Hg je kapaln\u00FD kov.",
                "Halogeny: fluor F, chlor Cl, brom Br, j\u00F3d I. Reaguj\u00ED s kovy a tvo\u0159\u00ED soli (NaCl).",
            },
            PrvkyBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] PrvkyBank()
    {
        return new QuizQuestion[]
        {
            Q("Jak\u00E1 je zna\u010Dka \u017Eeleza?",
                new[] { "Fe", "Ir", "Zn" },
                "Fe - z latinsk\u00E9ho ferrum. Ir je iridium, Zn zinek."),
            Q("Jak\u00E1 je zna\u010Dka m\u011Bdi?",
                new[] { "Cu", "Co", "C" },
                "Cu - z latinsk\u00E9ho cuprum. Co je kobalt, C uhl\u00EDk."),
            Q("Jak\u00E1 je zna\u010Dka vod\u00EDku?",
                new[] { "H", "He", "Hg" },
                "H je vod\u00EDk, He helium, Hg rtu\u0165."),
            Q("Jak\u00E1 je zna\u010Dka kysl\u00EDku?",
                new[] { "O", "Os", "Au" },
                "O je kysl\u00EDk, Os osmium, Au zlato."),
            Q("Kter\u00FD prvek je kov?",
                new[] { "\u017Delezo", "Kysl\u00EDk", "S\u00EDra" },
                "\u017Delezo je kov - lesk, veden\u00ED proudu, kujnost."),
            Q("Kter\u00FD prvek je tekut\u00FD kov?",
                new[] { "Rtu\u0165", "\u017Delezo", "Chlor" },
                "Rtu\u0165 (Hg) je jedin\u00FD kov kapaln\u00FD za pokojov\u00E9 teploty."),
            Q("Jak\u00E1 je zna\u010Dka sod\u00EDku?",
                new[] { "Na", "Ni", "N" },
                "Na - z latinsk\u00E9ho natrium. Ni je nikl, N dus\u00EDk."),
            Q("Jak\u00E1 je zna\u010Dka drasl\u00EDku?",
                new[] { "K", "Ca", "Kr" },
                "K - z latinsk\u00E9ho kalium. Ca je v\u00E1pn\u00EDk, Kr krypton."),
            Q("Jak\u00E1 je zna\u010Dka chloru?",
                new[] { "Cl", "C", "Ca" },
                "Cl je chlor, C uhl\u00EDk, Ca v\u00E1pn\u00EDk."),
            Q("Co je ocel?",
                new[] { "Slitina \u017Eeleza a uhl\u00EDku", "Slitina m\u011Bdi a c\u00EDnu", "Slitina m\u011Bdi a zinku" },
                "Ocel je slitina \u017Eeleza a uhl\u00EDku. Bronz je m\u011B\u010F + c\u00EDn, mosaz m\u011B\u010F + zinek."),
            Q("Co je bronz?",
                new[] { "Slitina m\u011Bdi a c\u00EDnu", "Slitina \u017Eeleza a uhl\u00EDku", "Slitina hlin\u00EDku a m\u011Bdi" },
                "Bronz je slitina m\u011Bdi a c\u00EDnu."),
            Q("Kter\u00FD prvek je v periodick\u00E9 tabulce prvn\u00ED?",
                new[] { "Vod\u00EDk", "Kysl\u00EDk", "Uhl\u00EDk" },
                "Vod\u00EDk (H) m\u00E1 protonov\u00E9 \u010D\u00EDslo 1, je prvn\u00ED."),
            Q("Kter\u00E1 zna\u010Dka pat\u0159\u00ED zlatu?",
                new[] { "Au", "Ag", "Al" },
                "Au - z latinsk\u00E9ho aurum - zlato. Ag je st\u0159\u00EDbro, Al hlin\u00EDk."),
            Q("Kter\u00E1 zna\u010Dka pat\u0159\u00ED v\u00E1pn\u00EDku?",
                new[] { "Ca", "C", "Cu" },
                "Ca - calcium - v\u00E1pn\u00EDk. C je uhl\u00EDk, Cu m\u011B\u010F."),
        };
    }

    // ---- 4) Slouceniny -------------------------------------------------

    public static LessonTopic Slouceniny()
    {
        return new LessonTopic(
            "Slou\u010Deniny",
            "Oxidy, halovod\u00EDky a dal\u0161\u00ED typy slou\u010Denin",
            "Tip: oxid je slou\u010Denina s kysl\u00EDkem (CO\u2082, CaO). Halovod\u00EDk je vod\u00EDk a halogen (HCl).",
            new[]
            {
                "Oxidy",
                "Oxid uhli\u010Dit\u00FD",
                "Oxid v\u00E1penat\u00FD",
                "Halovod\u00EDky",
                "Voda jako slou\u010Denina",
                "Dvouprvkov\u00E9 slou\u010Deniny",
            },
            new[]
            {
                "Oxid je dvouprvkov\u00E1 slou\u010Denina kysl\u00EDku s jin\u00FDm prvkem (CO\u2082, CaO, H\u2082O, SO\u2082).",
                "Oxid uhli\u010Dit\u00FD (CO\u2082) vzn\u00EDk\u00E1 ho\u0159en\u00EDm uhl\u00EDku a organick\u00FDch l\u00E1tek. Je to bezbarv\u00FD plyn.",
                "Oxid v\u00E1penat\u00FD (CaO) vznik\u00E1 p\u00E1len\u00EDm v\u00E1pence (CaCO\u2083). S vodou reaguje a tvo\u0159\u00ED hydroxid v\u00E1penat\u00FD.",
                "Halovod\u00EDky jsou vod\u00EDk + halogen: HCl (kyselina chlorovod\u00EDkov\u00E1), HBr, HF, HI.",
                "Voda (H\u2082O) je oxid vod\u00EDku. P\u0159i teplot\u011B 100 \u00B0C v\u0159e, p\u0159i 0 \u00B0C tuhne.",
                "Dvouprvkov\u00E9 slou\u010Deniny m\u00EDvaj\u00ED koncovku -id (chlorid, oxid, sulfid) nebo -an (uhli\u010Ditan, dusi\u010Dnan).",
            },
            SlouceninyBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] SlouceninyBank()
    {
        return new QuizQuestion[]
        {
            Q("Co je oxid?",
                new[] { "Slou\u010Denina s kysl\u00EDkem a dal\u0161\u00EDm prvkem", "Slou\u010Denina s vod\u00EDkem", "Sm\u011Bs kysl\u00EDku" },
                "Oxid je dvouprvkov\u00E1 slou\u010Denina - kysl\u00EDk + jin\u00FD prvek (CO\u2082, CaO)."),
            Q("Jak\u00FD je chemick\u00FD vzorec oxidu uhli\u010Dit\u00E9ho?",
                new[] { "CO\u2082", "CO", "C\u2082O" },
                "Oxid uhli\u010Dit\u00FD je CO\u2082, oxid uhelnat\u00FD je CO."),
            Q("Co vznik\u00E1 ho\u0159en\u00EDm uhl\u00EDku v kysl\u00EDku?",
                new[] { "Oxid uhli\u010Dit\u00FD", "Voda", "Oxid v\u00E1penat\u00FD" },
                "Uhl\u00EDk + kysl\u00EDk \u2192 oxid uhli\u010Dit\u00FD (CO\u2082)."),
            Q("Jak\u00FD je vzorec oxidu v\u00E1penat\u00E9ho?",
                new[] { "CaO", "CaCO\u2083", "Ca\u2082O" },
                "CaO je oxid v\u00E1penat\u00FD. CaCO\u2083 je uhli\u010Ditan v\u00E1penat\u00FD (v\u00E1penec)."),
            Q("Co vznikne p\u00E1len\u00EDm v\u00E1pence?",
                new[] { "Oxid v\u00E1penat\u00FD a oxid uhli\u010Dit\u00FD", "Voda a oxid uhli\u010Dit\u00FD", "Oxid v\u00E1penat\u00FD a kysl\u00EDk" },
                "CaCO\u2083 p\u0159i vysok\u00E9 teplot\u011B: CaCO\u2083 \u2192 CaO + CO\u2082."),
            Q("Jak\u00FD je vzorec kyseliny chlorovod\u00EDkov\u00E9?",
                new[] { "HCl", "H\u2082Cl", "ClH\u2082" },
                "Kyselina chlorovod\u00EDkov\u00E1 je HCl - vod\u00EDk a chlor."),
            Q("Voda je oxid:",
                new[] { "vod\u00EDku", "kysl\u00EDku", "uhli\u010Dit\u00FD" },
                "Voda H\u2082O je oxid vod\u00EDku."),
            Q("P\u0159i jak\u00E9 teplot\u011B v\u0159e voda?",
                new[] { "100 \u00B0C", "0 \u00B0C", "50 \u00B0C" },
                "Voda v\u0159e p\u0159i 100 \u00B0C za norm\u00E1ln\u00EDho tlaku."),
            Q("Co je halovod\u00EDk?",
                new[] { "Slou\u010Denina vod\u00EDku a halogenu", "Oxid vod\u00EDku", "Slou\u010Denina s kovem" },
                "Halovod\u00EDky: HCl, HF, HBr, HI - vod\u00EDk + halogen."),
            Q("Jak\u00FD je vzorec oxidu s\u00EDry \u0161estimocn\u00E9?",
                new[] { "SO\u2083", "SO\u2082", "S\u2082O" },
                "Oxid s\u00EDry \u0161estimocn\u00E9 je SO\u2083. SO\u2082 je oxid s\u00EDry \u010Dty\u0159mocn\u00FD."),
            Q("Kter\u00E1 slou\u010Denina je oxid?",
                new[] { "CO\u2082", "NaCl", "NaOH" },
                "CO\u2082 m\u00E1 kysl\u00EDk a jin\u00FD prvek - je to oxid."),
            Q("Jak\u00FD plyn je oxid uhelnat\u00FD (CO)?",
                new[] { "Jedovat\u00FD plyn", "Ne\u0161kodn\u00FD plyn", "Kysl\u00EDk" },
                "Oxid uhelnat\u00FD (CO) je jedovat\u00FD plyn z nedokonal\u00E9ho ho\u0159en\u00ED."),
        };
    }

    // ---- 5) Nazvoslovi -------------------------------------------------

    public static LessonTopic Nazvoslovi()
    {
        return new LessonTopic(
            "N\u00E1zvoslov\u00ED",
            "Z\u00E1sady n\u00E1zvoslov\u00ED anorganick\u00FDch slou\u010Denin - oxidy, hydroxidy, kyseliny",
            "Tip: u vzorc\u016F se po\u010Det atom\u016F pozn\u00E1 z index\u016F, v n\u00E1zvu z p\u0159edpon -n\u00FD, 'nat\u00FD, 'i\u010Dit\u00FD.",
            new[]
            {
                "Z\u00E1klad n\u00E1zvoslov\u00ED",
                "Oxidy",
                "Hydroxidy",
                "Bezkysl\u00EDkat\u00E9 kyseliny",
                "Kysl\u00EDkat\u00E9 kyseliny",
                "Mocenstv\u00ED",
                "P\u0159edpony -n\u00FD a -nat\u00FD",
                "P\u0159edpony -i\u010Dit\u00FD a -i\u010Dn\u00FD",
            },
            new[]
            {
                "V n\u00E1zvu slou\u010Deniny je v\u017Edy prvn\u00ED atom s kladn\u011Bj\u0161\u00EDm oxida\u010Dn\u00EDm \u010D\u00EDslem (kov nebo vod\u00EDk), pak v\u00EDce elektronegativn\u00ED \u010D\u00E1st.",
                "Oxid = kysl\u00EDk + prvek. Vzorec CO\u2082, n\u00E1zev oxid uhli\u010Dit\u00FD.",
                "Hydroxid = OH + kov. NaOH = hydroxid sodn\u00FD, Ca(OH)\u2082 = hydroxid v\u00E1penat\u00FD.",
                "Bezkysl\u00EDkat\u00E9 kyseliny kysl\u00EDk nemaj\u00ED: HCl, HBr, HF, H\u2082S (kyselina s\u00EDrovod\u00EDkov\u00E1).",
                "Kysl\u00EDkat\u00E9 kyseliny obsahuj\u00ED kysl\u00EDk: HNO\u2083 dusi\u010Dn\u00E1, H\u2082SO\u2084 s\u00EDrov\u00E1, H\u2083PO\u2084 fosfore\u010Dn\u00E1, H\u2082CO\u2083 uhli\u010Dit\u00E1.",
                "Mocenstv\u00ED ur\u010Duje po\u010Det vazeb. S\u00EDra m\u00E1 IV a VI, dus\u00EDk III a V, \u017Eelezo II a III, m\u011B\u010F I a II.",
                "Kdy\u017E m\u00E1 prvek v\u00EDce mocenstv\u00ED, p\u0159id\u00E1 se p\u0159edpona: \u017Eelezo II \u2192 \u017Eeleznat\u00FD, \u017Eelezo III \u2192 \u017Eelezit\u00FD.",
                "Kysl\u00EDkat\u00E9 anionty: m\u00E9n\u011B kysl\u00EDku m\u00E1 'it\u201D: dusitan dusi\u010Dit\u00FD (NO\u2082\u207B). V\u00EDce kysl\u00EDku m\u00E1 'at\u201D: dusi\u010Dnan dusi\u010Dn\u00FD (NO\u2083\u207B).",
            },
            NazvosloviBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] NazvosloviBank()
    {
        return new QuizQuestion[]
        {
            Q("Jak se naz\u00FDv\u00E1 CaO?",
                new[] { "Oxid v\u00E1penat\u00FD", "Hydroxid v\u00E1penat\u00FD", "S\u00EDran v\u00E1penat\u00FD" },
                "CaO je oxid v\u00E1penat\u00FD (v\u00E1pn\u00EDk a kysl\u00EDk)."),
            Q("Jak se naz\u00FDv\u00E1 NaOH?",
                new[] { "Hydroxid sodn\u00FD", "Oxid sodn\u00FD", "Chlorid sodn\u00FD" },
                "NaOH je hydroxid sodn\u00FD (sod\u00EDk + OH)."),
            Q("Jak se naz\u00FDv\u00E1 HCl?",
                new[] { "Kyselina chlorovod\u00EDkov\u00E1", "Kyselina s\u00EDrovod\u00EDkov\u00E1", "Chlorid vod\u00EDkov\u00FD" },
                "HCl je kyselina chlorovod\u00EDkov\u00E1 - bezkysl\u00EDkat\u00E1 kyselina."),
            Q("Jak se naz\u00FDv\u00E1 H\u2082SO\u2084?",
                new[] { "Kyselina s\u00EDrov\u00E1", "Kyselina si\u0159i\u010Dit\u00E1", "Oxid s\u00EDry" },
                "H\u2082SO\u2084 je kyselina s\u00EDrov\u00E1 - dva atomy vod\u00EDku, s\u00EDra a \u010Dty\u0159i kysl\u00EDku."),
            Q("Jak se naz\u00FDv\u00E1 HNO\u2083?",
                new[] { "Kyselina dusi\u010Dn\u00E1", "Kyselina dusit\u00E1", "Kyselina dusi\u010Dit\u00E1" },
                "HNO\u2083 je kyselina dusi\u010Dn\u00E1 - m\u00E1 t\u0159i atomy kysl\u00EDku, proto koncovka -dn\u00E1."),
            Q("Kter\u00E1 slou\u010Denina je hydroxid?",
                new[] { "KOH", "HCl", "SO\u2083" },
                "KOH je hydroxid draseln\u00FD (drasl\u00EDk + OH)."),
            Q("Jak\u00E9 mocenstv\u00ED m\u00E1 s\u00EDra v H\u2082SO\u2084?",
                new[] { "VI", "IV", "II" },
                "V H\u2082SO\u2084 m\u00E1 s\u00EDra mocenstv\u00ED VI (oxida\u010Dn\u00ED \u010D\u00EDslo)."),
            Q("Jak se naz\u00FDv\u00E1 H\u2082CO\u2083?",
                new[] { "Kyselina uhli\u010Dit\u00E1", "Kyselina uhli\u010Dn\u00E1", "Oxid uhli\u010Dit\u00FD" },
                "H\u2082CO\u2083 je kyselina uhli\u010Dit\u00E1 - vznik\u00E1 rozpou\u0161t\u011Bn\u00EDm CO\u2082 ve vod\u011B."),
            Q("Jak se naz\u00FDv\u00E1 Fe\u2082O\u2083?",
                new[] { "Oxid \u017Eelezit\u00FD", "Oxid \u017Eeleznat\u00FD", "Hydroxid \u017Eelezit\u00FD" },
                "Fe\u2082O\u2083 je oxid \u017Eelezit\u00FD - \u017Eelezo m\u00E1 mocenstv\u00ED III."),
            Q("Jak se naz\u00FDv\u00E1 FeO?",
                new[] { "Oxid \u017Eeleznat\u00FD", "Oxid \u017Eelezit\u00FD", "Oxid \u017Eeleza" },
                "FeO je oxid \u017Eeleznat\u00FD - \u017Eelezo m\u00E1 mocenstv\u00ED II."),
            Q("Jak se naz\u00FDv\u00E1 H\u2083PO\u2084?",
                new[] { "Kyselina fosfore\u010Dn\u00E1", "Kyselina fosforit\u00E1", "Oxid fosfore\u010Dn\u00FD" },
                "H\u2083PO\u2084 je kyselina fosfore\u010Dn\u00E1."),
            Q("Kter\u00E1 kyselina je bezkysl\u00EDkat\u00E1?",
                new[] { "HCl", "HNO\u2083", "H\u2082SO\u2084" },
                "HCl neobsahuje kysl\u00EDk - je bezkysl\u00EDkat\u00E1."),
            Q("Jak se naz\u00FDv\u00E1 KOH?",
                new[] { "Hydroxid draseln\u00FD", "Oxid draseln\u00FD", "Kyselina draseln\u00E1" },
                "KOH je hydroxid draseln\u00FD."),
            Q("Jak se naz\u00FDv\u00E1 H\u2082S?",
                new[] { "Kyselina s\u00EDrovod\u00EDkov\u00E1", "Oxid s\u00EDry", "Sulfid vod\u00EDku" },
                "H\u2082S je kyselina s\u00EDrovod\u00EDkov\u00E1 - p\u00E1chnouc\u00ED plyn."),
            Q("Jak se naz\u00FDv\u00E1 HNO\u2082?",
                new[] { "Kyselina dusit\u00E1", "Kyselina dusi\u010Dn\u00E1", "Kyselina si\u0159i\u010Dit\u00E1" },
                "HNO\u2082 je kyselina dusit\u00E1 - m\u00E1 dva atomy kysl\u00EDku, koncovka -it\u00E1."),
            Q("Jak se naz\u00FDv\u00E1 Ca(OH)\u2082?",
                new[] { "Hydroxid v\u00E1penat\u00FD", "Oxid v\u00E1penat\u00FD", "Hydroxid v\u00E1penit\u00FD" },
                "Ca(OH)\u2082 je hydroxid v\u00E1penat\u00FD - ha\u0161en\u00E9 v\u00E1pno."),
Q("Jak\u00E9 oxida\u010Dn\u00ED \u010D\u00EDslo m\u00E1 mangan v KMnO\u2084?",
    new[] { "VII", "VI", "IV" },
    "Drasl\u00EDk m\u00E1 I, kysl\u00EDk -II. Sou\u010Det mus\u00ED b\u00FDt 0: 1 + x + 4\u00B7(-2) = 0, tak\u017Ee x = VII."),
Q("Jak se naz\u00FDv\u00E1 FeCl\u2083?",
    new[] { "Chlorid \u017Eelezit\u00FD", "Chlorid \u017Eeleznat\u00FD", "Chlorid \u017Eeleza" },
    "\u017Delezo m\u00E1 mocenstv\u00ED III (podle indexu 3 u chloru), proto -it\u00FD."),
Q("Jak se naz\u00FDv\u00E1 PbO\u2082?",
    new[] { "Oxid olovi\u010Dit\u00FD", "Oxid olovnat\u00FD", "Oxid olova" },
    "Olovo m\u00E1 mocenstv\u00ED IV, proto koncovka -i\u010Dit\u00FD."),
Q("Jak\u00FD vzorec m\u00E1 oxid s\u00EDrov\u00FD (s\u00EDra VI)?",
    new[] { "SO\u2083", "SO\u2082", "S\u2082O\u2083" },
    "S\u00EDra VI a kysl\u00EDk II: nejmen\u0161\u00ED spole\u010Dn\u00FD n\u00E1sobek je 6, proto SO\u2083."),
Q("Jak se naz\u00FDv\u00E1 H\u2082SO\u2083?",
    new[] { "Kyselina si\u0159i\u010Dit\u00E1", "Kyselina s\u00EDrov\u00E1", "Kyselina sirn\u00E1" },
    "T\u0159i kysl\u00EDky znamenaj\u00ED koncovku -i\u010Dit\u00E1, s\u00EDra IV odpov\u00EDd\u00E1 -i\u010Dit\u00FD/-i\u010Dit\u00E1."),
Q("Kter\u00E9 oxida\u010Dn\u00ED \u010D\u00EDslo odpov\u00EDd\u00E1 koncovce -nat\u00FD?",
    new[] { "II", "III", "I" },
    "Koncovky: -n\u00FD (I), -nat\u00FD (II), -it\u00FD (III), -i\u010Dit\u00FD (IV), -i\u010Dn\u00FD/-e\u010Dn\u00FD (V), -ov\u00FD (VI), -ist\u00FD (VII)."),

        };
    }

    // ---- 6) Nazvoslovi soli --------------------------------------------

    public static LessonTopic NazvosloviSoli()
    {
        return new LessonTopic(
            "N\u00E1zvoslov\u00ED sol\u00ED",
            "Soli: chloridy, dusi\u010Dnany, s\u00EDrany, uhli\u010Ditany a fosfore\u010Dnany",
            "Tip: s\u016Fl je kationt kovu (nebo NH\u2084\u207A) a aniont kyseliny. 'id\u201D = z bezkysl\u00EDkat\u00E9 kyseliny, 'it\u201D = m\u00E9n\u011B kysl\u00EDku, 'at\u201D = v\u00EDce kysl\u00EDku.",
            new[]
            {
                "Co je s\u016Fl",
                "Chloridy",
                "Dusi\u010Dnany a dusitany",
                "S\u00EDrany a si\u0159i\u010Ditany",
                "Uhli\u010Ditany",
                "Fosfore\u010Dnany",
                "Kysel\u00E9 soli",
                "Kation a anion",
            },
            new[]
            {
                "S\u016Fl vznik\u00E1 nahrazen\u00EDm vod\u00EDku v kyselin\u011B kovem: HCl + NaOH \u2192 NaCl + H\u2082O.",
                "Chloridy vznikaj\u00ED z HCl (aniont Cl\u207B): NaCl chlorid sodn\u00FD, KCl draseln\u00FD, CaCl\u2082 v\u00E1penat\u00FD.",
                "Dusi\u010Dnan - aniont NO\u2083\u207B (z HNO\u2083): NaNO\u2083 dusi\u010Dnan sodn\u00FD. Dusitan - NO\u2082\u207B (z HNO\u2082).",
                "S\u00EDran - aniont SO\u2084\u00B2\u207B (z H\u2082SO\u2084): CuSO\u2084 s\u00EDran m\u011B\u010Fnat\u00FD. Si\u0159i\u010Ditan - SO\u2083\u00B2\u207B.",
                "Uhli\u010Ditan - aniont CO\u2083\u00B2\u207B (z H\u2082CO\u2083): CaCO\u2083 v\u00E1penat\u00FD (v\u00E1penec), Na\u2082CO\u2083 sodn\u00FD (soda).",
                "Fosfore\u010Dnan (PO\u2084\u00B3\u207B) - z H\u2083PO\u2084: Ca\u2083(PO\u2084)\u2082, Na\u2083PO\u2084. Vyu\u017E\u00EDv\u00E1 se v hnojivech.",
                "Kysel\u00E9 soli maj\u00ED \u010D\u00E1st vod\u00EDku nahrazenu: NaHCO\u2083 hydrogenuhli\u010Ditan sodn\u00FD (jedl\u00E1 soda).",
                "Mocenstv\u00ED aniontu ur\u010Duje po\u010Det kationt\u016F ve vzorci: CaCl\u2082 (Ca\u00B2\u207A + 2 Cl\u207B), Al\u2082(SO\u2084)\u2083.",
            },
            NazvosloviSoliBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] NazvosloviSoliBank()
    {
        return new QuizQuestion[]
        {
            Q("Jak se naz\u00FDv\u00E1 NaCl?",
                new[] { "Chlorid sodn\u00FD", "Chlorid v\u00E1pn\u00EDk", "S\u00EDran sodn\u00FD" },
                "NaCl je chlorid sodn\u00FD - kuchy\u0148sk\u00E1 s\u016Fl."),
            Q("Jak se naz\u00FDv\u00E1 CaCl\u2082?",
                new[] { "Chlorid v\u00E1penat\u00FD", "Chlorid sodn\u00FD", "Uhli\u010Ditan v\u00E1penat\u00FD" },
                "CaCl\u2082 je chlorid v\u00E1penat\u00FD - v\u00E1pn\u00EDk m\u00E1 mocenstv\u00ED II, proto dva chloridy."),
            Q("Jak se naz\u00FDv\u00E1 CaCO\u2083?",
                new[] { "Uhli\u010Ditan v\u00E1penat\u00FD", "Oxid v\u00E1penat\u00FD", "Chlorid v\u00E1penat\u00FD" },
                "CaCO\u2083 je uhli\u010Ditan v\u00E1penat\u00FD - hlavn\u00ED sou\u010D\u00E1st v\u00E1pence a mramoru."),
            Q("Jak se naz\u00FDv\u00E1 CuSO\u2084?",
                new[] { "S\u00EDran m\u011B\u010Fnat\u00FD", "Chlorid m\u011B\u010Fnat\u00FD", "Oxid m\u011B\u010Fnat\u00FD" },
                "CuSO\u2084 je s\u00EDran m\u011B\u010Fnat\u00FD - modr\u00E1 skalice."),
            Q("Jak se naz\u00FDv\u00E1 NaNO\u2083?",
                new[] { "Dusi\u010Dnan sodn\u00FD", "Dusitan sodn\u00FD", "S\u00EDran sodn\u00FD" },
                "NaNO\u2083 je dusi\u010Dnan sodn\u00FD - aniont NO\u2083\u207B."),
            Q("Jak se naz\u00FDv\u00E1 Na\u2082CO\u2083?",
                new[] { "Uhli\u010Ditan sodn\u00FD", "Hydrogenuhli\u010Ditan sodn\u00FD", "Dusi\u010Dnan sodn\u00FD" },
                "Na\u2082CO\u2083 je uhli\u010Ditan sodn\u00FD (soda). NaHCO\u2083 je hydrogenuhli\u010Ditan sodn\u00FD."),
            Q("Jak se naz\u00FDv\u00E1 FeCl\u2083?",
                new[] { "Chlorid \u017Eelezit\u00FD", "Chlorid \u017Eeleznat\u00FD", "Chlorid \u017Eeleza" },
                "FeCl\u2083 - \u017Eelezo m\u00E1 mocenstv\u00ED III - chlorid \u017Eelezit\u00FD."),
            Q("Jak se naz\u00FDv\u00E1 FeCl\u2082?",
                new[] { "Chlorid \u017Eeleznat\u00FD", "Chlorid \u017Eelezit\u00FD", "Chlorid \u017Eeleza" },
                "FeCl\u2082 - \u017Eelezo m\u00E1 mocenstv\u00ED II - chlorid \u017Eeleznat\u00FD."),
            Q("Jak se naz\u00FDv\u00E1 NaHCO\u2083?",
                new[] { "Hydrogenuhli\u010Ditan sodn\u00FD", "Uhli\u010Ditan sodn\u00FD", "Hydroxid sodn\u00FD" },
                "NaHCO\u2083 je hydrogenuhli\u010Ditan sodn\u00FD - jedl\u00E1 soda, kysel\u00E1 s\u016Fl."),
            Q("Jak\u00E1 s\u016Fl vznik\u00E1 z kyseliny s\u00EDrov\u00E9?",
                new[] { "S\u00EDran", "Chlorid", "Dusi\u010Dnan" },
                "Z H\u2082SO\u2084 vznikaj\u00ED s\u00EDrany, nap\u0159. s\u00EDran m\u011B\u010Fnat\u00FD CuSO\u2084."),
            Q("Jak se naz\u00FDv\u00E1 KNO\u2083?",
                new[] { "Dusi\u010Dnan draseln\u00FD", "Chlorid draseln\u00FD", "Uhli\u010Ditan draseln\u00FD" },
                "KNO\u2083 je dusi\u010Dnan draseln\u00FD - ledek draseln\u00FD, hnojivo."),
            Q("Z kter\u00E9 kyseliny vznik\u00E1 chlorid?",
                new[] { "Z kyseliny chlorovod\u00EDkov\u00E9", "Z kyseliny s\u00EDrov\u00E9", "Z kyseliny dusi\u010Dn\u00E9" },
                "Chloridy vznikaj\u00ED z HCl - chlorid sodn\u00FD, chlorid v\u00E1penat\u00FD."),
            Q("Co je kysel\u00E1 s\u016Fl?",
                new[] { "S\u016Fl, ve kter\u00E9 je zbytek vod\u00EDku", "S\u016Fl rozpustn\u00E1 ve vod\u011B", "S\u016Fl s kysl\u00EDkem" },
                "Kysel\u00E1 s\u016Fl m\u00E1 \u010D\u00E1st vod\u00EDku nenahrazenou, nap\u0159. NaHCO\u2083."),
            Q("Jak se naz\u00FDv\u00E1 AgNO\u2083?",
                new[] { "Dusi\u010Dnan st\u0159\u00EDbrn\u00FD", "Chlorid st\u0159\u00EDbrn\u00FD", "S\u00EDran st\u0159\u00EDbrn\u00FD" },
                "AgNO\u2083 je dusi\u010Dnan st\u0159\u00EDbrn\u00FD - pou\u017E\u00EDv\u00E1 se p\u0159i d\u016Fkazu chlorid\u016F."),
            Q("Jak se naz\u00FDv\u00E1 Ca\u2083(PO\u2084)\u2082?",
                new[] { "Fosfore\u010Dnan v\u00E1penat\u00FD", "Fosfit v\u00E1penat\u00FD", "S\u00EDran v\u00E1penat\u00FD" },
                "Ca\u2083(PO\u2084)\u2082 je fosfore\u010Dnan v\u00E1penat\u00FD - sou\u010D\u00E1st kost\u00ED a zub\u016F."),
            Q("Z kter\u00E9 kyseliny vznikaj\u00ED dusi\u010Dnany?",
                new[] { "Z kyseliny dusi\u010Dn\u00E9", "Z kyseliny dusit\u00E9", "Z kyseliny fosfore\u010Dn\u00E9" },
                "Dusi\u010Dnany vznikaj\u00ED z HNO\u2083. Dusitany z HNO\u2082 (kyselina dusit\u00E1)."),
            Q("Jak se naz\u00FDv\u00E1 MgSO\u2084?",
                new[] { "S\u00EDran ho\u0159e\u010Dnat\u00FD", "Chlorid ho\u0159e\u010Dnat\u00FD", "Uhli\u010Ditan ho\u0159e\u010Dnat\u00FD" },
                "MgSO\u2084 je s\u00EDran ho\u0159e\u010Dnat\u00FD - ho\u0159e\u010Dnat\u00E1 s\u016Fl."),
            Q("Jak se naz\u00FDv\u00E1 ZnCl\u2082?",
                new[] { "Chlorid zine\u010Dnat\u00FD", "Chlorid zinku", "S\u00EDran zine\u010Dnat\u00FD" },
                "ZnCl\u2082 je chlorid zine\u010Dnat\u00FD - zinek m\u00E1 mocenstv\u00ED II."),
            Q("Jak\u00E1 je s\u016Fl kyseliny uhli\u010Dit\u00E9?",
                new[] { "Uhli\u010Ditan", "Dusi\u010Dnan", "Fosfore\u010Dnan" },
                "Z H\u2082CO\u2083 vznikaj\u00ED uhli\u010Ditany, nap\u0159. CaCO\u2083."),
            Q("Jak se naz\u00FDv\u00E1 Na\u2082SO\u2084?",
                new[] { "S\u00EDran sodn\u00FD", "S\u00EDran sodnat\u00FD", "Si\u0159i\u010Ditan sodn\u00FD" },
                "Na\u2082SO\u2084 je s\u00EDran sodn\u00FD - sod\u00EDk m\u00E1 mocenstv\u00ED I, aniont SO\u2084 je dvojmocn\u00FD."),
            Q("Jak\u00FD vzorec m\u00E1 chlorid v\u00E1penat\u00FD?",
                new[] { "CaCl\u2082", "CaCl", "Ca\u2082Cl" },
                "V\u00E1pn\u00EDk m\u00E1 mocenstv\u00ED II, chlorid I - proto CaCl\u2082."),
        };
    }

    // ---- 7) Reakce -----------------------------------------------------

    public static LessonTopic Reakce()
    {
        return new LessonTopic(
            "Chemick\u00E9 reakce",
            "Druhy reakc\u00ED, rovnice a z\u00E1kon zachov\u00E1n\u00ED hmotnosti",
            "Tip: p\u0159i chemick\u00E9 reakci vznikaj\u00ED nov\u00E9 l\u00E1tky. V rovnici mus\u00ED b\u00FDt na obou stran\u00E1ch stejn\u00FD po\u010Det atom\u016F.",
            new[]
            {
                "Co je chemick\u00E1 reakce",
                "Chemick\u00E1 rovnice",
                "Slou\u010Den\u00ED",
                "Rozklad",
                "Z\u00E1m\u011Bna",
                "Ho\u0159en\u00ED",
                "Exotermick\u00E9 a endotermick\u00E9",
            },
            new[]
            {
                "Chemick\u00E1 reakce je p\u0159em\u011Bna, p\u0159i n\u00ED\u017E vznikaj\u00ED nov\u00E9 l\u00E1tky s jin\u00FDmi vlastnostmi. Atomy se zachov\u00E1vaj\u00ED.",
                "Chemick\u00E1 rovnice: reaktanty \u2192 produkty. Nap\u0159. 2 H\u2082 + O\u2082 \u2192 2 H\u2082O. \u010C\u00EDsla p\u0159ed vzorci jsou stechiometrick\u00E9 koeficienty.",
                "Slou\u010Den\u00ED: z v\u00EDce l\u00E1tek vznik\u00E1 jedna (A + B \u2192 AB). Nap\u0159. CaO + H\u2082O \u2192 Ca(OH)\u2082.",
                "Rozklad: z jedn\u00E9 l\u00E1tky vznik\u00E1 v\u00EDce (AB \u2192 A + B). Nap\u0159. CaCO\u2083 \u2192 CaO + CO\u2082.",
                "Z\u00E1m\u011Bna: l\u00E1tky si vym\u011Bn\u00ED prvky (AB + CD \u2192 AD + CB). Nap\u0159. Fe + CuSO\u2084 \u2192 FeSO\u2084 + Cu.",
                "Ho\u0159en\u00ED je prudk\u00E1 reakce s kysl\u00EDkem, p\u0159i n\u00ED\u017E se uvol\u0148uje teplo a sv\u011Btlo. CH\u2084 + 2 O\u2082 \u2192 CO\u2082 + 2 H\u2082O.",
                "Exotermick\u00E9 reakce teplo uvol\u0148uj\u00ED (ho\u0159en\u00ED). Endotermick\u00E9 teplo spot\u0159ebov\u00E1vaj\u00ED (rozklad v\u00E1pence).",
            },
            ReakceBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] ReakceBank()
    {
        return new QuizQuestion[]
        {
            Q("Co je chemick\u00E1 reakce?",
                new[] { "P\u0159em\u011Bna, p\u0159i n\u00ED\u017E vznikaj\u00ED nov\u00E9 l\u00E1tky", "Zm\u011Bna skupenstv\u00ED", "Sm\u00ED\u0161en\u00ED l\u00E1tek" },
                "Chemick\u00E1 reakce m\u011Bn\u00ED slo\u017Een\u00ED l\u00E1tek - vznikaj\u00ED nov\u00E9 l\u00E1tky."),
            Q("Jak\u00E1 reakce je ho\u0159en\u00ED metanu?",
                new[] { "Exotermick\u00E1", "Endotermick\u00E1", "\u017D\u00E1dn\u00E1" },
                "Ho\u0159en\u00ED uvol\u0148uje teplo - je exotermick\u00E9."),
            Q("Co je rozklad?",
                new[] { "Z jedn\u00E9 l\u00E1tky vznik\u00E1 v\u00EDce l\u00E1tek", "Z v\u00EDce l\u00E1tek vznik\u00E1 jedna", "V\u00FDm\u011Bna prvk\u016F" },
                "Rozklad: AB \u2192 A + B, nap\u0159. CaCO\u2083 \u2192 CaO + CO\u2082."),
            Q("Co je slou\u010Den\u00ED?",
                new[] { "Z v\u00EDce l\u00E1tek vznik\u00E1 jedna", "Z jedn\u00E9 l\u00E1tky vznik\u00E1 v\u00EDce", "V\u00FDm\u011Bna prvk\u016F" },
                "Slou\u010Den\u00ED: A + B \u2192 AB, nap\u0159. CaO + H\u2082O \u2192 Ca(OH)\u2082."),
            Q("Kolik atom\u016F kysl\u00EDku je v rovnici 2 H\u2082 + O\u2082 \u2192 2 H\u2082O na lev\u00E9 stran\u011B?",
                new[] { "Dva", "\u010Cty\u0159i", "Jeden" },
                "O\u2082 obsahuje dva atomy kysl\u00EDku. Na prav\u00E9 stran\u011B je 2 H\u2082O - tak\u00E9 dva atomy kysl\u00EDku."),
            Q("Kter\u00E1 reakce je endotermick\u00E1?",
                new[] { "Rozklad v\u00E1pence", "Ho\u0159en\u00ED uhl\u00EDku", "Reakce kyseliny se z\u00E1sadou" },
                "Rozklad v\u00E1pence pot\u0159ebuje teplo - je endotermick\u00FD."),
            Q("Co je stechiometrick\u00FD koeficient?",
                new[] { "\u010C\u00EDslo p\u0159ed vzorcem v rovnici", "Po\u010Det atom\u016F ve vzorci", "Mocenstv\u00ED prvku" },
                "Koeficient ud\u00E1v\u00E1, kolik molekul se reakce \u00FA\u010Dastn\u00ED (2 H\u2082 znamen\u00E1 dv\u011B molekuly vod\u00EDku)."),
            Q("Jak vznikne s\u016Fl z kyseliny a z\u00E1sady?",
                new[] { "Neutralizac\u00ED", "Ho\u0159en\u00EDm", "Rozkladem" },
                "Kyselina + hydroxid \u2192 s\u016Fl + voda. Tomuto d\u011Bji se \u0159\u00EDk\u00E1 neutralizace."),
            Q("Co \u0159\u00EDk\u00E1 z\u00E1kon zachov\u00E1n\u00ED hmotnosti?",
                new[] { "Hmotnost reaktant\u016F se rovn\u00E1 hmotnosti produkt\u016F", "Hmotnost se ztr\u00E1c\u00ED", "Hmotnost se zdvojn\u00E1sob\u00ED" },
                "Atomy se p\u0159i reakci neztr\u00E1cej\u00ED, proto je hmotnost na obou stran\u00E1ch stejn\u00E1."),
            Q("Kter\u00E1 rovnice ho\u0159en\u00ED metanu je vy\u010D\u00EDslen\u00E1?",
                new[] { "CH\u2084 + 2 O\u2082 \u2192 CO\u2082 + 2 H\u2082O", "CH\u2084 + O\u2082 \u2192 CO\u2082 + H\u2082O", "CH\u2084 + O\u2082 \u2192 CO + H\u2082O" },
                "Metan pot\u0159ebuje dva kysl\u00EDky a vznik\u00E1 oxid uhli\u010Dit\u00FD a voda."),
            Q("Co je oxidace?",
                new[] { "Odevzd\u00E1n\u00ED elektron\u016F", "P\u0159ijet\u00ED elektron\u016F", "Zm\u011Bna skupenstv\u00ED" },
                "Oxidace je odevzd\u00E1n\u00ED elektron\u016F. P\u0159ijet\u00ED elektron\u016F se naz\u00FDv\u00E1 redukce."),
            Q("Co je z\u00E1m\u011Bna?",
                new[] { "L\u00E1tky si vym\u011Bn\u00ED prvky", "Z jedn\u00E9 l\u00E1tky vznik\u00E1 v\u00EDce", "Z v\u00EDce l\u00E1tek vznik\u00E1 jedna" },
                "Z\u00E1m\u011Bna: AB + CD \u2192 AD + CB, nap\u0159. Fe + CuSO\u2084 \u2192 FeSO\u2084 + Cu."),
        };
    }

    // ---- 8) Kyseliny a baze --------------------------------------------

    public static LessonTopic KyselinyBaze()
    {
        return new LessonTopic(
            "Kyseliny a z\u00E1sady",
            "pH, indik\u00E1tory, vlastnosti a bezpe\u010Dnost",
            "Tip: kyseliny maj\u00ED pH men\u0161\u00ED ne\u017E 7, z\u00E1sady v\u011Bt\u0161\u00ED ne\u017E 7. Indik\u00E1tory m\u011Bn\u00ED barvu podle pH.",
            new[]
            {
                "Kyseliny",
                "Z\u00E1sady (hydroxidy)",
                "pH",
                "Indik\u00E1tory",
                "Neutralizace",
                "Pou\u017Eit\u00ED v praxi",
                "Kyseliny v potravin\u00E1ch",
            },
            new[]
            {
                "Kyseliny maj\u00ED kyselou chu\u0165 (neochutn\u00E1v\u00E1 se!), p\u016Fsob\u00ED na kovy a leptaj\u00ED. P\u0159\u00EDklady: HCl, H\u2082SO\u2084, HNO\u2083, H\u2083PO\u2084.",
                "Z\u00E1sady jsou hydroxidy kov\u016F (NaOH, KOH, Ca(OH)\u2082). Leptaj\u00ED k\u016F\u017Ei a maj\u00ED 'drsnou' chu\u0165 (nechutnaj!).",
                "pH vyjad\u0159uje kyselost v rozmez\u00ED 0-14. pH 7 = neutr\u00E1ln\u00ED (voda). Men\u0161\u00ED je kysel\u00E9, v\u011Bt\u0161\u00ED je z\u00E1sadit\u00E9.",
                "Lakmus: kyseliny \u010Derven\u00E1, z\u00E1sady modr\u00E1. Fenolftalein: v z\u00E1sad\u00E1ch fialov\u00FD, v kyselin\u00E1ch bezbarv\u00FD. Methyloran\u017E v kyselin\u00E1ch \u010Derven\u00FD.",
                "Neutralizace: kyselina + z\u00E1sada \u2192 s\u016Fl + voda. Nap\u0159. HCl + NaOH \u2192 NaCl + H\u2082O.",
                "Kyseliny se pou\u017E\u00EDvaj\u00ED v pr\u016Fmyslu a bateri\u00EDch (H\u2082SO\u2084). Z\u00E1sady v m\u00FDdlech a \u010Distic\u00EDch prost\u0159edc\u00EDch.",
                "Kyselina citronov\u00E1 v citr\u00F3nech, ml\u00E9\u010Dn\u00E1 v ml\u00E9ku, octov\u00E1 v octu, jable\u010Dn\u00E1 v jablk\u00EDch.",
            },
            KyselinyBazeBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] KyselinyBazeBank()
    {
        return new QuizQuestion[]
        {
            Q("Jak\u00E9 pH m\u00E1 neutr\u00E1ln\u00ED roztok?",
                new[] { "7", "0", "14" },
                "pH 7 je neutr\u00E1ln\u00ED, nap\u0159\u00EDklad \u010Dist\u00E1 voda."),
            Q("Jak\u00E9 pH maj\u00ED kyseliny?",
                new[] { "Men\u0161\u00ED ne\u017E 7", "V\u011Bt\u0161\u00ED ne\u017E 7", "Rovno 7" },
                "Kyseliny maj\u00ED pH men\u0161\u00ED ne\u017E 7. \u010C\u00EDm ni\u017E\u0161\u00ED, t\u00EDm siln\u011Bj\u0161\u00ED kyselina."),
            Q("Co se stane s lakmusem v kyselin\u011B?",
                new[] { "Z\u010Derven\u00E1", "Zmodr\u00E1", "Ze\u017Elutne" },
                "Lakmus v kyselin\u00E1ch \u010Derven\u00E1, v z\u00E1sad\u00E1ch modr\u00E1."),
            Q("Co je neutralizace?",
                new[] { "Reakce kyseliny se z\u00E1sadou za vzniku soli a vody", "Rozklad kyseliny", "Sm\u00ED\u0161en\u00ED dvou kyselin" },
                "Neutralizace: HCl + NaOH \u2192 NaCl + H\u2082O."),
            Q("Kter\u00E1 slou\u010Denina je z\u00E1sada?",
                new[] { "NaOH", "HCl", "H\u2082SO\u2084" },
                "NaOH je hydroxid sodn\u00FD - z\u00E1sada."),
            Q("Jak\u00E1 kyselina je v oct\u011B?",
                new[] { "Octov\u00E1", "Citronov\u00E1", "Ml\u00E9\u010Dn\u00E1" },
                "Ocet obsahuje kyselinu octovou. Citronov\u00E1 je v citr\u00F3nech, ml\u00E9\u010Dn\u00E1 v ml\u00E9ku."),
            Q("Jak\u00E1 kyselina je v \u017Ealudku?",
                new[] { "Chlorovod\u00EDkov\u00E1", "S\u00EDrov\u00E1", "Octov\u00E1" },
                "\u017Dalude\u010Dn\u00ED \u0161\u0165\u00E1va obsahuje kyselinu chlorovod\u00EDkovou (HCl)."),
            Q("Kter\u00FD indik\u00E1tor je fialov\u00FD v z\u00E1sad\u00E1ch?",
                new[] { "Fenolftalein", "Lakmus", "Methyloran\u017E" },
                "Fenolftalein je fialov\u00FD v z\u00E1sad\u00E1ch a bezbarv\u00FD v kyselin\u00E1ch."),
            Q("Co se stane s lakmusem v z\u00E1sad\u011B?",
                new[] { "Zmodr\u00E1", "Z\u010Derven\u00E1", "Z\u016Fstane stejn\u00FD" },
                "Lakmus v z\u00E1sad\u00E1ch modr\u00E1."),
            Q("Jak se \u0159\u00EDk\u00E1 roztoku, kter\u00FD m\u00E1 pH 9?",
                new[] { "Z\u00E1sadit\u00FD", "Kysel\u00FD", "Neutr\u00E1ln\u00ED" },
                "pH nad 7 je z\u00E1sadit\u00FD."),
            Q("Kter\u00E1 kyselina je v autobateri\u00EDch?",
                new[] { "S\u00EDrov\u00E1", "Chlorovod\u00EDkov\u00E1", "Fosfore\u010Dn\u00E1" },
                "Autobaterie obsahuj\u00ED kyselinu s\u00EDrovou (H\u2082SO\u2084)."),
            Q("Kter\u00E1 kyselina je v citr\u00F3nu?",
                new[] { "Citronov\u00E1", "Octov\u00E1", "Jable\u010Dn\u00E1" },
                "Citr\u00F3ny obsahuj\u00ED kyselinu citronovou."),
            Q("Jak\u00E9 pH m\u00E1 siln\u011Bj\u0161\u00ED z\u00E1sada?",
                new[] { "Vy\u0161\u0161\u00ED ne\u017E 7", "Ni\u017E\u0161\u00ED ne\u017E 7", "P\u0159esn\u011B 7" },
                "\u010C\u00EDm vy\u0161\u0161\u00ED pH nad 7, t\u00EDm siln\u011Bj\u0161\u00ED z\u00E1sada."),
        };
    }

    // ---- 9) Smesi ------------------------------------------------------

    public static LessonTopic Smichane()
    {
        return new LessonTopic(
            "Sm\u011Bsi a roztoky",
            "Suspenze, emulze, roztoky, d\u011Blen\u00ED a filtrace",
            "Tip: homogenn\u00ED sm\u011Bs je stejn\u011B slo\u017Een\u00E1 po cel\u00E9m objemu (slan\u00E1 voda). Heterogenn\u00ED m\u00E1 \u010D\u00E1stice rozli\u0161iteln\u00E9 (p\u00EDsek ve vod\u011B).",
            new[]
            {
                "Sm\u011Bsi homogenn\u00ED",
                "Sm\u011Bsi heterogenn\u00ED",
                "Roztok",
                "Suspenze a emulze",
                "D\u011Blen\u00ED sm\u011Bs\u00ED",
                "Filtrace a destilace",
                "Vzduch",
            },
            new[]
            {
                "Homogenn\u00ED sm\u011Bs je stejn\u011B slo\u017Een\u00E1 ve v\u0161ech \u010D\u00E1stech - nap\u0159. slan\u00E1 voda, vzduch, slitiny.",
                "Heterogenn\u00ED sm\u011Bs m\u00E1 \u010D\u00E1stice viditeln\u00E9 \u010Di rozli\u0161iteln\u00E9 - nap\u0159. p\u00EDsek ve vod\u011B.",
                "Roztok je homogenn\u00ED sm\u011Bs rozpou\u0161t\u011Bdla a rozpu\u0161t\u011Bn\u00E9 l\u00E1tky (cukr ve vod\u011B).",
                "Suspenze: pevn\u00E1 l\u00E1tka v kapalin\u011B (p\u00EDsek ve vod\u011B). Emulze: dv\u011B nem\u00EDsiteln\u00E9 kapaliny (olej ve vod\u011B).",
                "Sm\u011Bsi d\u011Bl\u00EDme filtrac\u00ED (pevn\u00E1 / kapaln\u00E1), destilac\u00ED (podle bodu varu), sedimentac\u00ED (usazen\u00ED).",
                "Filtrace zachyt\u00ED pevn\u00E9 \u010D\u00E1stice na filtru. Destilace odd\u011Bl\u00ED kapaliny s r\u016Fzn\u00FDm bodem varu.",
                "Vzduch je homogenn\u00ED sm\u011Bs plyn\u016F: dus\u00EDk 78 %, kysl\u00EDk 21 %, oxid uhli\u010Dit\u00FD, inertn\u00ED plyny, vodn\u00ED p\u00E1ra.",
            },
            SmesiBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] SmesiBank()
    {
        return new QuizQuestion[]
        {
            Q("Je slan\u00E1 voda homogenn\u00ED sm\u011Bs?",
                new[] { "Ano", "Ne, je heterogenn\u00ED", "Je to slou\u010Denina" },
                "Slan\u00E1 voda je roztok - homogenn\u00ED sm\u011Bs."),
            Q("Jak\u00E1 sm\u011Bs je p\u00EDsek ve vod\u011B?",
                new[] { "Heterogenn\u00ED", "Homogenn\u00ED", "Roztok" },
                "P\u00EDsek se ve vod\u011B usazuje - je heterogenn\u00ED, jde o suspenzi."),
            Q("Co je emulze?",
                new[] { "Sm\u011Bs dvou nem\u00EDsiteln\u00FDch kapalin", "Sm\u011Bs pevn\u00E9 l\u00E1tky v kapalin\u011B", "Roztok plynu ve vod\u011B" },
                "Emulze je t\u0159eba olej ve vod\u011B nebo ml\u00E9ko."),
            Q("Jak odd\u011Bl\u00EDme p\u00EDsek od vody?",
                new[] { "Filtrac\u00ED", "Destilac\u00ED", "Sedimentac\u00ED" },
                "P\u00EDsek ve vod\u011B se odd\u011Bl\u00ED filtrac\u00ED - filtr zachyt\u00ED p\u00EDsek."),
            Q("Jak odd\u011Bl\u00EDme alkohol od vody?",
                new[] { "Destilac\u00ED", "Filtrac\u00ED", "Usazen\u00EDm" },
                "Destilace odd\u011Bl\u00ED kapaliny podle bodu varu - alkohol v\u0159e p\u0159\u00EDve ne\u017E voda."),
            Q("Kolik kysl\u00EDku je ve vzduchu?",
                new[] { "Kolem 21 %", "Kolem 78 %", "Kolem 50 %" },
                "Vzduch m\u00E1 kysl\u00EDku asi 21 %, dus\u00EDku 78 %."),
            Q("Co je roztok?",
                new[] { "Homogenn\u00ED sm\u011Bs", "Heterogenn\u00ED sm\u011Bs", "Slou\u010Denina" },
                "Roztok je homogenn\u00ED sm\u011Bs, v n\u00ED\u017E je v\u0161e stejn\u011B slo\u017Een\u00E9."),
            Q("Jak\u00E1 sm\u011Bs je ml\u00E9ko?",
                new[] { "Emulze", "Suspenze", "Roztok" },
                "Ml\u00E9ko je emulze tuk\u016F ve vod\u011B."),
            Q("Jak\u00E1 sm\u011Bs je vzduch?",
                new[] { "Homogenn\u00ED sm\u011Bs plyn\u016F", "Heterogenn\u00ED sm\u011Bs", "Slou\u010Denina" },
                "Vzduch je homogenn\u00ED sm\u011Bs plynn\u00FDch l\u00E1tek."),
            Q("Na \u010Dem je zalo\u017Eena filtrace?",
                new[] { "R\u016Fzn\u00E9 velikosti \u010D\u00E1stic", "R\u016Fzn\u00FD bod varu", "R\u016Fzn\u00E1 hustota" },
                "Filtrace zachyt\u00ED \u010D\u00E1stice v\u011Bt\u0161\u00ED ne\u017E otvory filtru."),
            Q("Na \u010Dem je zalo\u017Eena destilace?",
                new[] { "R\u016Fzn\u00FD bod varu", "R\u016Fzn\u00E9 velikosti \u010D\u00E1stic", "Barva l\u00E1tek" },
                "Destilace d\u011Bl\u00ED kapaliny podle r\u016Fzn\u00E9ho bodu varu."),
        };
    }

    // ---- 10) Organicke latky -------------------------------------------

    public static LessonTopic OrganickaLatky()
    {
        return new LessonTopic(
            "Organick\u00E9 l\u00E1tky",
            "Uhlovod\u00EDky, alkoholy, karboxylov\u00E9 kyseliny a p\u0159\u00EDrodn\u00ED l\u00E1tky",
            "Tip: organick\u00E9 l\u00E1tky v\u017Edy obsahuj\u00ED uhl\u00EDk. Uhlovod\u00EDk ho\u0159\u00ED za vzniku CO\u2082 a vody.",
            new[]
            {
                "Co jsou organick\u00E9 l\u00E1tky",
                "Uhlovod\u00EDky",
                "Alkany a alkeny",
                "Alkoholy",
                "Karboxylov\u00E9 kyseliny",
                "Tuky a b\u00EDlkoviny",
                "Cukry",
            },
            new[]
            {
                "Organick\u00E9 l\u00E1tky obsahuj\u00ED uhl\u00EDk (C) a v\u011Bt\u0161inou vod\u00EDk. D\u011Bl\u00ED se na uhlovod\u00EDky a jejich deriv\u00E1ty.",
                "Uhlovod\u00EDky jsou l\u00E1tky z uhl\u00EDku a vod\u00EDku (metan CH\u2084, etan C\u2082H\u2086). Spalov\u00E1n\u00EDm vznik\u00E1 CO\u2082 a H\u2082O.",
                "Alkany maj\u00ED jen jednoduch\u00E9 vazby (metan, propan, butan - paliva). Alkeny maj\u00ED dvojnou vazbu (ethen).",
                "Alkoholy maj\u00ED skupinu -OH: methanol (jedovat\u00FD), ethanol (v n\u00E1poj\u00EDch), glycerol (v tuc\u00EDch).",
                "Karboxylov\u00E9 kyseliny maj\u00ED skupinu -COOH: octov\u00E1 (ocet), citronov\u00E1, m\u00E1seln\u00E1 (m\u00E1slo), jable\u010Dn\u00E1.",
                "Tuky jsou estery glycerolu a mastn\u00FDch kyselin (oleje, m\u00E1slo). B\u00EDlkoviny jsou z aminokyselin (maso, vejce).",
                "Cukry: gluk\u00F3za (hroznov\u00FD), sachar\u00F3za (t\u0159tinov\u00FD), \u0161krob (brambory), celul\u00F3za (d\u0159evo).",
            },
            OrganickaBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] OrganickaBank()
    {
        return new QuizQuestion[]
        {
            Q("Kter\u00FD prvek je v\u017Edy v organick\u00FDch l\u00E1tk\u00E1ch?",
                new[] { "Uhl\u00EDk", "Kysl\u00EDk", "Dus\u00EDk" },
                "Organick\u00E9 l\u00E1tky obsahuj\u00ED uhl\u00EDk - to je jejich z\u00E1klad."),
            Q("Co je metan?",
                new[] { "Uhlovod\u00EDk - CH\u2084", "Alkohol", "Kyselina" },
                "Metan je nejjednodu\u0161\u0161\u00ED uhlovod\u00EDk (zemn\u00ED plyn)."),
            Q("Jak\u00FD je vzorec ethanolu?",
                new[] { "C\u2082H\u2085OH", "CH\u2083OH", "C\u2082H\u2086" },
                "Ethanol je C\u2082H\u2085OH. Methanol je CH\u2083OH."),
            Q("Kter\u00FD alkohol je jedovat\u00FD?",
                new[] { "Methanol", "Ethanol", "Glycerol" },
                "Methanol je jedovat\u00FD a m\u016F\u017Ee zp\u016Fsobit oslepnut\u00ED \u010Di smrt."),
            Q("Co obsahuje ocet?",
                new[] { "Kyselinu octovou", "Ethanol", "Glycerol" },
                "Ocet je roztok kyseliny octov\u00E9 (CH\u2083COOH)."),
            Q("Kter\u00E9 l\u00E1tky jsou tuky?",
                new[] { "Estery glycerolu a mastn\u00FDch kyselin", "Uhlovod\u00EDky", "Cukry" },
                "Tuky jsou estery - nap\u0159. m\u00E1slo, olej."),
            Q("Z \u010Deho se skl\u00E1daj\u00ED b\u00EDlkoviny?",
                new[] { "Z aminokyselin", "Z tuk\u016F", "Z cukr\u016F" },
                "B\u00EDlkoviny jsou \u0159et\u011Bzce aminokyselin."),
            Q("Jak\u00FD je vzorec gluk\u00F3zy?",
                new[] { "C\u2086H\u2081\u2082O\u2086", "C\u2081\u2082H\u2082\u2082O\u2081\u2081", "CH\u2083OH" },
                "Gluk\u00F3za je C\u2086H\u2081\u2082O\u2086. Sachar\u00F3za je C\u2081\u2082H\u2082\u2082O\u2081\u2081."),
            Q("Co je ethen (ethylen)?",
                new[] { "Alken s dvojnou vazbou", "Alkan", "Alkohol" },
                "Ethen (ethylen) je alken - m\u00E1 dvojnou vazbu."),
            Q("Co vznik\u00E1 spalov\u00E1n\u00EDm uhlovod\u00EDk\u016F?",
                new[] { "Oxid uhli\u010Dit\u00FD a voda", "Jen oxid uhli\u010Dit\u00FD", "Uhl\u00EDk a vod\u00EDk" },
                "Uhlovod\u00EDk + kysl\u00EDk \u2192 oxid uhli\u010Dit\u00FD + voda."),
            Q("Kter\u00FD cukr je v brambor\u00E1ch?",
                new[] { "\u0160krob", "Sachar\u00F3za", "Gluk\u00F3za" },
                "Brambory obsahuj\u00ED \u0161krob, slo\u017Een\u00FD cukr."),
            Q("Kter\u00E1 kyselina je v m\u00E1sle?",
                new[] { "M\u00E1seln\u00E1", "Octov\u00E1", "Citronov\u00E1" },
                "M\u00E1slo obsahuje kyselinu m\u00E1selnou."),
            Q("Jak\u00E1 skupina je typick\u00E1 pro alkoholy?",
                new[] { "-OH", "-COOH", "-NH\u2082" },
                "Alkoholy maj\u00ED hydroxylovou skupinu -OH."),
        };
    }
}
