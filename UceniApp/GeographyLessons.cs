using System;
using System.Drawing;

/// <summary>
/// Ucebni obsah zemepisu: planeta Zeme, mapy, atmosfera, hydrosfera, litosfera,
/// biosfera, svetadily, Cesko a hospodarstvi. Kazdy okruh ma karticky s vykladem,
/// tip a banku otazek s vysvetlenim.
/// </summary>
public static class GeographyLessons
{
    private static QuizQuestion Q(string prompt, string[] options, string explain)
    {
        return new QuizQuestion(prompt, options, 0, explain);
    }

    /// <summary>Otazka s jinym poradim odpovedi.</summary>
    private static QuizQuestion A(string prompt, string[] options, int correct, string explain)
    {
        return new QuizQuestion(prompt, options, correct, explain);
    }

    // ---- 1) Planeta Zeme -----------------------------------------------

    public static LessonTopic Planeta()
    {
        return new LessonTopic(
            "Planeta Zem\u011B",
            "Tvar Zem\u011B, pohyby a ro\u010Dn\u00ED obdob\u00ED",
            "Tip: Zemi si p\u0159edstav jako kouli, kter\u00E1 se ot\u00E1\u010D\u00ED kolem osy a z\u00E1rove\u0148 ob\u00EDh\u00E1 Slunce.",
            new[]
            {
                "Tvar a rozm\u011Bry",
                "Ot\u00E1\u010Den\u00ED kolem osy",
                "Ob\u011Bh kolem Slunce",
                "Ro\u010Dn\u00ED obdob\u00ED",
                "Zemsk\u00E9 p\u00E1sy",
                "M\u011Bs\u00EDc a slapov\u00E9 jevy",
            },
            new[]
            {
                "Zem\u011B je n\u011Bco m\u00E1lo zplo\u0161t\u011Bl\u00E1 koule \u2013 geoid. Obvod kolem rovniku je asi 40 000 km. Povrch Zem\u011B je z 71 % voda.",
                "Zem\u011B se oto\u010D\u00ED kolem sv\u00E9 osy za 24 hodin. Proto se st\u0159\u00EDd\u00E1 den a noc. Ot\u00E1\u010D\u00ED se ze z\u00E1padu na v\u00FDchod.",
                "Ob\u011Bh kolem Slunce trv\u00E1 365 dn\u016F a asi 6 hodin. Proto jednou za \u010Dty\u0159i roky p\u0159id\u00E1v\u00E1me p\u0159estupn\u00FD den.",
                "Zemsk\u00E1 osa je naklon\u011Bn\u00E1, proto se v pr\u016Fb\u011Bhu roku m\u011Bn\u00ED ro\u010Dn\u00ED obdob\u00ED. Na severn\u00ED polokouli je v \u010Dervenci l\u00E9to, v lednu zima.",
                "Od rovniku k p\u00F3l\u016Fm se st\u0159\u00EDdaj\u00ED podnebn\u00E9 p\u00E1sy: tropick\u00FD, subtropick\u00FD, m\u00EDrn\u00FD, pol\u00E1rn\u00ED.",
                "M\u011Bs\u00EDc ob\u00EDh\u00E1 Zemi a zp\u016Fsobuje p\u0159\u00EDliv a odliv. Jeho p\u0159ita\u017Elivost se uplat\u0148uje i na na\u0161ich oce\u00E1nech.",
            },
            PlanetaBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] PlanetaBank()
    {
        return new QuizQuestion[]
        {
            A("Jak dlouho trv\u00E1 jedno oto\u010Den\u00ED Zem\u011B kolem osy?",
                new[] { "Asi 24 hodin", "365 dn\u016F", "12 hodin" }, 0,
                "Zem\u011B se oto\u010D\u00ED kolem osy za jeden den \u2013 24 hodin."),
            A("Jak dlouho trv\u00E1 ob\u011Bh Zem\u011B kolem Slunce?",
                new[] { "Asi 365 dn\u016F a 6 hodin", "24 hodin", "30 dn\u016F" }, 0,
                "P\u0159esn\u011B 365 dn\u016F a 6 hodin \u2013 proto m\u00E1me jednou za \u010Dty\u0159i roky p\u0159estupn\u00FD rok."),
            A("Jak\u00FD je obvod Zem\u011B kolem rovniku?",
                new[] { "Asi 40 000 km", "Asi 4 000 km", "Asi 400 000 km" }, 0,
                "Obvod rovniku je p\u0159ibli\u017En\u011B 40 000 km."),
            A("Pro\u010D se st\u0159\u00EDd\u00E1 den a noc?",
                new[] { "Zem\u011B se ot\u00E1\u010D\u00ED kolem osy", "Zem\u011B ob\u00EDh\u00E1 Slunce", "M\u011Bs\u00EDc ob\u00EDh\u00E1 Zemi" }, 0,
                "Ot\u00E1\u010Den\u00EDm Zem\u011B kolem osy se ka\u017Ed\u00E1 \u010D\u00E1st p\u0159i st\u0159\u00EDd\u00E1v\u00E1 ve sv\u011Btle a ve st\u00EDnu."),
            A("Jak se jmenuj\u00ED p\u00E1sy od rovniku k p\u00F3l\u016Fm?",
                new[] { "Tropick\u00FD, subtropick\u00FD, m\u00EDrn\u00FD a pol\u00E1rn\u00ED", "Rovn\u00EDkov\u00FD a p\u00F3ln\u00ED", "Severn\u00ED a ji\u017En\u00ED" }, 0,
                "Od rovniku se st\u0159\u00EDdaj\u00ED tropick\u00FD, subtropick\u00FD, m\u00EDrn\u00FD a pol\u00E1rn\u00ED p\u00E1s."),
            A("Co zp\u016Fsobuje ro\u010Dn\u00ED obdob\u00ED?",
                new[] { "Naklon\u011Bn\u00ED zemsk\u00E9 osy a ob\u011Bh kolem Slunce", "Ot\u00E1\u010Den\u00ED", "M\u011Bs\u00EDc" }, 0,
                "Kdy\u017E se osa p\u0159iklon\u00ED ke Slunci, je l\u00E9to. Kdy\u017E se odklon\u00ED, je zima."),
            A("Kter\u00E1 \u010D\u00E1st Zem\u011B m\u00E1 nejv\u00EDc vody?",
                new[] { "Oce\u00E1ny", "Pou\u0161t\u011B", "Lesy" }, 0,
                "Zemsk\u00FD povrch tvo\u0159\u00ED ze 71 % voda \u2013 v\u011Bt\u0161ina jsou oce\u00E1ny."),
            A("Co zp\u016Fsobuje p\u0159\u00EDliv a odliv?",
                new[] { "Gravitace M\u011Bs\u00EDce a Slunce", "Zemsk\u00E9 v\u011Btru", "Vulkanick\u00E1 \u010Dinnost" }, 0,
                "P\u0159ita\u017Elivost M\u011Bs\u00EDce (a Slunce) zp\u016Fsobuje p\u0159\u00EDliv a odliv."),
            A("Kdy je na severn\u00ED polokouli l\u00E9to?",
                new[] { "V \u010Dervenci", "V lednu", "V \u0159\u00EDjnu" }, 0,
                "Na severn\u00ED polokouli je l\u00E9to, kdy\u017E je osa p\u0159iklon\u011Bn\u00E1 ke Slunci - v \u010Dervenci."),
            A("Jak se naz\u00FDv\u00E1 nejsevern\u011Bj\u0161\u00ED a nejji\u017En\u011Bj\u0161\u00ED bod Zem\u011B?",
                new[] { "Severn\u00ED a ji\u017En\u00ED p\u00F3l", "Rovn\u00EDk", "Pol\u00E1rn\u00ED kruh" }, 0,
                "Na severn\u00EDm a ji\u017En\u00EDm p\u00F3lu se osa ot\u00E1\u010Den\u00ED prot\u00EDn\u00E1 s povrchem."),
            A("Ve kter\u00E9m m\u011Bs\u00EDci je na severn\u00ED polokouli zima?",
                new[] { "V lednu", "V \u010Dervenci", "V kv\u011Btnu" }, 0,
                "Zima na severn\u00ED polokouli je v lednu - osa je odklon\u011Bn\u00E1 od Slunce."),
            A("Co znamen\u00E1 p\u0159estupn\u00FD rok?",
                new[] { "Rok s 366 dny", "Rok bez z\u00E1\u0159\u00ED", "Rok s 365 dny" }, 0,
                "P\u0159estupn\u00FD rok m\u00E1 366 dn\u016F - 29. \u00FAnor - a je jednou za \u010Dty\u0159i roky."),
            A("Kter\u00E1 planeta je nejbl\u00ED\u017E Slunci?",
                new[] { "Merkur", "Venu\u0161e", "Zem\u011B" }, 0,
                "Merkur je nejbli\u017E\u0161\u00ED planetou ke Slunci."),
            A("Kter\u00E1 vrstva Zem\u011B obsahuje atmosf\u00E9ru?",
                new[] { "Plyn\u016F obaluje celou planetu", "Vnit\u0159n\u00ED j\u00E1dro", "Zemsk\u00E1 k\u016Fra" }, 0,
                "Atmosf\u00E9ra je plynn\u00FD obal Zem\u011B - ch\u00E1n\u00ED n\u00E1s p\u0159ed kosmem a dr\u017E\u00ED \u017Eivot."),
        };
    }

    // ---- 2) Mapy a meritko ---------------------------------------------

    public static LessonTopic Mapy()
    {
        return new LessonTopic(
            "Mapy a m\u011B\u0159\u00EDtko",
            "Sou\u0159adnice, m\u011B\u0159\u00EDtko, vrstevnice a orientace",
            "Tip: m\u011B\u0159\u00EDtko mapy ud\u00E1v\u00E1, kolik kilometr\u016F odpov\u00EDd\u00E1 jednomu centimetru na map\u011B.",
            new[]
            {
                "Co je mapa",
                "M\u011B\u0159\u00EDtko",
                "Zem\u011Bpisn\u00E9 sou\u0159adnice",
                "Vrstevnice",
                "Orientace a kompas",
                "Druhy map",
            },
            new[]
            {
                "Mapa je zmen\u0161en\u00FD obraz krajiny vid\u011Bn\u00FD shora. Obsahuje m\u011B\u0159\u00EDtko, legendu a sm\u011Brovku.",
                "M\u011B\u0159\u00EDtko 1:50 000 znamen\u00E1, \u017Ee 1 cm na map\u011B je 50 000 cm = 500 m = 0,5 km ve skute\u010Dnosti.",
                "Zem\u011Bpisn\u00E1 \u0161\u00ED\u0159ka m\u011B\u0159\u00ED sever-jih (0\u00B0 na rovniku, 90\u00B0 na p\u00F3lu), d\u00E9lka m\u011B\u0159\u00ED v\u00FDchod-z\u00E1pad od Greenwiche.",
                "Vrstevnice spojuj\u00ED m\u00EDsta se stejnou nadmo\u0159skou v\u00FD\u0161kou. Kde jsou bl\u00EDzko u sebe, tam je svah strm\u00FD.",
                "Kompas ukazuje sever. Na map\u011B je naho\u0159e sever. Slunce v poledne sv\u00EDt\u00ED z jihu.",
                "Existuj\u00ED mapy politick\u00E9 (st\u00E1ty a m\u011Bsta), f\u00FDzick\u00E9 (relief, \u0159eky, hory) a tematick\u00E9 (po\u010Das\u00ED, hospod\u00E1\u0159stv\u00ED).",
            },
            MapyBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] MapyBank()
    {
        return new QuizQuestion[]
        {
            A("Co ud\u00E1v\u00E1 m\u011B\u0159\u00EDtko 1:100 000?",
                new[] { "1 cm na map\u011B = 1 km ve skute\u010Dnosti", "1 cm = 100 m", "1 cm = 10 km" }, 0,
                "1 cm na map\u011B odpov\u00EDd\u00E1 100 000 cm = 1 km ve skute\u010Dnosti."),
            A("Kter\u00E1 \u0161\u00ED\u0159ka je 0\u00B0?",
                new[] { "Rovn\u00EDk", "Severn\u00ED p\u00F3l", "Greenwich" }, 0,
                "Zem\u011Bpisn\u00E1 \u0161\u00ED\u0159ka 0\u00B0 prob\u00EDh\u00E1 po rovniku."),
            A("Od kter\u00E9ho m\u011Bsta se m\u011B\u0159\u00ED zem\u011Bpisn\u00E1 d\u00E9lka?",
                new[] { "Od Greenwiche", "Od Prahy", "Od rovniku" }, 0,
                "Nult\u00FD poledn\u00EDk proch\u00E1z\u00ED kr\u00E1lovskou observato\u0159\u00ED v Greenwichi u Lond\u00FDna."),
            A("Co jsou vrstevnice?",
                new[] { "\u010C\u00E1ry spojuj\u00EDc\u00ED m\u00EDsta se stejnou v\u00FD\u0161kou", "Silnice na map\u011B", "\u0158eky" }, 0,
                "Vrstevnice ukazuj\u00ED nadmo\u0159skou v\u00FD\u0161ku. Hust\u00E9 vrstevnice znamenaj\u00ED strm\u00FD svah."),
            A("Co je na map\u011B naho\u0159e?",
                new[] { "Sever", "Jih", "V\u00FDchod" }, 0,
                "Mapy maj\u00ED sever naho\u0159e, pokud nen\u00ED uvedeno jinak."),
            A("Kter\u00FD sm\u011Brem sv\u00EDt\u00ED slunce v poledne?",
                new[] { "Z jihu", "Ze severu", "Z v\u00FDchodu" }, 0,
                "V poledne je slunce nejv\u00FD\u0161, sv\u00EDt\u00ED z jihu a st\u00EDny padaj\u00ED na sever."),
            A("Jak\u00FD typ mapy ukazuje st\u00E1ty a m\u011Bsta?",
                new[] { "Politick\u00E1 mapa", "F\u00FDzick\u00E1 mapa", "Klimatick\u00E1 mapa" }, 0,
                "Politick\u00E1 mapa ukazuje hranice st\u00E1t\u016F, m\u011Bsta a hlavn\u00ED m\u011Bsta."),
            A("Jak se naz\u00FDv\u00E1 m\u011B\u0159\u00EDtko 1:50 000 v metrech?",
                new[] { "1 cm = 500 m", "1 cm = 50 m", "1 cm = 5 km" }, 0,
                "50 000 cm = 500 m. Jeden centimetr na map\u011B je p\u016Fl kilometru ve skute\u010Dnosti."),
            A("K \u010Demu slou\u017E\u00ED legenda mapy?",
                new[] { "Vysv\u011Btlen\u00ED symbol\u016F na map\u011B", "M\u011B\u0159en\u00ED vzd\u00E1lenost\u00ED", "Ukazov\u00E1n\u00ED severu" }, 0,
                "Legenda vysv\u011Btluje, co znamenaj\u00ED barvy a symboly."),
            A("Kolik metr\u016F nad mo\u0159em m\u00E1 vrchol Snezka?",
                new[] { "1603 m", "1600 m", "1603 km" }, 0,
                "Sn\u011B\u017Eka je nejvy\u0161\u0161\u00ED hora v \u010Cesk\u00E9 republice, 1603 m n. m."),
            A("Co znamen\u00E1 f\u00FDzick\u00E1 mapa?",
                new[] { "Mapa, kter\u00E1 ukazuje hory, \u0159eky a v\u00FD\u0161kov\u00E9 rozd\u00EDly", "Mapa st\u00E1t\u016F", "Mapa po\u010Das\u00ED" }, 0,
                "F\u00FDzick\u00E1 mapa ukazuje p\u0159\u00EDrodn\u00ED \u00FAtvary a nadmo\u0159skou v\u00FD\u0161ku \u2013 barvy od zelen\u00E9 po hn\u011Bdou."),
            A("Kter\u00E1 sv\u011Btov\u00E1 strana je v\u017Edy na opa\u010Dn\u00E9 stran\u011B ne\u017E sever?",
                new[] { "Jih", "V\u00FDchod", "Z\u00E1pad" }, 0,
                "Jih je proti severu. Na map\u011B je dole."),
            A("Jak se po\u010D\u00EDt\u00E1 vzd\u00E1lenost na map\u011B?",
                new[] { "Zm\u011B\u0159\u00EDme centimetrem a vyn\u00E1sob\u00EDme m\u011B\u0159\u00EDtkem", "Podle barev", "Podle po\u010Das\u00ED" }, 0,
                "Zm\u011B\u0159\u00EDme vzd\u00E1lenost v cm a p\u0159epo\u010Dteme podle m\u011B\u0159\u00EDtka."),
        };
    }

    // ---- 3) Atmosfera --------------------------------------------------

    public static LessonTopic Atmosfera()
    {
        return new LessonTopic(
            "Atmosf\u00E9ra",
            "Vrstvy vzduchu, podneb\u00ED a po\u010Das\u00ED",
            "Tip: atmosf\u00E9ra je vzdu\u0161n\u00FD obal Zem\u011B. D\u011Bl\u00ED se na troposf\u00E9ru, stratosf\u00E9ru a dal\u0161\u00ED vrstvy.",
            new[]
            {
                "Co je atmosf\u00E9ra",
                "Vrstvy atmosf\u00E9ry",
                "Po\u010Das\u00ED a podneb\u00ED",
                "Vzdu\u0161n\u00E9 hmoty a fronty",
                "V\u011Btru",
                "Sklen\u00EDkov\u00FD efekt",
            },
            new[]
            {
                "Atmosf\u00E9ra je sm\u011Bs plyn\u016F \u2013 hlavn\u011B dus\u00EDk (78 %) a kysl\u00EDk (21 %). Chr\u00E1n\u00ED n\u00E1s p\u0159ed kosmem a dr\u017E\u00ED teplo.",
                "Troposf\u00E9ra je nejni\u017E\u0161\u00ED vrstva (do asi 12 km) \u2013 tam je v\u011Bt\u0161ina vzduchu a po\u010Das\u00ED. Nad n\u00ED je stratosf\u00E9ra s oz\u00F3novou vrstvou.",
                "Po\u010Das\u00ED je stav atmosf\u00E9ry v jednom m\u00EDst\u011B a \u010Dase (dnes pr\u0161\u00ED). Podneb\u00ED je pr\u016Fm\u011Brn\u00E9 po\u010Das\u00ED za mnoho let.",
                "Vzdu\u0161n\u00E1 hmota je velk\u00E1 masa vzduchu se stejn\u00FDmi vlastnostmi. Fronta je rozhran\u00ED mezi teplou a studenou hmotou \u2013 tam vznik\u00E1 po\u010Das\u00ED.",
                "V\u00EDtr vznik\u00E1, kdy\u017E vzduch proudi z m\u00EDsta s vy\u0161\u0161\u00EDm tlakem do m\u00EDsta s ni\u017E\u0161\u00EDm tlakem. Jeho sm\u011Br a rychlost ukazuje v\u011Btrn\u00E1 r\u016F\u017Eice.",
                "Sklen\u00EDkov\u00FD efekt: plyny v atmosf\u00E9\u0159e (CO2) zadr\u017Euj\u00ED teplo. Bez nich by byla Zem\u011B mraziv\u00E1, ale jejich p\u0159ebytek planetu otepluje.",
            },
            AtmosferaBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] AtmosferaBank()
    {
        return new QuizQuestion[]
        {
            A("Kter\u00FD plyn je v atmosf\u00E9\u0159e nejv\u00EDc?",
                new[] { "Dus\u00EDk", "Kysl\u00EDk", "Oxid uhli\u010Dit\u00FD" }, 0,
                "Vzduch tvo\u0159\u00ED z 78 % dus\u00EDk a z 21 % kysl\u00EDk."),
            A("Kolik kysl\u00EDku je ve vzduchu?",
                new[] { "Asi 21 %", "Asi 50 %", "Asi 1 %" }, 0,
                "Kysl\u00EDk je ve vzduchu zastoupen zhruba 21 %."),
            A("Jak\u00FD je rozd\u00EDl mezi po\u010Das\u00EDm a podneb\u00EDm?",
                new[] { "Po\u010Das\u00ED je okam\u017Eit\u00E9, podneb\u00ED je dlouhodob\u00FD pr\u016Fm\u011Br", "Je to tot\u00E9\u017En\u00E9", "Po\u010Das\u00ED je v l\u00E9t\u011B, podneb\u00ED v zim\u011B" }, 0,
                "Po\u010Das\u00ED se m\u011Bn\u00ED ka\u017Ed\u00FD den, podneb\u00ED je pr\u016Fm\u011Brem za mnoho let."),
            A("Ve kter\u00E9 vrstv\u011B atmosf\u00E9ry je v\u011Bt\u0161ina po\u010Das\u00ED?",
                new[] { "V troposf\u00E9\u0159e", "Ve stratosf\u00E9\u0159e", "V mezosf\u00E9\u0159e" }, 0,
                "Troposf\u00E9ra je nejni\u017E\u0161\u00ED vrstva - tam je v\u011Bt\u0161ina vzduchu a po\u010Das\u00ED."),
            A("Kde je oz\u00F3nov\u00E1 vrstva?",
                new[] { "Ve stratosf\u00E9\u0159e", "U zemsk\u00E9ho povrchu", "V j\u00E1dru Zem\u011B" }, 0,
                "Oz\u00F3nov\u00E1 vrstva je ve stratosf\u00E9\u0159e a chr\u00E1n\u00ED n\u00E1s p\u0159ed ultrafialov\u00FDm z\u00E1\u0159en\u00EDm."),
            A("Co zp\u016Fsobuje v\u00EDtr?",
                new[] { "Rozd\u00EDl atmosf\u00E9rick\u00E9ho tlaku", "F\u00E1ze M\u011Bs\u00EDce", "Teplota vody" }, 0,
                "Vzduch proud\u00ED z vy\u0161\u0161\u00EDho tlaku do ni\u017E\u0161\u00EDho - to je v\u00EDtr."),
            A("Co je sklen\u00EDkov\u00FD efekt?",
                new[] { "Zadr\u017Eov\u00E1n\u00ED tepla v atmosf\u00E9\u0159e plyny", "Zm\u011Bna po\u010Das\u00ED v l\u00E9t\u011B", "Vznik hurik\u00E1nu" }, 0,
                "Sklen\u00EDkov\u00E9 plyny zadr\u017Euj\u00ED teplo. Jejich p\u0159ebytek zp\u016Fsobuje glob\u00E1ln\u00ED oteplov\u00E1n\u00ED."),
            A("Kter\u00FD plyn zp\u016Fsobuje hlavn\u011B sklen\u00EDkov\u00FD efekt?",
                new[] { "Oxid uhli\u010Dit\u00FD", "Dus\u00EDk", "Kysl\u00EDk" }, 0,
                "Oxid uhli\u010Dit\u00FD (CO2) je nejv\u00EDc sklen\u00EDkov\u00FD plyn, vznik\u00E1 ho\u0159en\u00EDm a dopravou."),
            A("Jak se naz\u00FDv\u00E1 p\u0159echod tepl\u00E9 a studen\u00E9 vzdu\u0161n\u00E9 hmoty?",
                new[] { "Fronta", "Izoterma", "Izobara" }, 0,
                "Fronta je rozhran\u00ED vzdu\u0161n\u00FDch hmot - tam vznikaj\u00ED oblaka a sra\u017Eky."),
            A("Jak se m\u011B\u0159\u00ED teplota vzduchu?",
                new[] { "Teplom\u011Brem", "Barometrem", "Rychlom\u011Brem" }, 0,
                "Teplota vzduchu se m\u011B\u0159\u00ED teplom\u011Brem. Barometr m\u011B\u0159\u00ED tlak."),
            A("Co jsou pas\u00E1ty?",
                new[] { "St\u00E1l\u00E9 v\u011Btru v tropick\u00FDch oblastech", "Sopky", "Oce\u00E1nsk\u00E9 proudy" }, 0,
                "Pas\u00E1ty jsou st\u00E1l\u00E9 v\u011Btru, kter\u00E9 foukaj\u00ED k rovniku."),
            A("Kter\u00E1 vrstva atmosf\u00E9ry je nejv\u00FD\u0161e?",
                new[] { "Exosf\u00E9ra", "Troposf\u00E9ra", "Stratosf\u00E9ra" }, 0,
                "Exosf\u00E9ra je nejvy\u0161\u0161\u00ED vrstva atmosf\u00E9ry, p\u0159ech\u00E1z\u00ED do kosmu."),
            A("Jak se naz\u00FDv\u00E1 za\u0159\u00EDzen\u00ED na m\u011B\u0159en\u00ED atmosf\u00E9rick\u00E9ho tlaku?",
                new[] { "Barometr", "Anemometr", "Vlhkom\u011Br" }, 0,
                "Barometr m\u011B\u0159\u00ED atmosf\u00E9rick\u00FD tlak. Anemometr m\u011B\u0159\u00ED v\u00EDtr."),
        };
    }

    // ---- 4) Hydrosfera -------------------------------------------------

    public static LessonTopic Hydrosfera()
    {
        return new LessonTopic(
            "Hydrosf\u00E9ra",
            "Oce\u00E1ny, \u0159eky, jezera a ledovce",
            "Tip: hydrosf\u00E9ra je voda na Zemi \u2013 oce\u00E1ny, \u0159eky, jezera, podzemn\u00ED voda i led.",
            new[]
            {
                "Vodn\u00ED obal",
                "Oce\u00E1ny",
                "\u0158eky",
                "Jezera",
                "Podzemn\u00ED voda",
                "Ledovce",
                "Kolob\u011Bh vody",
            },
            new[]
            {
                "Voda pokr\u00FDv\u00E1 71 % povrchu Zem\u011B. V\u011Bt\u0161ina je slan\u00E1 \u2013 jen 2,5 % vody je sladk\u00E1.",
                "Oce\u00E1n je velk\u00E1 slan\u00E1 vodn\u00ED plocha. Nejv\u011Bt\u0161\u00ED je Tich\u00FD oce\u00E1n, pak Atlantsk\u00FD a Indick\u00FD.",
                "\u0158eka pramen\u00ED, te\u010De dol\u016F a v\u00FAst\u00ED do mo\u0159e nebo jezera. Na \u0159ece m\u016F\u017Ee b\u00FDt meandr \u2013 z\u00E1to\u010Dina.",
                "Jezero je vodn\u00ED plocha obklopen\u00E1 pevninou. Nejv\u011Bt\u0161\u00ED jezero na sv\u011Bt\u011B je Kaspick\u00E9 mo\u0159e.",
                "Podzemn\u00ED voda prosakuje p\u016Fdou a horninami. Vydatn\u00E1 je v \u0161t\u011Brkov\u00FDch n\u00E1plavech \u0159ek.",
                "Ledovce jsou velk\u00E9 masy ledu \u2013 v hor\u00E1ch (horsk\u00E9) a v pol\u00E1rn\u00EDch oblastech (kontinent\u00E1ln\u00ED). Antarktida m\u00E1 nejv\u00EDc ledu.",
                "Kolob\u011Bh vody: voda se vypa\u0159uje z oce\u00E1n\u016F, tvo\u0159\u00ED oblaka, pr\u0161\u00ED a te\u010De zp\u011Bt do mo\u0159e. Slunce ho poh\u00E1n\u00ED.",
            },
            HydrosferaBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] HydrosferaBank()
    {
        return new QuizQuestion[]
        {
            A("Kolik procent povrchu Zem\u011B pokr\u00FDv\u00E1 voda?",
                new[] { "Asi 71 %", "Asi 50 %", "Asi 90 %" }, 0,
                "Voda tvo\u0159\u00ED zhruba 71 % povrchu Zem\u011B, v\u011Bt\u0161ina je slan\u00E1."),
            A("Kter\u00FD oce\u00E1n je nejv\u011Bt\u0161\u00ED?",
                new[] { "Tich\u00FD oce\u00E1n", "Atlantsk\u00FD oce\u00E1n", "Indick\u00FD oce\u00E1n" }, 0,
                "Tich\u00FD oce\u00E1n je nejv\u011Bt\u0161\u00ED \u2013 pokr\u00FDv\u00E1 asi t\u0159etinu planety."),
            A("Jak se naz\u00FDv\u00E1 m\u00EDsto, kde \u0159eka vznik\u00E1?",
                new[] { "Pramen", "\u00DAst\u00ED", "Meandr" }, 0,
                "\u0158eka za\u010D\u00EDn\u00E1 pramenem a kon\u010D\u00ED \u00FAst\u00EDm do mo\u0159e nebo jezera."),
            A("Co je meandr?",
                new[] { "Z\u00E1to\u010Dina \u0159eky", "Vodop\u00E1d", "Jezero" }, 0,
                "Meandr je z\u00E1to\u010Dina \u0159eky vznikl\u00E1 eroz\u00ED a usazov\u00E1n\u00EDm."),
            A("Kde je nejv\u00EDc sladk\u00E9 vody?",
                new[] { "V ledovc\u00EDch a pol\u00E1rn\u00EDch ledech", "V \u0159ek\u00E1ch", "V jezerech" }, 0,
                "V\u011Bt\u0161ina sladk\u00E9 vody je zmrzl\u00E1 v ledovc\u00EDch a na pol\u00E1rn\u00EDch ledov\u00FDch \u0161t\u00EDtech."),
            A("Co je kolob\u011Bh vody?",
                new[] { "Pohyb vody mezi oce\u00E1nem, vzduchem a pevninou", "Vzn\u00EDk jezer", "T\u00E1n\u00ED ledu" }, 0,
                "Voda se vypa\u0159uje, tvo\u0159\u00ED oblaka a pr\u0161\u00ED - kolob\u011Bh vody poh\u00E1n\u00ED Slunce."),
            A("Kter\u00E9 jezero je nejv\u011Bt\u0161\u00ED na sv\u011Bt\u011B?",
                new[] { "Kaspick\u00E9 mo\u0159e", "Baikal", "Viktoriino jezero" }, 0,
                "Kaspick\u00E9 mo\u0159e je nejv\u011Bt\u0161\u00ED jezero na sv\u011Bt\u011B."),
            A("Kter\u00E1 \u010Desk\u00E1 \u0159eka je nejdel\u0161\u00ED?",
                new[] { "Vltava", "Labe", "Morava" }, 0,
                "Vltava je nejdel\u0161\u00ED \u010Desk\u00E1 \u0159eka (asi 430 km)."),
            A("Co je podzemn\u00ED voda?",
                new[] { "Voda pod povrchem p\u016Fdy", "Voda v mrac\u00EDch", "Voda v \u0159ece" }, 0,
                "Podzemn\u00ED voda prosakuje p\u016Fdou a horninami - z n\u00ED se \u010Derp\u00E1 voda ze studn\u00ED."),
            A("Kter\u00E1 p\u0159\u00EDrodn\u00ED ud\u00E1lost zp\u016Fsobuje z\u00E1plavy?",
                new[] { "Siln\u00E9 de\u0161t\u011B a t\u00E1n\u00ED sn\u011Bhu", "V\u00EDtr", "Zemn\u011Bt\u0159esen\u00ED" }, 0,
                "Velk\u00E9 mno\u017Estv\u00ED vody najednou zp\u016Fsobuje z\u00E1plavy \u0159ek."),
            A("Kter\u00E1 \u010D\u00E1st sv\u011Bta je p\u0159ev\u00E1\u017En\u011B pokryta ledovcov\u00FDm p\u0159\u00EDkrovem?",
                new[] { "Antarktida", "Afrika", "Austr\u00E1lie" }, 0,
                "Antarktida je pokryta tlust\u00FDm ledovcov\u00FDm p\u0159\u00EDkrovem a dr\u017E\u00ED nejv\u00EDc sladk\u00E9 vody."),
            A("Jak se naz\u00FDv\u00E1 m\u00EDsto, kde \u0159eka v\u00FAst\u00ED do mo\u0159e?",
                new[] { "\u00DAst\u00ED", "Pramen", "Delta" }, 0,
                "\u00DAst\u00ED je m\u00EDsto, kde \u0159eka kon\u010D\u00ED. Kdy\u017E se rozd\u011Bl\u00ED na ramena, vznik\u00E1 delta."),
            A("Kter\u00FD oce\u00E1n le\u017E\u00ED mezi Evropou, Afrikou a Amerikou?",
                new[] { "Atlantsk\u00FD oce\u00E1n", "Tich\u00FD oce\u00E1n", "Severn\u00ED ledov\u00FD oce\u00E1n" }, 0,
                "Atlantsk\u00FD oce\u00E1n le\u017E\u00ED mezi Evropou a Afrikou na jedn\u00E9 st\u0159E a Amerikou na druh\u00E9 st\u0159E."),
        };
    }

    // ---- 5) Litosfera --------------------------------------------------

    public static LessonTopic Litosfera()
    {
        return new LessonTopic(
            "Litosf\u00E9ra",
            "Vrstvy Zem\u011B, desky, sopky a zem\u011Bt\u0159esen\u00ED",
            "Tip: Zemi si p\u0159edstav jako cibuli \u2013 j\u00E1dro, pl\u00E1\u0161\u0165 a k\u016Fra; k\u016Fra je na tenk\u00E9m povrchu z rozlomen\u00FDch desek.",
            new[]
            {
                "Vrstvy Zem\u011B",
                "Tektonick\u00E9 desky",
                "Sopky",
                "Zem\u011Bt\u0159esen\u00ED",
                "Horniny",
                "P\u016Fdy a eroze",
            },
            new[]
            {
                "Zem\u011B m\u00E1 j\u00E1dro (velmi tepl\u00E9), pl\u00E1\u0161\u0165 a tenkou k\u016Fru. K\u016Fra je na povrchu tenk\u00E1, jen n\u011Bkolik des\u00EDtek kilometr\u016F.",
                "Litosf\u00E9ra je rozlomen\u00E1 na velk\u00E9 desky (tektonick\u00E9). Pohybuj\u00ED se po pl\u00E1\u0161ti, proto vznikaj\u00ED hory a zem\u011Bt\u0159esen\u00ED.",
                "Sopka je m\u00EDsto, kde magma z pl\u00E1\u0161t\u011B pronikne na povrch. L\u00E1va, popel a plyny vylet\u00ED k nebi.",
                "Zem\u011Bt\u0159esen\u00ED vznik\u00E1, kdy\u017E se desky trhnou a uvoln\u00ED nahromad\u011Bn\u00E1 energie. M\u011B\u0159\u00ED se na Richterov\u011B stupnici.",
                "Horniny se d\u011Bl\u00ED na vyv\u0159el\u00E9 (granit), usazen\u00E9 (p\u00EDskovec) a p\u0159em\u011Bn\u011Bn\u00E9 (mramor).",
                "P\u016Fda vznik\u00E1 zv\u011Btr\u00E1v\u00E1n\u00EDm hornin a rozpadem rostlin. Eroze je odnos zv\u011Btral\u00E9ho materi\u00E1lu vodou nebo v\u011Btrem.",
            },
            LitosferaBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] LitosferaBank()
    {
        return new QuizQuestion[]
        {
            A("Jak se naz\u00FDv\u00E1 tenk\u00E1 vrstva na povrchu Zem\u011B?",
                new[] { "Zemsk\u00E1 k\u016Fra", "Pl\u00E1\u0161\u0165", "J\u00E1dro" }, 0,
                "K\u016Fra je nejten\u010D\u00ED vrstva Zem\u011B \u2013 na n\u00ED \u017Eijeme."),
            A("Kde je v Zem\u011B nejtepleji?",
                new[] { "V j\u00E1d\u0159e", "Na povrchu", "V atmosf\u00E9\u0159e" }, 0,
                "Zemn\u00ED j\u00E1dro m\u00E1 teplotu tis\u00EDc\u016F stup\u0148\u016F Celsia."),
            A("Co jsou tektonick\u00E9 desky?",
                new[] { "Velk\u00E9 \u010D\u00E1sti zemsk\u00E9 k\u016Fry, kter\u00E9 se pohybuj\u00ED", "Vrstvy atmosf\u00E9ry", "Oce\u00E1nsk\u00E9 proudy" }, 0,
                "Desky se posouvaj\u00ED po pl\u00E1\u0161ti, jejich pohyb zp\u016Fsobuje zem\u011Bt\u0159esen\u00ED a sope\u010Dnou \u010Dinnost."),
            A("Jak se naz\u00FDv\u00E1 magma, kter\u00E1 se dostane na povrch Zem\u011B?",
                new[] { "L\u00E1va", "Hornina", "Uhl\u00ED" }, 0,
                "Magma na povrchu je l\u00E1va. Sope\u010Dn\u00E9 l\u00E1v\u011B se \u0159\u00EDk\u00E1 t\u00E9\u017E proud."),
            A("\u010C\u00EDm se m\u011B\u0159\u00ED s\u00EDla zem\u011Bt\u0159esen\u00ED?",
                new[] { "Richterovou stupnic\u00ED", "Beaufortovou stupnic\u00ED", "Celsiem" }, 0,
                "S\u00EDla zem\u011Bt\u0159esen\u00ED se m\u011B\u0159\u00ED na Richterov\u011B stupnici."),
            A("Jak se naz\u00FDv\u00E1 hornina vznikl\u00E1 zchladnut\u00EDm magmatu?",
                new[] { "Vyv\u0159el\u00E1", "Usazen\u00E1", "P\u0159em\u011Bn\u011Bn\u00E1" }, 0,
                "Vyv\u0159el\u00E9 horniny vznikaj\u00ED z magmatu (nap\u0159. granit a \u010Dedi\u010D)."),
            A("Co je v\u00E1penec?",
                new[] { "Usazen\u00E1 hornina", "Vyv\u0159el\u00E1 hornina", "Kov" }, 0,
                "V\u00E1penec je usazen\u00E1 hornina z musl\u00ED a uhli\u010Ditanu v\u00E1penat\u00E9ho."),
            A("Jak se naz\u00FDv\u00E1 m\u00EDsto, odkud vych\u00E1z\u00ED zem\u011Bt\u0159esen\u00ED?",
                new[] { "Ohnisko", "Sopka", "Pramen" }, 0,
                "Zem\u011Bt\u0159esen\u00ED vych\u00E1z\u00ED z ohn\u00EDska hluboko v zemi a na povrchu se \u0161\u00ED\u0159\u00ED jako vlny."),
            A("Kter\u00E1 hora je v \u010Cesk\u00E9 republice nejvy\u0161\u0161\u00ED?",
                new[] { "Sn\u011B\u017Eka", "Prad\u011Bd", "Svidn\u00EDk" }, 0,
                "Sn\u011B\u017Eka v Krkono\u0161\u00EDch m\u011B\u0159\u00ED 1603 m n. m."),
            A("Co zp\u016Fsobuje eroze?",
                new[] { "Odnos materi\u00E1lu vodou a v\u011Btrem", "Rozpad hornin", "Vyvr\u0159el\u00ED magmatu" }, 0,
                "Eroze je odnos zv\u011Btral\u00E9ho materi\u00E1lu - voda a v\u00EDtr \u010Dasem obrousuj\u00ED p\u016Fdu a horninu."),
            A("Kter\u00E1 sopka je nejvy\u0161\u0161\u00ED na sv\u011Bt\u011B?",
                new[] { "Ojos del Salado", "Vesuv", "Etna" }, 0,
                "Ojos del Salado v And\u00E1ch je nejvy\u0161\u0161\u00ED sopka sv\u011Bta, p\u0159es 6800 m."),
            A("Kter\u00E1 hornina se naz\u00FDv\u00E1 mramor?",
                new[] { "P\u0159em\u011Bn\u011Bn\u00E1", "Usazen\u00E1", "Vyv\u0159el\u00E1" }, 0,
                "Mramor vznik\u00E1 p\u0159em\u011Bnou v\u00E1pence tlakem a teplem."),
            A("Jak se naz\u00FDv\u00E1 velk\u00E1 pr\u016Frva v zemsk\u00E9 k\u016Fra, kudy stoup\u00E1 magma?",
                new[] { "Sope\u010Dn\u00FD kom\u00EDn", "Koryto", "J\u00E1ma" }, 0,
                "Magma stoup\u00E1 sope\u010Dn\u00FDm kom\u00EDnem a vylet\u00ED v k\u016Elu."),
        };
    }

    // ---- 6) Biosfera ---------------------------------------------------

    public static LessonTopic Biosfera()
    {
        return new LessonTopic(
            "Biosf\u00E9ra",
            "\u017Divot na Zemi \u2013 biomy, pralesy, stepi a p\u016Fdy",
            "Tip: biosf\u00E9ra je \u010D\u00E1st Zem\u011B, kde je \u017Eivot \u2013 od povrchu p\u016Fdy po n\u011Bkolik kilometr\u016F nad n\u00ED.",
            new[]
            {
                "Co je biosf\u00E9ra",
                "Biomy",
                "De\u0161tn\u00FD prales",
                "Stepi a savany",
                "Tundra",
                "\u017Divot v \u010Desk\u00FDch les\u00EDch",
            },
            new[]
            {
                "Biosf\u00E9ra zahrnuje v\u0161echny \u017Eiv\u00E9 organismy \u2013 rostliny, zv\u00ED\u0159ata i lidi. Je to nejten\u010D\u00ED \u017Eiv\u00E1 vrstva planety.",
                "Biom je velk\u00E9 \u00FAzem\u00ED se stejn\u00FDm podneb\u00EDm a rostlinstvem \u2013 prales, step, tundra, pou\u0161\u0165.",
                "V tropick\u00E9m de\u0161tn\u00E9m pralese je po cel\u00FD rok teplo a vlhko. Rostou tam stromy ve vrstv\u00E1ch a \u017Eije tam nejv\u00EDc druh\u016F na sv\u011Bt\u011B.",
                "Step a savana jsou travinn\u00E9 oblasti. V savan\u011B jsou obdob\u00ED de\u0161\u0165\u016F a sucha. \u017Dij\u00ED tam zebry, lvi a \u017Eirafy.",
                "Tundra je chladn\u00E1 oblast bez strom\u016F \u2013 mechy, li\u0161ejn\u00EDky a n\u00EDzk\u00E9 ke\u0159e. P\u016Fda je zamrzl\u00E1 (permafrost).",
                "V \u010D\u00E1esk\u00FDch les\u00EDch rostou smrky, buky a borovice. \u017Dije tam srnec, li\u0161ka, datel a jelen.",
            },
            BiosferaBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] BiosferaBank()
    {
        return new QuizQuestion[]
        {
            A("Kde je nejv\u00EDc druh\u016F rostlin a zv\u00ED\u0159at?",
                new[] { "V tropick\u00E9m de\u0161tn\u00E9m pralese", "V tund\u0159e", "V pou\u0161ti" }, 0,
                "Tropick\u00FD de\u0161tn\u00FD prales m\u00E1 nejv\u011Bt\u0161\u00ED rozmanitost \u017Eivota na Zemi."),
            A("Co je biom?",
                new[] { "Velk\u00E1 oblast se stejn\u00FDm podneb\u00EDm a rostlinstvem", "Druh zv\u00ED\u0159ete", "Typ p\u016Fdy" }, 0,
                "Biomy jsou velk\u00E9 p\u0159\u00EDrodn\u00ED oblasti \u2013 pralesy, stepi, tundry, pou\u0161t\u011B."),
            A("Co je tundra?",
                new[] { "Chladn\u00E1 oblast bez strom\u016F s mechy", "Tropick\u00FD prales", "Pou\u0161\u0165 s p\u00EDskem" }, 0,
                "V tund\u0159e je v\u011B\u010Dn\u011B zmrzl\u00E1 p\u016Fda (permafrost) a rostou jen n\u00EDzk\u00E9 rostliny."),
            A("Kter\u00E1 zv\u00ED\u0159ata \u017Eij\u00ED v savan\u011B?",
                new[] { "Zebry, lvi a \u017Eirafy", "Ledn\u00ED medv\u011Bdi", "Tu\u010D\u0148\u00E1ci" }, 0,
                "Savana je travinn\u00E1 oblast s lvy, zebrami a \u017Eirafami."),
            A("Co je tropick\u00FD de\u0161tn\u00FD prales?",
                new[] { "Tepl\u00FD a vlhk\u00FD les s mnoha vrstvami", "Such\u00FD les v hor\u00E1ch", "Travnat\u00E1 planina" }, 0,
                "Prales je tepl\u00FD, vlhk\u00FD a \u017Eije v n\u011Bm nejv\u00EDc druh\u016F."),
            A("Kter\u00E1 zv\u00ED\u0159ata \u017Eij\u00ED v Arktid\u011B?",
                new[] { "Ledn\u00ED medv\u011Bdi", "Lvi", "\u017Dirafy" }, 0,
                "Ledn\u00ED medv\u011Bdi \u017Eij\u00ED v Arktid\u011B a lov\u00ED tulen\u011B na led\u011B."),
            A("Kter\u00E1 rostlina je typick\u00E1 pro \u010Desk\u00E9 lesy?",
                new[] { "Smrk a buk", "Baobab", "Kaktus" }, 0,
                "Smrk a buk jsou b\u011B\u017En\u00E9 stromy na\u0161ich les\u016F."),
            A("Co je pou\u0161t\u0165?",
                new[] { "Such\u00E1 oblast s m\u00E1lo sra\u017ekami", "Les s vodou", "Zamrzl\u00E1 p\u016Fda" }, 0,
                "Pou\u0161t\u011B jsou such\u00E9 oblasti s minimem sra\u017Eek \u2013 nap\u0159\u00EDklad Sahara."),
            A("Kdo je nejv\u011Bt\u0161\u00EDm pred\u00E1torem v oce\u00E1nu?",
                new[] { "\u017Dralok", "Delf\u00EDn", "Tule\u0148" }, 0,
                "\u017Draloci jsou vrcholov\u00ED pred\u00E1to\u0159i \u2013 reguluj\u00ED rovnov\u00E1hu v mo\u0159i."),
            A("Co je potravn\u00ED \u0159et\u011Bzec?",
                new[] { "Vztah, kdo co j\u00ED", "Sled potravin", "P\u011Bstitelsk\u00FD pl\u00E1n" }, 0,
                "Potravn\u00ED \u0159et\u011Bzec ukazuje, kdo koho j\u00ED \u2013 rostliny, bylinky, pred\u00E1to\u0159i."),
            A("Jak\u00E1 p\u016Fda je nej\u00FArodn\u011Bj\u0161\u00ED?",
                new[] { "Hn\u011Bdozem", "P\u00EDsek", "\u0160t\u011Brk" }, 0,
                "Hn\u011Bdozem (nebo \u010Der\u0148ozem) je bohat\u00E1 na \u017Eiviny a je nej\u00FArodn\u011Bj\u0161\u00ED."),
            A("Kde le\u017E\u00ED nejv\u011Bt\u0161\u00ED pou\u0161\u0165 sv\u011Bta?",
                new[] { "Sahara v Africe", "Gobi v Asii", "Atacama v Ji\u017En\u00ED Americe" }, 0,
                "Nejv\u011Bt\u0161\u00ED pou\u0161t\u00ED sv\u011Bta je Sahara na severu Afriky."),
            A("Co znamen\u00E1, \u017Ee je druh chr\u00E1n\u011Bn\u00FD?",
                new[] { "\u017De ho z\u00E1kon ch\u00E1n\u00ED p\u0159ed lovem a ni\u010Den\u00EDm", "Nen\u00ED v\u016Fbec vid\u011Bt", "\u017Dije jen v zoo" }, 0,
                "Chr\u00E1n\u011Bn\u00FD druh znamen\u00E1, \u017Ee z\u00E1kon zakazuje je lovit nebo ni\u010Dit jejich prost\u0159ed\u00ED."),
        };
    }

    // ---- 7) Svetadily --------------------------------------------------

    public static LessonTopic Svetadily()
    {
        return new LessonTopic(
            "Sv\u011Btad\u00EDly",
            "Kontinenty, oce\u00E1ny a jejich zaj\u00EDmavosti",
            "Tip: Zemi d\u011Bl\u00EDme na 7 sv\u011Btad\u00EDl\u016F: Asii, Afriku, Evropu, Ji\u017En\u00ED a Severn\u00ED Ameriku, Austr\u00E1lii a Antarktidu.",
            new[]
            {
                "Asie",
                "Afrika",
                "Evropa",
                "Amerika",
                "Austr\u00E1lie",
                "Antarktida",
                "Oce\u00E1ny",
            },
            new[]
            {
                "Asie je nejv\u011Bt\u0161\u00ED sv\u011Btad\u00EDl. \u017Dij\u00ED tam v\u00EDc ne\u017E polovina v\u0161ech lid\u00ED. Najdeme zde Mount Everest a \u010C\u00EDnu a Indii.",
                "Afrika je nejteplej\u0161\u00ED sv\u011Btad\u00EDl s velkou Saharou a de\u0161tn\u00FDmi pralesy. Prot\u00E9k\u00E1 ji Nil, nejdel\u0161\u00ED \u0159eka sv\u011Bta.",
                "Evropa je mal\u00FD sv\u011Btad\u00EDl s mnoha st\u00E1ty. Je bohat\u00E1 na historii a kulturu. Na v\u00FDchod\u011B le\u017E\u00ED \u010Cesko.",
                "Amerika se d\u011Bl\u00ED na Severn\u00ED a Ji\u017En\u00ED. P\u0159es ob\u011B kontinenty se t\u00E1hne poho\u0159\u00ED Kordil\u00E9ry \u2013 And\u00E9ly a Skalnat\u00E9 hory.",
                "Austr\u00E1lie je nejmen\u0161\u00ED sv\u011Btad\u00EDl. Je to ostrovn\u00ED kontinent s pou\u0161t\u00ED a klokanem. \u017Dij\u00ED tam p\u016Fvodn\u00ED obyvatel\u00E9 Aborid\u017Einci.",
                "Antarktida je nejchladn\u011Bj\u0161\u00ED sv\u011Btad\u00EDl. Je pokryta ledem a \u017Eije tam jen m\u00E1lo \u017Eivocich\u016F jako tu\u010D\u0148aci.",
                "Na Zemi je 5 oce\u00E1n\u016F: Tich\u00FD, Atlantsk\u00FD, Indick\u00FD, Severn\u00ED ledov\u00FD a Ji\u017En\u00ED (obklopuje Antarktidu).",
            },
            SvetadilyBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] SvetadilyBank()
    {
        return new QuizQuestion[]
        {
            A("Kter\u00FD sv\u011Btad\u00EDl je nejv\u011Bt\u0161\u00ED?",
                new[] { "Asie", "Afrika", "Amerika" }, 0,
                "Asie je nejv\u011Bt\u0161\u00ED sv\u011Btad\u00EDl a \u017Eije v n\u011Bm v\u00EDc ne\u017E polovina lid\u00ED sv\u011Bta."),
            A("Na kter\u00E9m sv\u011Btad\u00EDlu \u017Eije nejv\u00EDc lid\u00ED?",
                new[] { "V Asii", "V Evrop\u011B", "V Americe" }, 0,
                "Asie m\u00E1 nejv\u00EDc obyvatel \u2013 nejlidnat\u011Bj\u0161\u00ED zem\u011B jsou \u010C\u00EDna a Indie."),
            A("Kter\u00E1 \u0159eka je nejdel\u0161\u00ED na sv\u011Bt\u011B?",
                new[] { "Nil", "Amazonka", "Vltava" }, 0,
                "Nil prot\u00E9k\u00E1 Afrikou a je nejdel\u0161\u00ED \u0159ekou sv\u011Bta."),
            A("Kter\u00E1 pou\u0161\u0165 je nejv\u011Bt\u0161\u00ED?",
                new[] { "Sahara", "Gobi", "Kalahari" }, 0,
                "Sahara v severn\u00ED Africe je nejv\u011Bt\u0161\u00ED hork\u00E1 pou\u0161\u0165 sv\u011Bta."),
            A("Kter\u00E1 hora je nejvy\u0161\u0161\u00ED na Zemi?",
                new[] { "Mount Everest", "Kl\u00EDnovec", "Kilimand\u017E\u00E1ro" }, 0,
                "Mount Everest v Himal\u00E1ji m\u011B\u0159\u00ED 8849 m."),
            A("Kter\u00FD sv\u011Btad\u00EDl je nejmen\u0161\u00ED?",
                new[] { "Austr\u00E1lie", "Evropa", "Antarktida" }, 0,
                "Austr\u00E1lie je nejmen\u0161\u00ED sv\u011Btad\u00EDl \u2013 ostrovn\u00ED kontinent."),
            A("Kter\u00E9 zv\u00ED\u0159e je symbolem Austr\u00E1lie?",
                new[] { "Klokan", "Lama", "Ledn\u00ED medv\u011Bd" }, 0,
                "Klokan \u017Eije jen v Austr\u00E1lii a je symbolem zem\u011B."),
            A("Kter\u00FD sv\u011Btad\u00EDl je pokryt ledem?",
                new[] { "Antarktida", "Afrika", "Asie" }, 0,
                "Antarktida je nejchladn\u011Bj\u0161\u00ED sv\u011Btad\u00EDl a je cel\u00E1 pokryt\u00E1 ledem."),
            A("Kter\u00E9 poho\u0159\u00ED se t\u00E1hne Ji\u017En\u00ED Amerikou?",
                new[] { "Andy", "Alpy", "Himal\u00E1je" }, 0,
                "Andy se t\u00E1hnou pod\u00E9l z\u00E1padn\u00EDho pob\u0159e\u017E\u00ED Ji\u017En\u00ED Ameriky."),
            A("Kde le\u017E\u00ED \u010Cesk\u00E1 republika?",
                new[] { "Ve st\u0159edn\u00ED Evrop\u011B", "V Asii", "V Ji\u017En\u00ED Americe" }, 0,
                "\u010Cesko le\u017E\u00ED ve st\u0159edn\u00ED Evrop\u011B."),
            A("Kolik je oce\u00E1n\u016F na sv\u011Bt\u011B?",
                new[] { "5", "3", "7" }, 0,
                "V\u011Bt\u0161ina uv\u00E1d\u00ED 5 oce\u00E1n\u016F: Tich\u00FD, Atlantsk\u00FD, Indick\u00FD, Severn\u00ED a Ji\u017En\u00ED ledov\u00FD."),
            A("Kter\u00E1 zem\u011B je nejlidnat\u011Bj\u0161\u00ED?",
                new[] { "\u010C\u00EDna (s Indi\u00ED)", "Rusko", "Braz\u00EDlie" }, 0,
                "\u010C\u00EDna a Indie jsou nejlidnat\u011Bj\u0161\u00ED zem\u011B sv\u011Bta."),
            A("Kter\u00FD oce\u00E1n obklopuje Antarktidu?",
                new[] { "Ji\u017En\u00ED ledov\u00FD oce\u00E1n", "Tich\u00FD oce\u00E1n", "Atlantsk\u00FD oce\u00E1n" }, 0,
                "Ji\u017En\u00ED ledov\u00FD oce\u00E1n obklopuje Antarktidu ze v\u0161ech stran."),
        };
    }

    // ---- 8) cesko ------------------------------------------------------

    public static LessonTopic Cesko()
    {
        return new LessonTopic(
            "\u010Cesko",
            "Kraje, \u0159eky, hory a soused\u00E9 \u010Cesk\u00E9 republiky",
            "Tip: \u010Cesko je ve st\u0159edn\u00ED Evrop\u011B a soused\u00ED s Polskem, N\u011Bmeckem, Rakouskem a Slovenskem.",
            new[]
            {
                "Poloha a soused\u00E9",
                "Kraje",
                "\u0158eky",
                "Hory a poho\u0159\u00ED",
                "Jezera a rybn\u00EDky",
                "M\u011Bsta",
            },
            new[]
            {
                "\u010Cesko le\u017E\u00ED ve st\u0159edn\u00ED Evrop\u011B bez mo\u0159e. Soused\u00ED s Polskem (sever), N\u011Bmeckem (z\u00E1pad), Rakouskem (jih) a Slovenskem (v\u00FDchod).",
                "\u010Cesko m\u00E1 14 kraj\u016F. Hlavn\u00ED m\u011Bsto Praha je samostatn\u00FD kraj. Ka\u017Ed\u00FD kraj m\u00E1 sv\u00E9 krajsk\u00E9 m\u011Bsto.",
                "Nejv\u011Bt\u0161\u00ED \u0159eka je Vltava, prot\u00E9k\u00E1 Prahou. Labe te\u010De do N\u011Bmecka, Morava na v\u00FDchod a Odra do Polska.",
                "Hory: Krkono\u0161e (Sn\u011B\u017Eka 1603 m), \u0160umava, Beskydy, Krkono\u0161e a \u010Cesk\u00E9 st\u0159edoho\u0159\u00ED s \u0159\u00EDpem.",
                "Rybniky jsou typick\u00E9 pro ji\u017En\u00ED \u010Cechy \u2013 T\u0159ebo\u0148 a Ro\u017Emberk. Lipno je p\u0159ehradn\u00ED n\u00E1dr\u017E.",
                "Praha je hlavn\u00ED m\u011Bsto. Dal\u0161\u00ED velk\u00E1 m\u011Bsta: Brno, Ostrava, Plze\u0148, Olomouc, \u010Cesk\u00E9 Bud\u011Bjovice.",
            },
            CeskoGeoBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] CeskoGeoBank()
    {
        return new QuizQuestion[]
        {
            A("Se kter\u00FDmi st\u00E1ty soused\u00ED \u010Cesko?",
                new[] { "Polsko, N\u011Bmecko, Rakousko, Slovensko", "Ma\u010Farsko, Rakousko, Slovensko", "N\u011Bmecko, Rusko" }, 0,
                "\u010Cesko soused\u00ED s Polskem, N\u011Bmeckem, Rakouskem a Slovenskem."),
            A("Kter\u00E1 \u0159eka prot\u00E9k\u00E1 Prahou?",
                new[] { "Vltava", "Morava", "Odra" }, 0,
                "Praha le\u017E\u00ED na Vltav\u011B, kter\u00E1 se v\u00E9v\u00E1 do Labe."),
            A("Kolik kraj\u016F m\u00E1 \u010Cesk\u00E1 republika?",
                new[] { "14", "8", "20" }, 0,
                "\u010Cesko m\u00E1 14 kraj\u016F v\u010Detn\u011B hlavn\u00EDho m\u011Bsta Prahy."),
            A("Kter\u00E1 hora je nejvy\u0161\u0161\u00ED v \u010Cesku?",
                new[] { "Sn\u011B\u017Eka", "Prad\u011Bd", "Svidn\u00EDk" }, 0,
                "Sn\u011B\u017Eka v Krkono\u0161\u00EDch m\u011B\u0159\u00ED 1603 m."),
            A("Kter\u00E1 \u0159eka te\u010De na v\u00FDchod do Slovenska?",
                new[] { "Morava", "Vltava", "Berounka" }, 0,
                "Morava te\u010De v\u00FDchodn\u00ED \u010D\u00E1st\u00ED zem\u011B a \u00FAst\u00ED do Dunaje."),
            A("Kter\u00E9 m\u011Bsto je druh\u00E9 nejv\u011Bt\u0161\u00ED v \u010Cesku?",
                new[] { "Brno", "Plze\u0148", "Ostrava" }, 0,
                "Po Praze je druh\u00E9 nejv\u011Bt\u0161\u00ED m\u011Bsto Brno."),
            A("Kter\u00FD rybn\u00EDk je nejv\u011Bt\u0161\u00ED v \u010Cesku?",
                new[] { "Ro\u017Emberk", "T\u0159ebo\u0148", "Lipno" }, 0,
                "Ro\u017Emberk je nejv\u011Bt\u0161\u00ED rybn\u00EDk v \u010Cesku, le\u017E\u00ED u T\u0159ebon\u011B."),
            A("Do kter\u00E9ho mo\u0159e te\u010De Labe?",
                new[] { "Do Severn\u00EDho mo\u0159e", "Do \u010Cern\u00E9ho mo\u0159e", "Do Baltsk\u00E9ho mo\u0159e" }, 0,
                "Labe te\u010De p\u0159es N\u011Bmecko do Severn\u00EDho mo\u0159e."),
            A("Kter\u00E1 poho\u0159\u00ED le\u017E\u00ED na \u010Desk\u00E9m \u00FAzem\u00ED?",
                new[] { "\u0160umava a Krkono\u0161e", "Alpy", "Himal\u00E1je" }, 0,
                "Na \u010Desk\u00E9m \u00FAzem\u00ED le\u017E\u00ED \u0160umava, Krkono\u0161e a dal\u0161\u00ED poho\u0159\u00ED."),
            A("Kter\u00E1 zem\u011B le\u017E\u00ED na ji\u017En\u00ED hranici \u010Ceska?",
                new[] { "Rakousko", "Polsko", "N\u011Bmecko" }, 0,
                "Na jihu soused\u00ED \u010Cesko s Rakouskem."),
            A("Kter\u00E9 m\u011Bsto je statut\u00E1rn\u00EDm m\u011Bstem a le\u017E\u00ED na Morav\u011B?",
                new[] { "Brno", "Plze\u0148", "\u00D3st\u00ED nad Labem" }, 0,
                "Brno le\u017E\u00ED na Morav\u011B a je statut\u00E1rn\u00ED m\u011Bsto."),
            A("Jak\u00E1 je nejv\u011Bt\u0161\u00ED p\u0159ehrada v \u010Cesku podle objemu?",
                new[] { "Lipno", "Orl\u00EDk", "Vranov" }, 0,
                "Lipno na Vltav\u011B m\u00E1 nejv\u011Bt\u0161\u00ED objem vody ze v\u0161ech p\u0159ehrad."),
            A("Kter\u00E1 \u0159eka odt\u00E9k\u00E1 do Polska a do Baltsk\u00E9ho mo\u0159e?",
                new[] { "Odra", "\u00DApa", "Jizera" }, 0,
                "Odra te\u010De p\u0159es Polsko do Baltsk\u00E9ho mo\u0159e."),
        };
    }

    // ---- 9) Hospodarstvi -----------------------------------------------

    public static LessonTopic Hospodarstvi()
    {
        return new LessonTopic(
            "Hospod\u00E1\u0159stv\u00ED",
            "Pr\u016Fmysl, doprava, slu\u017Eby a sv\u011Btov\u00E1 ekonomika",
            "Tip: hospod\u00E1\u0159stv\u00ED d\u011Bl\u00EDme na prvotn\u00ED (zem\u011Bd\u011Blstv\u00ED), druhotn\u00E9 (pr\u016Fmysl) a t\u0159et\u00ED (slu\u017Eby).",
            new[]
            {
                "Druhy hospod\u00E1\u0159stv\u00ED",
                "Zem\u011Bd\u011Blstv\u00ED",
                "Pr\u016Fmysl",
                "Doprava",
                "Slu\u017Eby a cestovn\u00ED ruch",
                "Sv\u011Btov\u00E9 hospod\u00E1\u0159stv\u00ED",
            },
            new[]
            {
                "Hospod\u00E1\u0159stv\u00ED m\u00E1 t\u0159i sektory: prvotn\u00ED t\u011B\u017E\u00ED suroviny a p\u011Bstuje plodiny, druhotn\u00FD zpracov\u00E1v\u00E1 je v pr\u016Fmyslu, t\u0159et\u00ED poskytuje slu\u017Eby.",
                "Zem\u011Bd\u011Blstv\u00ED z\u00E1vis\u00ED na p\u016Fd\u011B a podneb\u00ED. V \u010Cesku se p\u011Bstuje obil\u00ED, brambory, \u0159epka a chmel.",
                "Pr\u016Fmysl: t\u011B\u017Eba, v\u00FDroba, zpracov\u00E1n\u00ED. \u010Cesko m\u00E1 stroj\u00EDrenstv\u00ED, potravin\u00E1\u0159stv\u00ED a automobilky.",
                "Doprava dopravuje lidi a zbo\u017E\u00ED. \u017Delezni\u010Dn\u00ED a silni\u010Dn\u00ED s\u00ED\u0165 spojuje m\u011Bsta. N\u011Bkter\u00E9 z\u00E1soby p\u0159ev\u00E1\u017E\u00ED lod\u011B.",
                "Slu\u017Eby jsou \u0161koly, nemocnice, obchody a cestovn\u00ED ruch. Turist\u00E9 p\u0159ij\u00ED\u017Ed\u011Bj\u00ED za pam\u00E1tkami a p\u0159\u00EDrodou.",
                "Nejv\u011Bt\u0161\u00ED ekonomiky sv\u011Bta jsou USA, \u010C\u00EDna a N\u011Bmecko. Obchod prob\u00EDh\u00E1 p\u0159es p\u0159\u00EDstavy a leti\u0161t\u011B.",
            },
            HospodarstviBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] HospodarstviBank()
    {
        return new QuizQuestion[]
        {
            A("Co pat\u0159\u00ED do prvotn\u00EDho sektoru hospod\u00E1\u0159stv\u00ED?",
                new[] { "Zem\u011Bd\u011Blstv\u00ED a t\u011B\u017Eba surovin", "Bankovnictv\u00ED", "Auto\u0161koly" }, 0,
                "Prvotn\u00ED sektor z\u00EDsk\u00E1v\u00E1 suroviny \u2013 zem\u011Bd\u011Blstv\u00ED, lesnictv\u00ED, t\u011B\u017Eba."),
            A("Co je t\u0159et\u00ED sektor hospod\u00E1\u0159stv\u00ED?",
                new[] { "Slu\u017Eby", "Pr\u016Fmysl", "Zem\u011Bd\u011Blstv\u00ED" }, 0,
                "T\u0159et\u00ED sektor \u2013 slu\u017Eby jako \u0161koly, obchody nebo cestovn\u00ED ruch."),
            A("Kter\u00E9 plodiny se p\u011Bstuj\u00ED v \u010Cesku?",
                new[] { "Obil\u00ED, brambory a chmel", "Ban\u00E1ny a k\u00E1va", "Kakao a \u010Daj" }, 0,
                "\u010Cesko m\u00E1 m\u00EDrn\u00E9 podneb\u00ED, p\u011Bstuj\u00ED se obil\u00ED, brambory, \u0159epka a chmel."),
            A("Kter\u00E1 v\u00FDroba je pro \u010Cesko typick\u00E1?",
                new[] { "Automobilov\u00E1", "T\u011B\u017Eba ropy", "P\u011Bstov\u00E1n\u00ED k\u00E1vy" }, 0,
                "Automobilov\u00E1 v\u00FDroba je v \u010Cesku velk\u00E1 - \u0160koda Auto, Toyota a dal\u0161\u00ED."),
            A("Co je doprava?",
                new[] { "P\u0159eprava lid\u00ED a zbo\u017E\u00ED", "V\u00FDroba potravin", "Zpracov\u00E1n\u00ED surovin" }, 0,
                "Doprava p\u0159esouv\u00E1 lid\u00ED a zbo\u017E\u00ED \u2013 po silnici, \u017Eeleznici, ve vzduchu a na vod\u011B."),
            A("Kter\u00E1 ekonomika je nejv\u011Bt\u0161\u00ED na sv\u011Bt\u011B?",
                new[] { "USA", "\u010C\u00EDna", "N\u011Bmecko" }, 0,
                "USA m\u00E1 nejv\u011Bt\u0161\u00ED hospod\u00E1\u0159stv\u00ED sv\u011Bta, \u010C\u00EDna je druh\u00E1."),
            A("Co jsou slu\u017Eby?",
                new[] { "\u010Cinnosti poskytovan\u00E9 lidem", "V\u00FDroba ve fabrice", "Lov ryb" }, 0,
                "Slu\u017Eby jsou \u010Dinnosti jako vzd\u011Bl\u00E1v\u00E1n\u00ED, zdravotnictv\u00ED, obchody a doprava."),
            A("Co je cestovn\u00ED ruch?",
                new[] { "Cestov\u00E1n\u00ED za pam\u00E1tkami a p\u0159\u00EDrodou", "Pr\u016Fmyslov\u00E1 v\u00FDroba", "T\u011B\u017Eba uhl\u00ED" }, 0,
                "Cestovn\u00ED ruch je turistika \u2013 lid\u00E9 cestuj\u00ED za pam\u00E1tkami a p\u0159\u00EDrodou."),
            A("Jak se naz\u00FDv\u00E1 m\u011Bsto, kam p\u0159iplouvaj\u00ED lod\u011B?",
                new[] { "P\u0159\u00EDstav", "N\u00E1dra\u017E\u00ED", "Leti\u0161t\u011B" }, 0,
                "P\u0159\u00EDstav je m\u00EDsto pro lod\u011B. P\u0159es n\u011Bj se p\u0159ev\u00E1\u017E\u00ED zbo\u017E\u00ED p\u0159es mo\u0159e."),
            A("Co je HDP?",
                new[] { "Hrub\u00FD dom\u00E1c\u00ED produkt", "Hors\u00E1 doprava po\u0161ty", "Hodinov\u011B d\u011Bl\u011Bn\u00E1 pr\u00E1ce" }, 0,
                "HDP ukazuje, kolik hodnoty zem\u011B za rok vytvo\u0159\u00ED. M\u011B\u0159\u00ED velikost ekonomiky."),
            A("Kter\u00E1 potravina se v \u010Cesku nep\u011Bstuje kv\u016Fli podneb\u00ED?",
                new[] { "Ban\u00E1ny", "Brambory", "\u0158epka" }, 0,
                "Ban\u00E1ny pot\u0159ebuj\u00ED tropick\u00E9 podneb\u00ED, v \u010Cesku je nem\u011Bly by se p\u011Bstovat."),
            A("Kter\u00E1 t\u011B\u017Eba se skoro ned\u011Bl\u00E1 v \u010Cesku?",
                new[] { "Ropy", "Uhl\u00ED", "V\u00E1pence" }, 0,
                "\u010Cesko t\u011B\u017E\u00ED uhl\u00ED a v\u00E1penec, ropa se t\u011B\u017E\u00ED jen velmi m\u00E1lo."),
            A("Co je hlavn\u00EDm smyslem obchodu?",
                new[] { "P\u0159eprava zbo\u017E\u00ED za pen\u00EDze", "V\u00FDroba elekt\u0159iny", "P\u011Bstov\u00E1n\u00ED" }, 0,
                "Obchod znamen\u00E1, \u017Ee n\u011Bkdo zbo\u017E\u00ED prod\u00E1v\u00E1 a jin\u00FD kupuje - spojuje v\u00FDrobce a z\u00E1kazn\u00EDky."),
            A("Kter\u00E1 vrstva lesa je nejvy\u0161\u0161\u00ED a tvo\u0159\u00ED ji koruny vysok\u00FDch strom\u016F?",
                new[] { "Korunov\u00FD patro", "Bylinn\u00E9 patro", "Ko\u0159enov\u00E9 patro" }, 0,
                "Les d\u011Bl\u00EDme na patra \u2013 nejv\u00FD\u0161 je korunov\u00FD, pod n\u00EDm ke\u0159ov\u00E9 a bylinn\u00E9 patro."),
            A("Co znamen\u00E1 pojem \u201Ep\u016Fdn\u00ED eroze\u201C?",
                new[] { "Odm\u00FDv\u00E1n\u00ED p\u016Fdy vodou a v\u011Btrem", "V\u00FDroba um\u011Bl\u00FDch hnojiv", "Zm\u011Bna podneb\u00ED" }, 0,
                "Eroze odplavuje nebo odfouk\u00E1v\u00E1 p\u016Fdu. Zpomaluj\u00ED ji rostliny, meze a p\u016Fdoochrann\u00E9 postupy."),
            A("Z \u010Deho se v\u011Bt\u0161ina elekt\u0159iny v \u010Cesku vyr\u00E1b\u00ED?",
                new[] { "Z uhl\u00ED a jadern\u00E9 energie", "Jen ze Slunce", "Jen z v\u011Btru" }, 0,
                "\u010Cesko m\u00E1 jadern\u00E9 elektr\u00E1rny Dukovany a Temel\u00EDn a mnoho uheln\u00FDch elektr\u00E1ren."),
            A("Pro\u010D je pr\u016Fmysl soust\u0159ed\u011Bn u velk\u00FDch \u0159ek a \u017Eeleznic?",
                new[] { "Snaz\u0161\u00ED doprava surovin a zbo\u017E\u00ED", "Lep\u0161\u00ED po\u010Das\u00ED", "V\u00EDce turist\u016F" }, 0,
                "Pr\u016Fmysl pot\u0159ebuje p\u0159epravit suroviny i v\u00FDrobky, proto vznik\u00E1 u dopravn\u00EDch cest."),
            A("Co je recyklace?",
                new[] { "Op\u011Btovn\u00E9 vyu\u017Eit\u00ED odpadu", "Vyhazov\u00E1n\u00ED odpadu do lesa", "Spalov\u00E1n\u00ED v\u0161eho odpadu" }, 0,
                "Recyklac\u00ED ze star\u00E9ho pap\u00EDru, skla nebo plastu vznik\u00E1 nov\u00FD materi\u00E1l. \u0160et\u0159\u00ED p\u0159\u00EDrodu."),
            A("Jak\u00FD dopravn\u00ED prost\u0159edek je nejrychlej\u0161\u00ED na dlouh\u00E9 vzd\u00E1lenosti?",
                new[] { "Letadlo", "Kolo", "Lo\u010F" }, 0,
                "Letadlo p\u0159elet\u00ED stovky kilometr\u016F za hodinu, proto je nejrychlej\u0161\u00ED na dlouh\u00E9 trasy."),
            A("Co je export?",
                new[] { "Prodej zbo\u017E\u00ED do zahrani\u010D\u00ED", "N\u00E1kup zbo\u017E\u00ED ze zahrani\u010D\u00ED", "V\u00FDroba pro vlastn\u00ED spot\u0159ebu" }, 0,
                "Export je v\u00FDvoz \u2013 zbo\u017E\u00ED se prod\u00E1v\u00E1 jin\u00FDm zem\u00EDm. Opakem je import."),
            A("Kter\u00E9 m\u011Bsto je nejv\u011Bt\u0161\u00ED pr\u016Fmyslov\u00E9 centrum Moravy?",
                new[] { "Brno", "Cheb", "Jihlava" }, 0,
                "Brno je druh\u00E9 nejv\u011Bt\u0161\u00ED m\u011Bsto \u010Ceska a velk\u00E9 pr\u016Fmyslov\u00E9 i univerzitn\u00ED centrum."),
            A("Co znamen\u00E1 udr\u017Eiteln\u00FD rozvoj?",
                new[] { "Rozv\u00EDjet se tak, aby zdroje vydr\u017Eely i pro dal\u0161\u00ED generace", "Co nejv\u00EDc postavit nov\u00E1ch tov\u00E1ren", "V\u0161echno zpracovat hned" }, 0,
                "Udr\u017Eiteln\u00FD rozvoj \u0161et\u0159\u00ED p\u0159\u00EDrodu i zdroje, aby se u\u017Eilo i dal\u0161\u00ED generac\u00EDm."),
            A("Co je turistick\u00FD ruch a jak \u010Cesku pom\u00E1h\u00E1?",
                new[] { "P\u0159in\u00E1\u0161\u00ED pen\u00EDze do region\u016F a vytv\u00E1\u0159\u00ED pracovn\u00ED m\u00EDsta", "Jen zvy\u0161uje dopravu", "Nep\u0159in\u00E1\u0161\u00ED \u017E\u00E1dn\u00FD p\u0159\u00EDjem" }, 0,
                "Turist\u00E9 utr\u00E1cej\u00ED v hotel\u00EDch, restaurac\u00EDch a pam\u00E1tk\u00E1ch, \u010D\u00EDm\u017E \u017Eiv\u00ED m\u00EDstn\u00ED regiony."),
            A("Kter\u00E1 zem\u011B je nejbli\u017E\u0161\u00EDm velk\u00FDm obchodn\u00EDm partnerem \u010Ceska?",
                new[] { "N\u011Bmecko", "Braz\u00EDlie", "Austr\u00E1lie" }, 0,
                "N\u011Bmecko le\u017E\u00ED hned za hranicemi a je nejv\u011Bt\u0161\u00EDm obchodn\u00EDm partnerem \u010Ceska."),
            A("Co znamen\u00E1 potravinov\u00E1 sob\u011Bsta\u010Dnost?",
                new[] { "\u017De zem\u011B um\u00ED vyrobit v\u011Bt\u0161inu potravin, kter\u00E9 pot\u0159ebuje", "\u017De se do zem\u011B nic nedov\u00E1\u017E\u00ED", "\u017De se nic neexportuje" }, 0,
                "Potravinov\u00E1 sob\u011Bsta\u010Dnost znamen\u00E1, \u017Ee v\u011Bt\u0161inu potravin zem\u011B vyp\u011Bstuje nebo vyrob\u00ED sama."),
        };
    }
}
