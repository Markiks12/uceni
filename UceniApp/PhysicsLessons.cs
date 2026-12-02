using System;
using System.Drawing;

/// <summary>
/// Ucebni obsah fyziky pro 8. a 9. tridu: pohyb a sila, tlak a vztlak, prace a energie,
/// elektrina, obvody, magnetismus, vlneni, optika a astronomie.
/// </summary>
public static class PhysicsLessons
{
    private static QuizQuestion Q(string prompt, string[] options, string explain)
    {
        return new QuizQuestion(prompt, options, 0, explain);
    }

    /// <summary>Otazka s jinym poradim odpovedi - spravna odpoved neni vzdy prvni.</summary>
    private static QuizQuestion A(string prompt, string[] options, int correct, string explain)
    {
        return new QuizQuestion(prompt, options, correct, explain);
    }

    // ---- 1) Pohyb a sila ------------------------------------------------

    public static LessonTopic Pohyb()
    {
        return new LessonTopic(
            "Pohyb a s\u00EDla",
            "Rychlost, dr\u00E1ha, \u010Das a Newtonovy z\u00E1kony",
            "Tip: rychlost = dr\u00E1ha : \u010Das. Kdy\u017E se n\u011Bco pohybuje stejnou rychlost\u00ED, je to rovnom\u011Brn\u00FD pohyb.",
            new[]
            {
                "Rychlost",
                "V\u00FDpo\u010Det dr\u00E1hy a \u010Dasu",
                "Rovnom\u011Brn\u00FD pohyb",
                "Pr\u016Fm\u011Brn\u00E1 rychlost",
                "S\u00EDla",
                "Newtonovy z\u00E1kony",
                "T\u0159en\u00ED a hmotnost",
            },
            new[]
            {
                "Rychlost ud\u00E1v\u00E1, kolik metr\u016F uraz\u00ED t\u011Bleso za sekundu. Zna\u010D\u00ED se v a m\u011B\u0159\u00ED v m/s (nebo km/h).",
                "Plat\u00ED v = s : t. Dr\u00E1ha je s = v \u00B7 t a \u010Das t = s : v.",
                "P\u0159i rovnom\u011Brn\u00E9m pohybu je rychlost st\u00E1le stejn\u00E1 - za ka\u017Edou sekundu uraz\u00ED t\u011Bleso stejn\u011B dlouhou dr\u00E1hu.",
                "Pr\u016Fm\u011Brn\u00E1 rychlost = cel\u00E1 dr\u00E1ha : cel\u00FD \u010Das. Nez\u00E1le\u017E\u00ED na tom, jak rychle se jelo v jednotliv\u00FDch \u00FAsec\u00EDch.",
                "S\u00EDla je p\u016Fsoben\u00ED, kter\u00E9 m\u011Bn\u00ED pohyb nebo tvar t\u011Blesa. Zna\u010D\u00ED se F a m\u011B\u0159\u00ED v newtonech (N).",
                "1. z\u00E1kon: t\u011Bleso setrv\u00E1v\u00E1 v klidu nebo v pohybu, dokud na n\u011Bj nep\u016Fsob\u00ED s\u00EDla. 2. z\u00E1kon: F = m \u00B7 a. 3. z\u00E1kon: s\u00EDla akce vyvol\u00E1 stejn\u011B velkou s\u00EDlu reakce opa\u010Dn\u00E9ho sm\u011Bru.",
                "Hmotnost t\u011Blesa je stejn\u00E1 v\u0161ude, ale t\u00EDhov\u00E1 s\u00EDla z\u00E1vis\u00ED na gravitaci. T\u0159en\u00ED brzd\u00ED pohyb a m\u011Bn\u00ED se podle povrchu.",
            },
            PohybBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] PohybBank()
    {
        return new QuizQuestion[]
        {
            A("T\u011Bleso uraz\u00ED 120 m za 20 s. Jakou m\u00E1 rychlost?",
                new[] { "6 m/s", "2 m/s", "2400 m/s" }, 0,
                "v = s : t = 120 : 20 = 6 m/s."),
            A("Cyklista jede 12 m/s po dobu 5 s. Jakou dr\u00E1hu uraz\u00ED?",
                new[] { "60 m", "2,4 m", "17 m" }, 0,
                "s = v \u00B7 t = 12 \u00B7 5 = 60 m."),
            A("Jak dlouho pojede auto 90 km rychlost\u00ED 30 km/h?",
                new[] { "3 h", "0,33 h", "2700 h" }, 0,
                "t = s : v = 90 : 30 = 3 h."),
            A("Co znamen\u00E1 rovnom\u011Brn\u00FD p\u0159\u00EDmo\u010Dar\u00FD pohyb?",
                new[] { "T\u011Bleso se pohybuje po p\u0159\u00EDmce st\u00E1lou rychlost\u00ED", "T\u011Bleso zrychluje", "T\u011Bleso stoj\u00ED" }, 0,
                "P\u0159i rovnom\u011Brn\u00E9m pohybu se rychlost nem\u011Bn\u00ED, t\u011Bleso uraz\u00ED za stejn\u00FD \u010Das stejn\u011B dlouhou dr\u00E1hu."),
            A("\u010C\u00EDm se m\u011B\u0159\u00ED s\u00EDla?",
                new[] { "Newton (N)", "Metr (m)", "Sekunda (s)" }, 0,
                "S\u00EDla se m\u011B\u0159\u00ED v newtonech a zapisujeme ji F."),
            A("Na jak\u00FDch jednotk\u00E1ch z\u00E1vis\u00ED t\u00EDhov\u00E1 s\u00EDla?",
                new[] { "Na hmotnosti a gravita\u010Dn\u00EDm zrychlen\u00ED", "Jen na objemu", "Na rychlosti t\u011Blesa" }, 0,
                "F = m \u00B7 g. Na M\u011Bs\u00EDci je g men\u0161\u00ED, proto je tam t\u00EDha men\u0161\u00ED, ale hmotnost z\u016Fst\u00E1v\u00E1 stejn\u00E1."),
            A("Kter\u00FD Newton\u016Fv z\u00E1kon \u0159\u00EDk\u00E1, \u017Ee s\u00EDla akce vyvol\u00E1 stejn\u011B velkou s\u00EDlu reakce?",
                new[] { "T\u0159et\u00ED z\u00E1kon", "Prvn\u00ED z\u00E1kon", "Druh\u00FD z\u00E1kon" }, 0,
                "3. z\u00E1kon popisuje vz\u00E1jemn\u00E9 p\u016Fsoben\u00ED dvou t\u011Bles - akce a reakce jsou stejn\u011B velk\u00E9 a opa\u010Dn\u00E9."),
            A("Jak se po\u010D\u00EDt\u00E1 pr\u016Fm\u011Brn\u00E1 rychlost?",
                new[] { "Cel\u00E1 dr\u00E1ha : cel\u00FD \u010Das", "Nejvy\u0161\u0161\u00ED rychlost : 2", "Dr\u00E1ha \u00B7 \u010Das" }, 0,
                "Pr\u016Fm\u011Brn\u00E1 rychlost = cel\u00E1 dr\u00E1ha d\u011Blen\u00E1 cel\u00FDm \u010Dasem."),
            A("Auto ujede prvn\u00EDch 100 km za 2 h a dal\u0161\u00EDch 100 km za 3 h. Jak\u00E1 je pr\u016Fm\u011Brn\u00E1 rychlost?",
                new[] { "40 km/h", "50 km/h", "30 km/h" }, 0,
                "Cel\u00E1 dr\u00E1ha 200 km, cel\u00FD \u010Das 5 h, v = 200 : 5 = 40 km/h."),
            A("P\u0159ev\u00ED\u0161 72 km/h na m/s.",
                new[] { "20 m/s", "72 m/s", "7,2 m/s" }, 0,
                "72 km/h = 72 000 m : 3600 s = 20 m/s."),
            A("Co brzd\u00ED pohyb t\u011Blesa po podlaze?",
                new[] { "T\u0159en\u00ED", "Zrychlen\u00ED", "Teplota" }, 0,
                "T\u0159en\u00ED p\u016Fsob\u00ED proti pohybu. Hladk\u00FD povrch t\u0159e m\u00E9n\u011B."),
            A("T\u011Bleso s hmotnost\u00ED 4 kg p\u016Fsob\u00ED s\u00EDla, kter\u00E1 mu d\u00E1v\u00E1 zrychlen\u00ED 3 m/s\u00B2. Jak velk\u00E1 je s\u00EDla?",
                new[] { "12 N", "7 N", "0,75 N" }, 0,
                "F = m \u00B7 a = 4 \u00B7 3 = 12 N."),
            A("Jak rychle jede vlak, kdy\u017E uraz\u00ED 300 km za 5 h?",
                new[] { "60 km/h", "1500 km/h", "6 km/h" }, 0,
                "v = 300 : 5 = 60 km/h."),
            A("Kolik je 15 m/s v km/h?",
                new[] { "54 km/h", "15 km/h", "4,2 km/h" }, 0,
                "15 m/s \u00B7 3,6 = 54 km/h."),
            A("Pro\u010D se p\u0159i j\u00EDzd\u011B v aut\u011B pou\u017E\u00EDv\u00E1 bezpe\u010Dnostn\u00ED p\u00E1s?",
                new[] { "Aby t\u011Blo p\u0159i prudk\u00E9m zabrzd\u011Bn\u00ED setrvalo na sedadle", "Aby auto bylo t\u011B\u017E\u0161\u00ED", "Aby se zv\u00FD\u0161ila rychlost auta" }, 0,
                "1. Newton\u016Fv z\u00E1kon: t\u011Blo chce setrvat v pohybu. P\u00E1s ho p\u0159i brzd\u011Bn\u00ED zadr\u017E\u00ED."),
            A("Jak\u00FD je vzorec pro 2. Newton\u016Fv z\u00E1kon?",
                new[] { "F = m \u00B7 a", "F = s : t", "F = v \u00B7 t" }, 0,
                "S\u00EDla se rovn\u00E1 hmotnosti kr\u00E1t zrychlen\u00ED: F = m \u00B7 a."),
            A("T\u011Bleso se pohybuje po p\u0159\u00EDmce, ale jeho rychlost kles\u00E1. Jak\u00FD je to pohyb?",
                new[] { "Nerovnom\u011Brn\u011B zpomalen\u00FD", "Rovnom\u011Brn\u00FD", "T\u011Bleso stoj\u00ED" }, 0,
                "Kdy\u017E se rychlost m\u011Bn\u00ED, pohyb nen\u00ED rovnom\u011Brn\u00FD. Kles\u00E1-li, je zpomalen\u00FD."),
            A("K\u00E1men pad\u00E1 voln\u00FDm p\u00E1dem. Co na n\u011Bj p\u016Fsob\u00ED?",
                new[] { "T\u00EDhov\u00E1 s\u00EDla", "T\u0159en\u00ED o vzduch zcela vyva\u017Euje t\u00EDhu", "\u017D\u00E1dn\u00E1 s\u00EDla" }, 0,
                "Na padaj\u00EDc\u00ED k\u00E1men p\u016Fsob\u00ED t\u00EDhov\u00E1 s\u00EDla sm\u011Brem dol\u016F, proto pad\u00E1 se zrychlen\u00EDm g."),
        };
    }

    // ---- 2) Tlak a vztlak -----------------------------------------------

    public static LessonTopic Tlak()
    {
        return new LessonTopic(
            "Tlak a vztlak",
            "Tlak v pevn\u00FDch l\u00E1tk\u00E1ch, kapalin\u00E1ch a plynech, Archim\u00E9d\u016Fv z\u00E1kon",
            "Tip: tlak = s\u00EDla : plocha. Mal\u00E1 plocha znamen\u00E1 velk\u00FD tlak - proto je n\u016F\u017E ostr\u00FD a \u0161pi\u010Dat\u00FD.",
            new[]
            {
                "Co je tlak",
                "V\u00FDpo\u010Det tlaku",
                "Tlak v kapalin\u011B",
                "Hydrostatick\u00FD tlak",
                "Tlak vzduchu",
                "Vztlakov\u00E1 s\u00EDla",
                "Plov\u00E1n\u00ED a pot\u00E1p\u011Bn\u00ED",
            },
            new[]
            {
                "Tlak vznik\u00E1, kdy\u017E s\u00EDla p\u016Fsob\u00ED na n\u011Bjakou plochu. Zna\u010D\u00ED se p a m\u011B\u0159\u00ED v pascalech (Pa). 1 Pa = 1 N/m\u00B2.",
                "p = F : S. Stejn\u00E1 s\u00EDla na men\u0161\u00ED plochu ud\u011Bl\u00E1 v\u011Bt\u0161\u00ED tlak.",
                "V kapalin\u011B p\u016Fsob\u00ED tlak na v\u0161echny strany. S hloubkou roste, proto\u017Ee nad m\u00EDstem je v\u00EDc kapaliny.",
                "Hydrostatick\u00FD tlak p = h \u00B7 \u03C1 \u00B7 g. Z\u00E1vis\u00ED na hloubce h, hustot\u011B \u03C1 a gravitaci g.",
                "Vzduch kolem n\u00E1s tak\u00E9 tla\u010D\u00ED - atmosf\u00E9rick\u00FD tlak je asi 101 325 Pa. M\u011B\u0159\u00ED se barometrem.",
                "Archim\u00E9d\u016Fv z\u00E1kon: t\u011Bleso pono\u0159en\u00E9 v kapalin\u011B je nadleh\u010Dov\u00E1no silou rovnaj\u00EDc\u00ED se t\u00EDze kapaliny, kterou vytla\u010Dilo.",
                "T\u011Bleso plave, kdy\u017E je jeho hustota men\u0161\u00ED ne\u017E hustota kapaliny. Kdy\u017E je v\u011Bt\u0161\u00ED, t\u011Bleso se potop\u00ED.",
            },
            TlakBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] TlakBank()
    {
        return new QuizQuestion[]
        {
            A("Jak\u00FD je vzorec pro tlak?",
                new[] { "p = F : S", "p = S : F", "p = F \u00B7 S" }, 0,
                "Tlak je s\u00EDla d\u011Blen\u00E1 plochou: p = F : S."),
            A("S\u00EDla 200 N p\u016Fsob\u00ED na plochu 4 m\u00B2. Jak\u00FD je tlak?",
                new[] { "50 Pa", "800 Pa", "0,02 Pa" }, 0,
                "p = 200 : 4 = 50 Pa."),
            A("V jak\u00FDch jednotk\u00E1ch se m\u011B\u0159\u00ED tlak?",
                new[] { "Pascal (Pa)", "Newton (N)", "Joule (J)" }, 0,
                "Tlak m\u011B\u0159\u00EDme v pascalech, 1 Pa = 1 N/m\u00B2."),
            A("Pro\u010D je n\u016F\u017E nabrou\u0161en\u00FD?",
                new[] { "Mal\u00E1 plocha \u010Depele zp\u016Fsob\u00ED velk\u00FD tlak a snadno \u0159e\u017Ee", "Je t\u011B\u017E\u0161\u00ED", "Zv\u011Bt\u0161uje s\u00EDlu ruky" }, 0,
                "Stejn\u00E1 s\u00EDla na men\u0161\u00ED plo\u0161e d\u00E1v\u00E1 v\u011Bt\u0161\u00ED tlak, proto ostr\u00E1 \u010Depel pronikne snadn\u011Bji."),
            A("Jak se m\u011Bn\u00ED tlak v kapalin\u011B s hloubkou?",
                new[] { "S hloubkou roste", "S hloubkou kles\u00E1", "Je v\u0161ude stejn\u00FD" }, 0,
                "V\u00EDc kapaliny nad m\u00EDstem znamen\u00E1 v\u011Bt\u0161\u00ED tlak, proto s hloubkou roste."),
            A("Tlak p\u016Fsob\u00ED v kapalin\u011B jak\u00FDm sm\u011Brem?",
                new[] { "Na v\u0161echny strany", "Jen dol\u016F", "Jen nahoru" }, 0,
                "Tlak kapaliny p\u016Fsob\u00ED na v\u0161echny st\u011Bny n\u00E1doby - do stran, dol\u016F i nahoru."),
            A("\u010C\u00EDm se m\u011B\u0159\u00ED atmosf\u00E9rick\u00FD tlak?",
                new[] { "Barometrem", "Teplom\u011Brem", "Rychlom\u011Brem" }, 0,
                "Atmosf\u00E9rick\u00FD tlak m\u011B\u0159\u00ED barometr. Teplom\u011Br m\u011B\u0159\u00ED teplotu."),
            A("Na jak\u00E9m principu pracuj\u00ED hydraulick\u00E9 stroje?",
                new[] { "Na p\u0159enosu tlaku kapalinou", "Na magnetick\u00E9m poli", "Na vodivosti" }, 0,
                "Mal\u00E1 s\u00EDla na mal\u00FD p\u00EDst vytvo\u0159\u00ED tlak, kter\u00FD v\u011Bt\u0161\u00ED p\u00EDst p\u0159enese jako v\u011Bt\u0161\u00ED s\u00EDlu."),
            A("T\u011Bleso o objemu 0,001 m\u00B3 je pono\u0159en\u00E9 ve vod\u011B. Jak velk\u00E1 vztlakov\u00E1 s\u00EDla na n\u011Bj p\u016Fsob\u00ED?",
                new[] { "10 N", "1000 N", "0,001 N" }, 0,
                "Vztlak = hmotnost vytla\u010Den\u00E9 vody \u00B7 g = 1 kg \u00B7 10 N/kg = 10 N."),
            A("Kdy t\u011Bleso plave na vod\u011B?",
                new[] { "Kdy\u017E je jeho hustota men\u0161\u00ED ne\u017E hustota vody", "Kdy\u017E je t\u011B\u017E\u0161\u00ED ne\u017E voda", "V\u017Edy, kdy\u017E je pono\u0159en\u00E9" }, 0,
                "Plave, kdy\u017E je leh\u010D\u00ED ne\u017E stejn\u00FD objem vody, tedy kdy\u017E m\u00E1 men\u0161\u00ED hustotu."),
            A("Pro\u010D se lod\u011B udr\u017E\u00ED na vod\u011B, i kdy\u017E je z oceli?",
                new[] { "Jej\u00ED tvar vytla\u010D\u00ED hodn\u011B vody, vztlak je velk\u00FD", "Ocel je leh\u010D\u00ED ne\u017E voda", "Na lo\u010F nep\u016Fsob\u00ED t\u00EDha" }, 0,
                "Dut\u00E1 lo\u010F vytla\u010D\u00ED v\u011Bt\u0161\u00ED objem vody ne\u017E pln\u00FD kus oceli, vztlak p\u0159ekon\u00E1 t\u00EDhu."),
            A("Co se stane s tlakem, kdy\u017E zv\u011Bt\u0161\u00EDme plochu a s\u00EDla z\u016Fstane stejn\u00E1?",
                new[] { "Tlak klesne", "Tlak stoupne", "Tlak se nem\u011Bn\u00ED" }, 0,
                "p = F : S. V\u011Bt\u0161\u00ED jmenovatel znamen\u00E1 men\u0161\u00ED tlak."),
            A("Kter\u00FD povrch m\u00E1 v\u011Bt\u0161\u00ED tlak na podlahu - \u017Eidle na jedin\u00E9 noze nebo \u017Eidle na \u010Dty\u0159ech noh\u00E1ch?",
                new[] { "\u017Didle na jedin\u00E9 noze", "\u017Didle na \u010Dty\u0159ech noh\u00E1ch", "Tlak je stejn\u00FD" }, 0,
                "Stejn\u00E1 t\u00EDha na men\u0161\u00ED plochu (jedna noha) znamen\u00E1 v\u011Bt\u0161\u00ED tlak."),
            A("Co ur\u010Duje hydrostatick\u00FD tlak?",
                new[] { "Hloubka, hustota kapaliny a gravitace", "Jen barva kapaliny", "Jen tvar n\u00E1doby" }, 0,
                "p = h \u00B7 \u03C1 \u00B7 g. Tvar n\u00E1doby tlak neovliv\u0148uje."),
            A("Kdy se t\u011Bleso potop\u00ED na dno?",
                new[] { "Kdy\u017E je jeho hustota v\u011Bt\u0161\u00ED ne\u017E hustota kapaliny", "Kdy\u017E je leh\u010D\u00ED ne\u017E voda", "Kdy\u017E m\u00E1 tvar krychle" }, 0,
                "T\u011B\u017E\u0161\u00ED t\u011Bleso nen\u00ED nadleh\u010Deno dost na to, aby se udr\u017Eelo, a klesne ke dnu."),
            A("Kolik je 1 kPa v pascalech?",
                new[] { "1000 Pa", "0,001 Pa", "100 Pa" }, 0,
                "P\u0159edpona kilo znamen\u00E1 tis\u00EDc, tak\u017Ee 1 kPa = 1000 Pa."),
            A("Pro\u010D maj\u00ED horolezci pot\u00ED\u017Ee d\u00FDchat ve velk\u00E9 v\u00FD\u0161ce?",
                new[] { "Atmosf\u00E9rick\u00FD tlak je tam ni\u017E\u0161\u00ED a vzduch je \u0159\u00EDd\u010D\u00ED", "Je tam vy\u0161\u0161\u00ED teplota", "Gravitace je siln\u011Bj\u0161\u00ED" }, 0,
                "S v\u00FD\u0161kou kles\u00E1 atmosf\u00E9rick\u00FD tlak, ve vzduchu je m\u00E9n\u011B kysl\u00EDku na jeden n\u00E1dech."),
        };
    }

    // ---- 3) Prace a energie ---------------------------------------------

    public static LessonTopic Prace()
    {
        return new LessonTopic(
            "Pr\u00E1ce a energie",
            "Pr\u00E1ce, v\u00FDkon, pohybov\u00E1 a polo\u017Een\u00ED energie",
            "Tip: pr\u00E1ce = s\u00EDla \u00B7 dr\u00E1ha (kdy\u017E s\u00EDla p\u016Fsob\u00ED ve sm\u011Bru pohybu). Pr\u00E1ce se m\u011B\u0159\u00ED v joulech.",
            new[]
            {
                "Pr\u00E1ce",
                "V\u00FDpo\u010Det pr\u00E1ce",
                "V\u00FDkon",
                "Pohybov\u00E1 energie",
                "Polo\u017Een\u00ED energie",
                "P\u0159em\u011Bny energie",
                "Z\u00E1kon zachov\u00E1n\u00ED energie",
            },
            new[]
            {
                "Pr\u00E1ce se vykon\u00E1, kdy\u017E s\u00EDla p\u0159esune t\u011Bleso po n\u011Bjak\u00E9 dr\u00E1ze. Zna\u010D\u00ED se W a m\u011B\u0159\u00ED v joulech (J).",
                "W = F \u00B7 s. Kdy\u017E s\u00EDla p\u016Fsob\u00ED kolmo na pohyb, pr\u00E1ce se nevykon\u00E1v\u00E1.",
                "V\u00FDkon ud\u00E1v\u00E1, jak rychle se pr\u00E1ce vykon\u00E1: P = W : t. M\u011B\u0159\u00ED se ve wattech (W).",
                "Pohybov\u00E1 (kinetick\u00E1) energie z\u00E1vis\u00ED na hmotnosti a rychlosti t\u011Blesa: E = \u00BD \u00B7 m \u00B7 v\u00B2.",
                "Polo\u017Een\u00E1 (potenci\u00E1ln\u00ED) energie z\u00E1vis\u00ED na hmotnosti a v\u00FD\u0161ce: E = m \u00B7 g \u00B7 h.",
                "Energie se m\u011Bn\u00ED z jednoho druhu na druh\u00FD: t\u011Blo p\u0159i j\u00EDzd\u011B z kopce m\u011Bn\u00ED polo\u017Eenou energii na pohybovou.",
                "Energie nevznik\u00E1 ani nezanik\u00E1, jen se m\u011Bn\u00ED. Celkov\u00E1 energie soustavy z\u016Fst\u00E1v\u00E1 stejn\u00E1.",
            },
            PraceBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] PraceBank()
    {
        return new QuizQuestion[]
        {
            A("Jak se po\u010D\u00EDt\u00E1 mechanick\u00E1 pr\u00E1ce?",
                new[] { "W = F \u00B7 s", "W = F : s", "W = m \u00B7 a" }, 0,
                "Pr\u00E1ce = s\u00EDla kr\u00E1t dr\u00E1ha, po kter\u00E9 s\u00EDla p\u016Fsob\u00ED."),
            A("V jak\u00FDch jednotk\u00E1ch se m\u011B\u0159\u00ED pr\u00E1ce?",
                new[] { "Joule (J)", "Watt (W)", "Pascal (Pa)" }, 0,
                "Pr\u00E1ce se m\u011B\u0159\u00ED v joulech. Watt je jednotka v\u00FDkonu."),
            A("Jakou pr\u00E1ci vykon\u00E1 s\u00EDla 50 N, kdy\u017E posune t\u011Bleso o 4 m?",
                new[] { "200 J", "54 J", "12,5 J" }, 0,
                "W = F \u00B7 s = 50 \u00B7 4 = 200 J."),
            A("Jak\u00FD je vzorec pro v\u00FDkon?",
                new[] { "P = W : t", "P = W \u00B7 t", "P = F \u00B7 s" }, 0,
                "V\u00FDkon je pr\u00E1ce za jednotku \u010Dasu: P = W : t."),
            A("Pr\u00E1ce 600 J byla vykon\u00E1na za 3 s. Jak\u00FD je v\u00FDkon?",
                new[] { "200 W", "1800 W", "0,005 W" }, 0,
                "P = 600 : 3 = 200 W."),
            A("Jak se m\u011Bn\u00ED pohybov\u00E1 energie, kdy\u017E se rychlost t\u011Blesa zdvojn\u00E1sob\u00ED?",
                new[] { "Z\u010Dty\u0159n\u00E1sob\u00ED se", "Zdvojn\u00E1sob\u00ED se", "Z\u016Fstane stejn\u00E1" }, 0,
                "E = \u00BD \u00B7 m \u00B7 v\u00B2. Dvojn\u00E1sobn\u00E1 rychlost znamen\u00E1 2\u00B2 = 4kr\u00E1t v\u011Bt\u0161\u00ED energii."),
            A("Co je polo\u017Een\u00E1 (potenci\u00E1ln\u00ED) energie?",
                new[] { "Energie t\u011Blesa dan\u00E1 jeho v\u00FD\u0161kou", "Energie t\u011Blesa dan\u00E1 jeho rychlost\u00ED", "Energie t\u011Blesa dan\u00E1 jeho barvou" }, 0,
                "Polo\u017Een\u00E1 energie je energie polohy - \u010D\u00EDm v\u00FD\u0161 je t\u011Bleso, t\u00EDm v\u00EDc j\u00ED m\u00E1: E = m \u00B7 g \u00B7 h."),
            A("Jak se jmenuje jednotka v\u00FDkonu?",
                new[] { "Watt (W)", "Joule (J)", "Newton (N)" }, 0,
                "V\u00FDkon m\u011B\u0159\u00EDme ve wattech. Joule je pr\u00E1ce, Newton s\u00EDla."),
            A("T\u011Blo se kut\u00E1l\u00ED z kopce. Jak\u00E1 energie se m\u011Bn\u00ED na jakou?",
                new[] { "Polo\u017Een\u00E1 na pohybovou", "Pohybov\u00E1 na polo\u017Eenou", "Tepeln\u00E1 na elektrickou" }, 0,
                "Na vrcholu m\u00E1 t\u011Blo polo\u017Eenou energii, p\u0159i kles\u00E1n\u00ED se m\u011Bn\u00ED na pohybovou."),
            A("Co \u0159\u00EDk\u00E1 z\u00E1kon zachov\u00E1n\u00ED energie?",
                new[] { "Energie nevznik\u00E1 ani nezanik\u00E1, jen se m\u011Bn\u00ED", "Energie postupn\u011B miz\u00ED", "Energie se d\u00E1 vyrobit z ni\u010Deho" }, 0,
                "Celkov\u00E1 energie soustavy z\u016Fst\u00E1v\u00E1 stejn\u00E1, m\u011Bn\u00ED se jen jej\u00ED forma."),
            A("Kdy se pr\u00E1ce nevykon\u00E1, i kdy\u017E p\u016Fsob\u00ED s\u00EDla?",
                new[] { "Kdy\u017E se t\u011Bleso neposune", "Kdy\u017E je s\u00EDla velk\u00E1", "Kdy\u017E je dr\u00E1ha dlouh\u00E1" }, 0,
                "Bez posunu nen\u00ED dr\u00E1ha s = 0, a proto W = 0 - nap\u0159\u00EDklad kdy\u017E tla\u010D\u00ED\u0161 na ze\u010F."),
            A("T\u011Bleso o hmotnosti 2 kg zvedneme do v\u00FD\u0161ky 3 m (g = 10 N/kg). Kolik m\u00E1 polo\u017Een\u00E9 energie?",
                new[] { "60 J", "6 J", "20 J" }, 0,
                "E = m \u00B7 g \u00B7 h = 2 \u00B7 10 \u00B7 3 = 60 J."),
            A("Jak se m\u011Bn\u00ED v\u00FDkon, kdy\u017E stejnou pr\u00E1ci ud\u011Bl\u00E1me za polovi\u010Dn\u00ED \u010Das?",
                new[] { "Zdvojn\u00E1sob\u00ED se", "Klesne na polovinu", "Nezm\u011Bn\u00ED se" }, 0,
                "P = W : t. Men\u0161\u00ED \u010Das ve jmenovateli znamen\u00E1 v\u011Bt\u0161\u00ED v\u00FDkon."),
            A("Kter\u00E9 t\u011Bleso m\u00E1 v\u011Bt\u0161\u00ED pohybovou energii?",
                new[] { "T\u011Bleso s v\u011Bt\u0161\u00ED hmotnost\u00ED a stejnou rychlost\u00ED", "T\u011Bleso s men\u0161\u00ED hmotnost\u00ED", "Ob\u011B maj\u00ED stejn\u011B" }, 0,
                "E = \u00BD \u00B7 m \u00B7 v\u00B2 - p\u0159i stejn\u00E9 rychlosti m\u00E1 t\u011B\u017E\u0161\u00ED t\u011Bleso v\u011Bt\u0161\u00ED energii."),
            A("Pro\u010D se voda v \u017Eelezni\u010Dn\u00EDm kotli oh\u0159\u00EDv\u00E1 parou m\u00EDsto plamenem?",
                new[] { "P\u00E1ra m\u00E1 velkou tepelnou energii, kter\u00E1 se p\u0159ed\u00E1 vod\u011B", "P\u00E1ra m\u00E1 men\u0161\u00ED teplotu", "P\u00E1ra je leh\u010D\u00ED" }, 0,
                "P\u00E1ra nese mnoho tepeln\u00E9 energie, p\u0159i kondenzaci sv\u016Fj tepeln\u00FD obsah p\u0159ed\u00E1 vod\u011B."),
            A("Jak\u00E1 jednotka odpov\u00EDd\u00E1 1 W?",
                new[] { "1 J za 1 s", "1 J za 1 m", "1 N za 1 m" }, 0,
                "V\u00FDkon 1 W znamen\u00E1, \u017Ee za 1 sekundu se vykon\u00E1 pr\u00E1ce 1 J."),
            A("P\u0159i brzd\u011Bn\u00ED auta se pohybov\u00E1 energie m\u011Bn\u00ED hlavn\u011B na:",
                new[] { "Tepelnou energii", "Elektrickou energii", "S\u00EDlu" }, 0,
                "T\u0159en\u00ED brzd p\u0159em\u011Bn\u00ED pohybovou energii na teplo, proto se brzdy zah\u0159\u00EDvaj\u00ED."),
        };
    }

    // ---- 4) Elektrina ---------------------------------------------------

    public static LessonTopic Elektrina()
    {
        return new LessonTopic(
            "Elekt\u0159ina",
            "Elektrick\u00FD n\u00E1boj, proud, nap\u011Bt\u00ED a Ohm\u016Fv z\u00E1kon",
            "Tip: proud je tok n\u00E1boje vodi\u010Dem (A), nap\u011Bt\u00ED je rozd\u00EDl mezi dv\u011Bma m\u00EDsty (V). Ohm\u016Fv z\u00E1kon: I = U : R.",
            new[]
            {
                "Elektrick\u00FD n\u00E1boj",
                "Elektrick\u00FD proud",
                "Nap\u011Bt\u00ED",
                "Odpor",
                "Ohm\u016Fv z\u00E1kon",
                "S\u00E9riov\u00E9 a paraleln\u00ED zapojen\u00ED",
                "Elektrick\u00FD v\u00FDkon",
            },
            new[]
            {
                "N\u00E1boj je vlastnost \u010D\u00E1stic - elektrony jsou z\u00E1porn\u00E9, protony kladn\u00E9. Stejn\u00E9 n\u00E1boje se odpuzuj\u00ED, opa\u010Dn\u00E9 se p\u0159itahuj\u00ED.",
                "Elektrick\u00FD proud je uspo\u0159\u00E1dan\u00FD pohyb voln\u00FDch elektron\u016F ve vodi\u010Di. M\u011B\u0159\u00ED se v amp\u00E9rech (A) amp\u00E9rmetrem zapojen\u00FDm do obvodu.",
                "Nap\u011Bt\u00ED ud\u00E1v\u00E1 rozd\u00EDl mezi dv\u011Bma m\u00EDsty obvodu. M\u011B\u0159\u00ED se ve voltech (V) voltmetrem zapojen\u00FDm paraleln\u011B.",
                "Odpor br\u00E1n\u00ED toku proudu. Zna\u010D\u00ED se R a m\u011B\u0159\u00ED v ohmech (\u03A9). Z\u00E1vis\u00ED na materi\u00E1lu, d\u00E9lce a pr\u016F\u0159ezu vodi\u010De.",
                "Ohm\u016Fv z\u00E1kon: I = U : R. Proud je p\u0159\u00EDmo \u00FAm\u011Brn\u00FD nap\u011Bt\u00ED a nep\u0159\u00EDmo \u00FAm\u011Brn\u00FD odporu.",
                "V s\u00E9rii je proud ve v\u0161ech \u010D\u00E1stech stejn\u00FD a nap\u011Bt\u00ED se s\u010D\u00EDtaj\u00ED. Paraleln\u011B je nap\u011Bt\u00ED stejn\u00E9 a proudy se s\u010D\u00EDtaj\u00ED.",
                "Elektrick\u00FD v\u00FDkon P = U \u00B7 I. Spot\u0159eba energie se po\u010D\u00EDt\u00E1 v kilowatthodin\u00E1ch (kWh).",
            },
            ElektrinaBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] ElektrinaBank()
    {
        return new QuizQuestion[]
        {
            A("Jak\u00FD je Ohm\u016Fv z\u00E1kon?",
                new[] { "I = U : R", "I = U \u00B7 R", "I = R : U" }, 0,
                "Proud = nap\u011Bt\u00ED d\u011Blen\u00E9 odporem."),
            A("Jak\u00E1 \u010D\u00E1stice je nositelem z\u00E1porn\u00E9ho n\u00E1boje?",
                new[] { "Elektron", "Proton", "Neutron" }, 0,
                "Elektron m\u00E1 z\u00E1porn\u00FD n\u00E1boj, proton kladn\u00FD a neutron \u017E\u00E1dn\u00FD."),
            A("Jak se chovaj\u00ED dva kladn\u00E9 n\u00E1boje?",
                new[] { "Odpuzuj\u00ED se", "P\u0159itahuj\u00ED se", "Nereaguj\u00ED" }, 0,
                "Stejn\u00E9 n\u00E1boje se odpuzuj\u00ED, opa\u010Dn\u00E9 se p\u0159itahuj\u00ED."),
            A("Jak\u00E1 je jednotka elektrick\u00E9ho proudu?",
                new[] { "Amp\u00E9r (A)", "Volt (V)", "Ohm (\u03A9)" }, 0,
                "Proud m\u011B\u0159\u00EDme v amp\u00E9rech. Volt je nap\u011Bt\u00ED, ohm odpor."),
            A("Odpor vodi\u010De 10 \u03A9 a nap\u011Bt\u00ED 20 V. Jak velk\u00FD je proud?",
                new[] { "2 A", "200 A", "0,5 A" }, 0,
                "I = U : R = 20 : 10 = 2 A."),
            A("Jak se m\u011B\u0159\u00ED nap\u011Bt\u00ED?",
                new[] { "Voltmetrem zapojen\u00FDm paraleln\u011B", "Amp\u00E9rmetrem do obvodu", "Teplom\u011Brem" }, 0,
                "Voltmetr m\u011B\u0159\u00ED rozd\u00EDl nap\u011Bt\u00ED mezi dv\u011Bma m\u00EDsty, proto se zapojuje paraleln\u011B."),
            A("Jak se m\u011B\u0159\u00ED elektrick\u00FD proud?",
                new[] { "Amp\u00E9rmetrem zapojen\u00FDm do obvodu", "Voltmetrem paraleln\u011B", "Barometrem" }, 0,
                "Amp\u00E9rmetr se zapojuje do obvodu, aby proud proch\u00E1zel p\u0159\u00EDstrojem."),
            A("Co se d\u011Bje s proudem, kdy\u017E zv\u011Bt\u0161\u00EDme odpor a nap\u011Bt\u00ED z\u016Fstane stejn\u00E9?",
                new[] { "Proud klesne", "Proud stoupne", "Proud se nem\u011Bn\u00ED" }, 0,
                "I = U : R. V\u011Bt\u0161\u00ED odpor znamen\u00E1 men\u0161\u00ED proud."),
            A("Jak\u00FD je elektrick\u00FD v\u00FDkon p\u0159i nap\u011Bt\u00ED 12 V a proudu 0,5 A?",
                new[] { "6 W", "24 W", "12,5 W" }, 0,
                "P = U \u00B7 I = 12 \u00B7 0,5 = 6 W."),
            A("Co se d\u011Bje v s\u00E9riov\u00E9m zapojen\u00ED, kdy\u017E jedna \u017E\u00E1rovka p\u0159estane sv\u00EDtit?",
                new[] { "P\u0159estane sv\u00EDtit cel\u00E1 s\u00E9rie - obvod se p\u0159eru\u0161\u00ED", "Sv\u00EDt\u00ED ostatn\u00ED d\u00E1l", "Nic se nestane" }, 0,
                "V s\u00E9rii proch\u00E1z\u00ED proud v\u0161emi \u017E\u00E1rovkami postupn\u011B. P\u0159eru\u0161en\u00FD obvod zastav\u00ED v\u0161echny."),
            A("Pro\u010D se spot\u0159eba elekt\u0159iny m\u011B\u0159\u00ED v kilowatthodin\u00E1ch?",
                new[] { "Je to energie - v\u00FDkon kr\u00E1t \u010Das", "Je to proud \u00B7 odpor", "Je to nap\u011Bt\u00ED : \u010Das" }, 0,
                "1 kWh = p\u0159\u00EDkon 1 kW po dobu 1 h. Jde o jednotku energie."),
            A("Jak\u00FD materi\u00E1l je vodi\u010D?",
                new[] { "M\u011B\u010F", "Sklo", "Plast" }, 0,
                "M\u011B\u010F vede proud dob\u0159e. Sklo a plast jsou izolanty, proud nevedou."),
            A("Pro\u010D se v dom\u011B pou\u017E\u00EDvaj\u00ED paraleln\u00ED zapoj\u00E9 z\u00E1suvky?",
                new[] { "Ka\u017Ed\u00FD spot\u0159ebi\u010D m\u00E1 sv\u016Fj vlastn\u00ED okruh a m\u016F\u017Ee se vypnout samostatn\u011B", "Aby v\u0161echno sv\u00EDtilo najednou", "Proto\u017Ee paraleln\u011B te\u010De m\u00E9n\u011B proudu" }, 0,
                "Paraleln\u011B je nap\u011Bt\u00ED stejn\u00E9 pro v\u0161echny a ka\u017Ed\u00FD spot\u0159ebi\u010D pracuje neovlivn\u011Bn ostatn\u00EDmi."),
            A("Jak se m\u011Bn\u00ED proud ve vodi\u010Di, kdy\u017E se vodi\u010D prodlou\u017E\u00ED (stejn\u00E1 hustota a pr\u016F\u0159ez)?",
                new[] { "Proud klesne - odpor vzroste", "Proud stoupne", "Proud se nem\u011Bn\u00ED" }, 0,
                "Del\u0161\u00ED vodi\u010D m\u00E1 v\u011Bt\u0161\u00ED odpor, a proto j\u00EDm te\u010De men\u0161\u00ED proud."),
            A("Kolik n\u00E1boje p\u0159em\u011Bn\u00ED proud 2 A za 3 s?",
                new[] { "6 C", "1,5 C", "0,67 C" }, 0,
                "Q = I \u00B7 t = 2 \u00B7 3 = 6 coulomb\u016F."),
            A("Kter\u00E9 bezpe\u010Dnostn\u00ED pravidlo plat\u00ED p\u0159i pr\u00E1ci s elekt\u0159inou?",
                new[] { "Nikdy se nedot\u00FDkej hol\u00FDch vodi\u010D\u016F a p\u0159ed opravou vypni proud", "S nap\u011Bt\u00EDm se pracuje v\u017Edy mokr\u00FDma rukama", "P\u0159eru\u0161en\u00FD vodi\u010D se d\u00E1 zase jen omotat" }, 0,
                "Vypnut\u00FD proud a such\u00E9 ruce ch\u00E1n\u00ED \u00FAder. Po\u0161kozen\u00FD vodi\u010D nech opravit odborn\u00EDkovi."),
        };
    }

    // ---- 5) Elektricke obvody -------------------------------------------

    public static LessonTopic Obvody()
    {
        return new LessonTopic(
            "Elektrick\u00E9 obvody",
            "Zdroj, rezistory, spot\u0159ebi\u010D a pojistky v obvodu",
            "Tip: uzav\u0159en\u00FD obvod = zdroj, vodi\u010De, spot\u0159ebi\u010D a sp\u00EDna\u010D. Kdy\u017E obvod p\u0159eru\u0161\u00ED\u0161, proud nete\u010De.",
            new[]
            {
                "Uzav\u0159en\u00FD obvod",
                "Zdroj nap\u011Bt\u00ED",
                "Zapojen\u00ED do s\u00E9rie",
                "Paraleln\u00ED zapojen\u00ED",
                "Spojen\u00ED rezistor\u016F",
                "Pojistky a jisti\u010De",
                "Zkrat",
            },
            new[]
            {
                "Proud te\u010De jen uzav\u0159en\u00FDm obvodem od zdroje p\u0159es spot\u0159ebi\u010D zp\u011Bt ke zdroji.",
                "Zdroj (baterie, \u010Dl\u00E1nek) udr\u017Euje v obvodu nap\u011Bt\u00ED. M\u00E1 kladn\u00FD a z\u00E1porn\u00FD p\u00F3l.",
                "V s\u00E9rii jsou rezistory zapojeny za sebou. Celkov\u00FD odpor R = R1 + R2 + ... a proud je ve v\u0161ech stejn\u00FD.",
                "Paraleln\u011B jsou rezistory vedle sebe. Nap\u011Bt\u00ED je stejn\u00E9 a celkov\u00FD odpor je men\u0161\u00ED ne\u017E ka\u017Ed\u00FD jednotliv\u00FD.",
                "S\u00E9riov\u011B: R = R1 + R2. Paraleln\u011B: 1/R = 1/R1 + 1/R2. Nap\u0159\u00EDklad dva odpory 4 \u03A9 a 4 \u03A9 daj\u00ED paraleln\u011B 2 \u03A9.",
                "Jisti\u010D nebo pojistka ch\u00E1n\u00ED obvod p\u0159i p\u0159\u00EDli\u0161 velk\u00E9m proudu. Chr\u00E1n\u00ED vodi\u010De i spot\u0159ebi\u010De.",
                "Zkrat je spojen\u00ED obvodu bez spot\u0159ebi\u010De - proud je p\u0159\u00EDli\u0161 velk\u00FD a vede k p\u0159eh\u0159\u00E1t\u00ED.",
            },
            ObvodyBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] ObvodyBank()
    {
        return new QuizQuestion[]
        {
            A("Kdy te\u010De v obvodu proud?",
                new[] { "Jen kdy\u017E je obvod uzav\u0159en\u00FD", "V\u017Edy, i kdy\u017E je p\u0159eru\u0161en\u00FD", "Jen p\u0159i velk\u00E9m nap\u011Bt\u00ED" }, 0,
                "Proud pot\u0159ebuje uzav\u0159enou dr\u00E1hu od zdroje p\u0159es spot\u0159ebi\u010D zp\u011Bt."),
            A("Jak\u00FD je vztah celkov\u00E9ho odporu dvou s\u00E9riov\u011B zapojen\u00FDch rezistor\u016F 4 \u03A9 a 6 \u03A9?",
                new[] { "10 \u03A9", "2,4 \u03A9", "24 \u03A9" }, 0,
                "V s\u00E9rii se odpory s\u010D\u00EDtaj\u00ED: 4 + 6 = 10 \u03A9."),
            A("Jak\u00FD je celkov\u00FD odpor dvou paraleln\u011B zapojen\u00FDch rezistor\u016F 4 \u03A9 a 4 \u03A9?",
                new[] { "2 \u03A9", "8 \u03A9", "0,5 \u03A9" }, 0,
                "U stejn\u00FDch odpor\u016F paraleln\u011B je v\u00FDsledek polovina: 4 : 2 = 2 \u03A9."),
            A("Co ch\u00E1n\u00ED pojistka?",
                new[] { "Obvod p\u0159i p\u0159\u00EDli\u0161 velk\u00E9m proudu", "Nap\u011Bt\u00ED p\u0159i mal\u00E9m proudu", "Odpor p\u0159i nule volt\u016F" }, 0,
                "Pojistka se p\u0159eru\u0161\u00ED p\u0159i velk\u00E9m proudu, \u010D\u00EDm\u017E ochr\u00E1n\u00ED za\u0159\u00EDzen\u00ED."),
            A("Co je zkrat?",
                new[] { "Spojen\u00ED obvodu bez spot\u0159ebi\u010De, proto j\u00EDm te\u010De velk\u00FD proud", "Mal\u00FD proud v obvodu", "Dv\u011B baterie za sebou" }, 0,
                "V p\u0159\u00EDm\u00E9m spojen\u00ED nen\u00ED \u017E\u00E1dn\u00FD odpor, proud je nebezpe\u010Dn\u011B velk\u00FD."),
            A("Jak se z m\u011B\u0159\u00ED nap\u011Bt\u00ED zdroje?",
                new[] { "Voltmetrem paraleln\u011B ke zdroji", "Amp\u00E9rmetrem do obvodu", "Ohmmetrem do obvodu" }, 0,
                "Voltmetr m\u011B\u0159\u00ED rozd\u00EDl nap\u011Bt\u00ED, proto se p\u0159ipoj\u00ED paraleln\u011B."),
            A("V s\u00E9riov\u00E9m obvodu s rezistory R1 a R2 je proud:",
                new[] { "Stejn\u00FD ob\u011Bma rezistory", "V\u011Bt\u0161\u00ED v R1", "V\u011Bt\u0161\u00ED v R2" }, 0,
                "S\u00E9riov\u011B proch\u00E1z\u00ED stejn\u00FD proud v\u0161emi prvky, proto\u017Ee jsou na stejn\u00E9 dr\u00E1ze."),
            A("Kter\u00FD zdroj udr\u017Euje nap\u011Bt\u00ED v obvodu?",
                new[] { "Baterie", "Rezistor", "Pojistka" }, 0,
                "Baterie (nebo \u010Dl\u00E1nek) je zdroj nap\u011Bt\u00ED - rezistor odpor, pojistka ch\u00E1n\u00ED."),
            A("Na \u010Dem z\u00E1vis\u00ED odpor vodi\u010De?",
                new[] { "Na materi\u00E1lu, d\u00E9lce a pr\u016F\u0159ezu", "Jen na barv\u011B", "Na tvaru b\u011B\u015E\u00EDc\u00EDho proudu" }, 0,
                "Del\u0161\u00ED a ten\u010D\u00ED vodi\u010D m\u00E1 v\u011Bt\u0161\u00ED odpor. St\u0159\u00EDbro tak\u00E9 vede dob\u0159e."),
            A("Kdy\u017E jeden spot\u0159ebi\u010D v paraleln\u00EDm zapojen\u00ED p\u0159estane pracovat, ostatn\u00ED:",
                new[] { "D\u00E1l pracuj\u00ED", "P\u0159estanou pracovat v\u0161echny", "Zp\u016Fsob\u00ED zkrat" }, 0,
                "Paraleln\u00ED zapojen\u00ED m\u00E1 nez\u00E1visl\u00E9 v\u011Btve, p\u0159eru\u0161en\u00ED jedn\u00E9 ostatn\u00ED neovliv\u0148uje."),
            A("Jak\u00FD proud proch\u00E1z\u00ED obvodem s nap\u011Bt\u00EDm 6 V a odporem 3 \u03A9?",
                new[] { "2 A", "18 A", "0,5 A" }, 0,
                "I = U : R = 6 : 3 = 2 A."),
            A("Jak\u00FD je celkov\u00FD odpor s\u00E9riov\u00E9ho zapojen\u00ED R1 = 2 \u03A9, R2 = 3 \u03A9 a R3 = 5 \u03A9?",
                new[] { "10 \u03A9", "3,3 \u03A9", "30 \u03A9" }, 0,
                "2 + 3 + 5 = 10 \u03A9. V s\u00E9rii se odpory s\u010D\u00EDtaj\u00ED."),
            A("Kter\u00E9 spojen\u00ED m\u00E1 men\u0161\u00ED odpor - s\u00E9rie nebo paraleln\u00ED?",
                new[] { "Paraleln\u00ED", "S\u00E9rie", "Ob\u011B stejn\u011B" }, 0,
                "Paraleln\u00ED zapojen\u00ED je souvislej\u0161\u00ED dr\u00E1ha a odpor je men\u0161\u00ED ne\u017E nejmen\u0161\u00ED z rezistor\u016F."),
            A("Pro\u010D se v dom\u00E1cnosti nepou\u017E\u00EDv\u00E1 s\u00E9riov\u00E9 zapojen\u00ED sv\u011Bt\u011Bl\u016F v cel\u00E9m dom\u011B?",
                new[] { "Vypnut\u00ED jedin\u00E9 \u017E\u00E1rovky by zhaslo v\u0161echny", "S\u00E9rie spot\u0159ebov\u00E1v\u00E1 v\u00EDc proudu", "S\u00E9rie nefunguje s vyp\u00EDna\u010Dem" }, 0,
                "V s\u00E9rii je proud spole\u010Dn\u00FD - p\u0159eru\u0161en\u00ED jednoho obvodu zp\u016Fsob\u00ED zhasnut\u00ED ostatn\u00EDch."),
            A("Pro\u010D je nebezpe\u010Dn\u00E9 zapojit z\u00E1suvky do s\u00E9rie (nap\u0159. prodlu\u017Eovac\u00ED \u0159et\u011Bzy)?",
                new[] { "Nap\u011Bt\u00ED se d\u011Bl\u00ED a za\u0159\u00EDzen\u00ED mohou p\u0159estat pracovat", "Proud se v\u0161ude d\u011Bl\u00ED t\u0159emi", "Odpor klesne na nulu" }, 0,
                "V s\u00E9rii se nap\u011Bt\u00ED rozd\u011Bl\u00ED mezi za\u0159\u00EDzen\u00ED, proto\u017Ee ka\u017Ed\u00E9 pot\u0159ebuje sv\u016Fj d\u00EDl - v\u00FDsledkem m\u016F\u017Ee b\u00FDt nefunk\u010Dnost."),
            A("Jak\u00E1 je v\u00FDhoda paraleln\u00EDho zapojen\u00ED bateri\u00ED?",
                new[] { "Zvy\u0161uje kapacitu a vydr\u017E", "Zvy\u0161uje nap\u011Bt\u00ED", "Sn\u00ED\u017Euje nap\u011Bt\u00ED" }, 0,
                "Paraleln\u011B zapojen\u00E9 baterie maj\u00ED stejn\u00E9 nap\u011Bt\u00ED, ale v\u011Bt\u0161\u00ED kapacitu."),
            A("Co je Ohm\u016Fv z\u00E1kon pro celkov\u00FD obvod?",
                new[] { "I = U : R, kde R je celkov\u00FD odpor obvodu", "I = R : U", "I = U \u00B7 R" }, 0,
                "Stejn\u00FD z\u00E1kon plat\u00ED pro cel\u00FD obvod s celkov\u00FDm odporem R."),
        };
    }

    // ---- 6) Magnetismus -------------------------------------------------

    public static LessonTopic Magnetismus()
    {
        return new LessonTopic(
            "Magnetismus",
            "Magnety, magnetick\u00E9 pole, elektromagnety",
            "Tip: magnet m\u00E1 severn\u00ED a ji\u017En\u00ED p\u00F3l. Stejn\u00E9 p\u00F3ly se odpuzuj\u00ED, opa\u010Dn\u00E9 se p\u0159itahuj\u00ED.",
            new[]
            {
                "Magnetick\u00E9 p\u00F3ly",
                "Magnetick\u00E9 pole",
                "Magnetick\u00E9 materi\u00E1ly",
                "Kompass",
                "Elektromagnet",
                "Magnetick\u00E9 indukce",
                "Zemsk\u00E9 magnetick\u00E9 pole",
            },
            new[]
            {
                "Magnet m\u00E1 severn\u00ED (N) a ji\u017En\u00ED (S) p\u00F3l. Opa\u010Dn\u00E9 p\u00F3ly se p\u0159itahuj\u00ED, stejn\u00E9 se odpuzuj\u00ED.",
                "Kolem magnetu je magnetick\u00E9 pole - oblast, kde magnet p\u016Fsob\u00ED na jin\u00E9 magnety a \u017Eelezo. Zn\u00E1zor\u0148uj\u00ED ho silo\u010D\u00E1ry.",
                "Magnety p\u0159itahuj\u00ED \u017Eelezo, nikl a kobalt. M\u011B\u010F, hlin\u00EDk ani plast magnetick\u00E9 nejsou.",
                "Kompas je mal\u00FD magnet, kter\u00FD se ot\u00E1\u010D\u00ED podle zemsk\u00E9ho pole. Ukazuje sever.",
                "Elektromagnet je c\u00EDvka s proudem, kter\u00E1 vytv\u00E1\u0159\u00ED magnetick\u00E9 pole. Po vypnut\u00ED proudu magnetick\u00E9 pole zmiz\u00ED.",
                "Pohyb magnetu nebo zm\u011Bna proudu v c\u00EDvce vyvol\u00E1 nap\u011Bt\u00ED v jin\u00E9 c\u00EDvce - magnetick\u00E1 indukce.",
                "Zem\u011B je velk\u00FD magnet - kolem n\u00ED je magnetick\u00E9 pole. Kompas ukazuje k magnetick\u00E9mu severn\u00EDmu p\u00F3lu.",
            },
            MagnetismusBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] MagnetismusBank()
    {
        return new QuizQuestion[]
        {
            A("Jak se chovaj\u00ED dva severn\u00ED p\u00F3ly magnet\u016F?",
                new[] { "Odpuzuj\u00ED se", "P\u0159itahuj\u00ED se", "Nic ned\u011Blaj\u00ED" }, 0,
                "Stejn\u00E9 p\u00F3ly se odpuzuj\u00ED, severn\u00ED a ji\u017En\u00ED se p\u0159itahuj\u00ED."),
            A("Kter\u00FD materi\u00E1l magnet p\u0159itahuje?",
                new[] { "\u017Delezo", "Hlin\u00EDk", "Sklo" }, 0,
                "\u017Delezo (stejn\u011B nikl a kobalt) je magnetick\u00E9. Hlin\u00EDk a sklo ne."),
            A("Co je to magnetick\u00E9 pole?",
                new[] { "Oblast kolem magnetu, kde p\u016Fsob\u00ED magnetick\u00E1 s\u00EDla", "Teplo kolem magnetu", "Proud v \u017Eeleze" }, 0,
                "Magnetick\u00E9 pole p\u016Fsob\u00ED na magnety a magnetick\u00E9 materi\u00E1ly v jeho okol\u00ED."),
            A("Pro\u010D st\u0159elka kompasu ukazuje sever?",
                new[] { "Ot\u00E1\u010D\u00ED se podle zemsk\u00E9ho magnetick\u00E9ho pole", "Je p\u0159ichycena k zemi", "Je elektrick\u00E1" }, 0,
                "St\u0159elka je magnet, kter\u00FD se nato\u010D\u00ED podle magnetick\u00E9ho pole Zem\u011B."),
            A("Co se stane s elektromagnetem, kdy\u017E vypneme proud?",
                new[] { "Magnetick\u00E9 pole zmiz\u00ED", "Magnetick\u00E9 pole se zesiluje", "Zm\u011Bn\u00ED se znam\u00E9nko n\u00E1boje" }, 0,
                "Elektromagnet pot\u0159ebuje proud. Po jeho vypnut\u00ED magnetick\u00E1 s\u00EDla zmiz\u00ED."),
            A("Co ovliv\u0148uje s\u00EDlu elektromagnetu?",
                new[] { "Po\u010Det z\u00E1vit\u016F c\u00EDvky a velikost proudu", "Barva dr\u00E1tu", "Teplota vzduchu" }, 0,
                "V\u00EDc z\u00E1vit\u016F a v\u011Bt\u0161\u00ED proud zv\u011Bt\u0161\u00ED magnetickou s\u00EDlu elektromagnetu."),
            A("Kde se elektromagnety pou\u017E\u00EDvaj\u00ED?",
                new[] { "V motorech, zvonc\u00EDch a je\u0159\u00E1bech", "Jen v hra\u010Dk\u00E1ch", "V\u016Fbec nikde" }, 0,
                "Elektromagnety poh\u00E1n\u011Bj\u00ED motory, ovl\u00E1daj\u00ED zvonec a zvedaj\u00ED \u017Eelezn\u00FD \u0161rot."),
            A("Jak se \u0159\u00EDk\u00E1 magnetu p\u0159irozen\u011B se vyskytuj\u00EDc\u00EDmu v p\u0159\u00ED\u0159\u016Fd\u011B?",
                new[] { "Magnetovec", "Baterie", "Rezistor" }, 0,
                "Magnetovec je \u017Eelezn\u00E1 ruda, kter\u00E1 m\u016F\u017Ee b\u00FDt p\u0159irozen\u011B magnetick\u00E1."),
            A("Co zp\u016Fsob\u00ED pohyb magnetu v bl\u00EDzkosti c\u00EDvky?",
                new[] { "Indukuje v c\u00EDvce nap\u011Bt\u00ED", "Zm\u011Bn\u00ED se odpor c\u00EDvky", "Nic se nestane" }, 0,
                "Magnetick\u00E1 indukce - pohyb magnetu vytv\u00E1\u0159\u00ED v c\u00EDvce nap\u011Bt\u00ED. Toto vyu\u017E\u00EDvaj\u00ED gener\u00E1tory."),
            A("Jak\u00E1 je magnetick\u00E1 jednotka magnetick\u00E9 indukce?",
                new[] { "Tesla (T)", "Joule (J)", "N\u011Bco jin\u00E9ho" }, 0,
                "Magnetick\u00E1 indukce (hustota magnetick\u00E9ho toku) se m\u011B\u0159\u00ED v teslech."),
            A("Kdy\u017E rozst\u0159\u00EDhne\u0161 magnet na dv\u011B \u010D\u00E1sti, kter\u00E1 je pravda?",
                new[] { "Ka\u017Ed\u00E1 \u010D\u00E1st m\u00E1 sv\u016Fj severn\u00ED i ji\u017En\u00ED p\u00F3l", "Jedna \u010D\u00E1st m\u00E1 jen severn\u00ED p\u00F3l, druh\u00E1 jen ji\u017En\u00ED", "Magnet p\u0159estane p\u016Fsobit" }, 0,
                "Magnetick\u00E9 p\u00F3ly nelze odd\u011Blit. Ka\u017Ed\u00E1 \u010D\u00E1st m\u00E1 oba p\u00F3ly."),
            A("Jak\u00E1 \u017Eelezn\u00E1 sou\u010D\u00E1st n\u011B\u010Deho ukazuje magnetick\u00E9 pole?",
                new[] { "Silo\u010D\u00E1ry", "Teplom\u011Br", "M\u011B\u0159\u00EDtko" }, 0,
                "Silo\u010D\u00E1ry ukazuj\u00ED sm\u011Br a tvar magnetick\u00E9ho pole - od severn\u00EDho p\u00F3lu k ji\u017En\u00EDmu."),
            A("Pro\u010D se v n\u011Bkter\u00FDch \u017Eelezni\u010Dn\u00EDch brzd\u00E1ch pou\u017E\u00EDvaj\u00ED elektromagnety?",
                new[] { "Daj\u00ED se zapnout a vypnout proudem", "Jsou levn\u011Bj\u0161\u00ED", "Nepot\u0159ebuj\u00ED \u017E\u00E1dn\u00FD proud" }, 0,
                "Elektromagnetick\u00E1 brzda p\u0159itahuje \u017Eelezn\u00E9 koleje, kdy\u017E je proud zapnut\u00FD. D\u00E1 se plynule ovl\u00E1dat."),
        };
    }

    // ---- 7) Vlneni ------------------------------------------------------

    public static LessonTopic Vlneni()
    {
        return new LessonTopic(
            "Vln\u011Bn\u00ED a zvuk",
            "Vln\u011Bn\u00ED, vlnov\u00E1 d\u00E9lka, frekvence, zvuk",
            "Tip: frekvence ud\u00E1v\u00E1 po\u010Det kmit\u016F za sekundu (Hz). Vlnov\u00E1 d\u00E9lka je d\u00E1lka jedn\u00E9 vlny.",
            new[]
            {
                "Vln\u011Bn\u00ED",
                "Vlnov\u00E1 d\u00E9lka a frekvence",
                "Vzorec vln\u011Bn\u00ED",
                "Zvuk jako vln\u011Bn\u00ED",
                "V\u00FD\u0161ka a hlasitost zvuku",
                "\u0053\u00ED\u0159en\u00ED zvuku",
                "Odraz a lom",
            },
            new[]
            {
                "Vln\u011Bn\u00ED je \u0161\u00ED\u0159en\u00ED kmit\u016F prostorem. Nap\u0159\u00EDklad kmity struny se \u0161\u00ED\u0159\u00ED vzduchem jako zvuk.",
                "Frekvence f je po\u010Det kmit\u016F za sekundu, m\u011B\u0159\u00ED se v hertzech (Hz). Vlnov\u00E1 d\u00E9lka \u03BB je vzd\u00E1lenost dvou sousedn\u00EDch vrchol\u016F vlny.",
                "Plat\u00ED v = \u03BB \u00B7 f. Rychlost \u0161\u00ED\u0159en\u00ED vlny je vlnov\u00E1 d\u00E9lka kr\u00E1t frekvence.",
                "Zvuk je pod\u00E9ln\u00E9 vln\u011Bn\u00ED vzduchem (nebo jinou l\u00E1tkou). \u0160\u00ED\u0159\u00ED se asi 340 m/s. Ve vakuu se ne\u0161\u00ED\u0159\u00ED.",
                "V\u00FD\u0161ka zvuku z\u00E1vis\u00ED na frekvenci - v\u00EDc Hz = vy\u0161\u0161\u00ED t\u00F3n. Hlasitost z\u00E1vis\u00ED na amplitud\u011B vlny.",
                "Zvuk se \u0161\u00ED\u0159\u00ED ve vzduchu, kapalin\u00E1ch i pevn\u00FDch l\u00E1tk\u00E1ch. V pevn\u00FDch l\u00E1tk\u00E1ch se \u0161\u00ED\u0159\u00ED nejrychleji.",
                "Odraz vln\u011Bn\u00ED (echo) vznik\u00E1 na p\u0159ek\u00E1\u017Ece. Lom nastane p\u0159i p\u0159echodu vlny do jin\u00E9ho prost\u0159ed\u00ED, kde se m\u011Bn\u00ED rychlost.",
            },
            VlneniBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] VlneniBank()
    {
        return new QuizQuestion[]
        {
            A("Jak\u00E1 je jednotka frekvence?",
                new[] { "Hertz (Hz)", "Metr (m)", "Newton (N)" }, 0,
                "Frekvence se m\u011B\u0159\u00ED v hertzech, 1 Hz = 1 kmit za sekundu."),
            A("Jak\u00FD je vzorec pro rychlost vln\u011Bn\u00ED?",
                new[] { "v = \u03BB \u00B7 f", "v = \u03BB : f", "v = f : \u03BB" }, 0,
                "Rychlost vlny = vlnov\u00E1 d\u00E9lka kr\u00E1t frekvence."),
            A("Vlnov\u00E1 d\u00E9lka je 2 m a frekvence 50 Hz. Jak\u00E1 je rychlost?",
                new[] { "100 m/s", "25 m/s", "0,04 m/s" }, 0,
                "v = 2 \u00B7 50 = 100 m/s."),
            A("Jak rychle se zvuk \u0161\u00ED\u0159\u00ED ve vzduchu?",
                new[] { "Asi 340 m/s", "Asi 3400 m/s", "Asi 3 m/s" }, 0,
                "Zvuk ve vzduchu uraz\u00ED p\u0159ibli\u017En\u011B 340 m za sekundu."),
            A("Jak\u00FD druh vln\u011Bn\u00ED je zvuk?",
                new[] { "Pod\u00E9ln\u00E9 vln\u011Bn\u00ED", "Elektromagnetick\u00E9 vln\u011Bn\u00ED", "V\u016Fbec \u017E\u00E1dn\u00E9 vln\u011Bn\u00ED" }, 0,
                "Zvuk je mechanick\u00E9 pod\u00E9ln\u00E9 vln\u011Bn\u00ED - \u010D\u00E1stice kmitaj\u00ED ve sm\u011Bru \u0161\u00ED\u0159en\u00ED."),
            A("Na \u010Dem z\u00E1vis\u00ED v\u00FD\u0161ka zvuku?",
                new[] { "Na frekvenci", "Na barv\u011B p\u0159edm\u011Btu", "Na velikosti zdroje" }, 0,
                "V\u00EDc kmit\u016F za sekundu = vy\u0161\u0161\u00ED t\u00F3n. Frekvence ur\u010Duje v\u00FD\u0161ku."),
            A("Jak se zm\u011Bn\u00ED zvuk, kdy\u017E zv\u011Bt\u0161\u00EDme amplitudu vlny?",
                new[] { "Zvuk bude hlasit\u011Bj\u0161\u00ED", "Zvuk bude vy\u0161\u0161\u00ED", "Zvuk se zm\u011Bn\u00ED na sv\u011Btlo" }, 0,
                "V\u011Bt\u0161\u00ED amplituda znamen\u00E1 v\u011Bt\u0161\u00ED hlasitost, frekvence v\u00FD\u0161ku nezm\u011Bn\u00ED."),
            A("Kde se zvuk \u0161\u00ED\u0159\u00ED nejrychl\u011Bji?",
                new[] { "V pevn\u00FDch l\u00E1tk\u00E1ch", "Ve vzduchu", "Ve vakuu" }, 0,
                "V pevn\u00FDch l\u00E1tk\u00E1ch jsou \u010D\u00E1stice bl\u00EDzko sebe, tak\u017Ee se zvuk \u0161\u00ED\u0159\u00ED nejrychleji. Ve vakuu se ne\u0161\u00ED\u0159\u00ED."),
            A("Co je echo?",
                new[] { "Odraz zvuku od p\u0159ek\u00E1\u017Eky", "Lom sv\u011Btla", "Zm\u011Bna v\u00FD\u0161ky zvuku" }, 0,
                "Zvuk se odraz\u00ED od pevn\u00E9 p\u0159ek\u00E1\u017Eky a my ho sly\u0161\u00EDme se zpo\u017Ed\u011Bn\u00EDm."),
            A("Jak\u00E1 je rychlost sv\u011Btla ve vakuu?",
                new[] { "Asi 300 000 km/s", "Asi 340 m/s", "Asi 3000 km/s" }, 0,
                "Sv\u011Btlo je elektromagnetick\u00E9 vln\u011Bn\u00ED a \u0161\u00ED\u0159\u00ED se ve vakuu p\u0159ibli\u017En\u011B 300 000 km za sekundu."),
            A("Pro\u010D vid\u00EDme blesk d\u0159\u00EDv ne\u017E sly\u0161\u00EDme hrom?",
                new[] { "Sv\u011Btlo je mnohem rychlej\u0161\u00ED ne\u017E zvuk", "Zvuk je rychlej\u0161\u00ED", "Hrom se ozve pozd\u011Bji z jin\u00E9ho m\u00EDsta" }, 0,
                "Sv\u011Btlo doraz\u00ED t\u00E9m\u011B\u0159 hned, zvuk za n\u00EDm putuje pomaleji, proto ho usly\u0161\u00EDme pozd\u011Bji."),
            A("Kolik kmit\u016F za sekundu ud\u011Bl\u00E1 t\u00F3n o frekvenci 440 Hz?",
                new[] { "440", "220", "880" }, 0,
                "Frekvence 440 Hz znamen\u00E1 p\u0159esn\u011B 440 kmit\u016F za sekundu."),
            A("Co se stane se zvukem ve vakuu?",
                new[] { "Nen\u00ED sly\u0161et - nem\u00E1 se \u010D\u00EDm \u0161\u00ED\u0159it", "Je hlasit\u011Bj\u0161\u00ED", "Zm\u011Bn\u00ED barvu" }, 0,
                "Zvuk pot\u0159ebuje prost\u0159ed\u00ED s \u010D\u00E1sticemi. Ve vakuu nen\u00ED co kmitat, proto se ne\u0161\u00ED\u0159\u00ED."),
            A("Kter\u00FD t\u00F3n je vy\u0161\u0161\u00ED?",
                new[] { "T\u00F3n o frekvenci 800 Hz", "T\u00F3n o frekvenci 300 Hz", "Maj\u00ED stejn\u00E9 frekvence" }, 0,
                "Vy\u0161\u0161\u00ED frekvence znamen\u00E1 vy\u0161\u0161\u00ED t\u00F3n: 800 Hz je vy\u0161\u0161\u00ED ne\u017E 300 Hz."),
        };
    }

    // ---- 8) Optika ------------------------------------------------------

    public static LessonTopic Optika()
    {
        return new LessonTopic(
            "Sv\u011Btlo a optika",
            "\u0160\u00ED\u0159en\u00ED sv\u011Btla, zrcadla, \u010Do\u010Dky a lom",
            "Tip: sv\u011Btlo se \u0161\u00ED\u0159\u00ED rovn\u011B. Na zrcadle se odraz\u00ED, v \u010Do\u010Dce se l\u00E1me.",
            new[]
            {
                "Zdroj sv\u011Btla",
                "Rychlost sv\u011Btla",
                "\u0160\u00ED\u0159en\u00ED sv\u011Btla",
                "Odraz na zrcadle",
                "Lom sv\u011Btla",
                "\u010Co\u010Dky",
                "Oko a vid\u011Bn\u00ED",
            },
            new[]
            {
                "Zdroj sv\u011Btla vyza\u0159uje sv\u011Btlo s\u00E1m (Slunce, \u017E\u00E1rovka). Jin\u00E9 p\u0159edm\u011Bty sv\u011Btlo jen odr\u00E1\u017Eej\u00ED.",
                "Sv\u011Btlo ve vakuu let\u00ED p\u0159ibli\u017En\u011B 300 000 km/s. Ve skle nebo vod\u011B je pomalej\u0161\u00ED.",
                "Sv\u011Btlo se \u0161\u00ED\u0159\u00ED p\u0159\u00EDmo\u010Da\u0159e a v\u0161emi sm\u011Bry od zdroje. Proch\u00E1z\u00ED pr\u016Fhledn\u00FDmi l\u00E1tkami, nepr\u016Fhledn\u00E9 tvo\u0159\u00ED st\u00EDn.",
                "Z\u00E1kon odrazu: \u00FAhel dopadu se rovn\u00E1 \u00FAhlu odrazu. Na rovn\u00E9m zrcadle se sv\u011Btlo odraz\u00ED stejn\u011B.",
                "P\u0159i pr\u016Fchodu do jin\u00E9ho prost\u0159ed\u00ED se sv\u011Btlo lom\u00ED - m\u011Bn\u00ED sm\u011Br. P\u0159\u00EDklad: tu\u017Eka v \u010Daji vody vypad\u00E1 zlomen\u00E1.",
                "\u010Co\u010Dka je pr\u016Fhledn\u00E9 sklo s k\u0159iv\u00FDm povrchem. Spojn\u00E1 \u010Do\u010Dka sv\u011Btlo soust\u0159e\u010Fuje, rozptyln\u00E1 ho rozptyluje.",
                "V oko vstupuje sv\u011Btlo p\u0159es rohovku a \u010Do\u010Dku, na s\u00EDtnici (receptory) vznik\u00E1 obraz. Mozek ho p\u0159evr\u00E1t\u00ED.",
            },
            OptikaBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] OptikaBank()
    {
        return new QuizQuestion[]
        {
            A("Jak rychle se sv\u011Btlo \u0161\u00ED\u0159\u00ED ve vakuu?",
                new[] { "P\u0159ibli\u017En\u011B 300 000 km/s", "P\u0159ibli\u017En\u011B 340 m/s", "P\u0159ibli\u017En\u011B 30 km/s" }, 0,
                "Sv\u011Btlo ve vakuu let\u00ED p\u0159ibli\u017En\u011B 300 000 km za sekundu."),
            A("Kde se sv\u011Btlo \u0161\u00ED\u0159\u00ED nejrychleji?",
                new[] { "Ve vakuu", "Ve skle", "Ve vod\u011B" }, 0,
                "Ve vakuu je sv\u011Btlo nejrychlej\u0161\u00ED. Sklo a voda ho zpomaluj\u00ED."),
            A("Jak\u00FD z\u00E1kon plat\u00ED pro odraz sv\u011Btla na zrcadle?",
                new[] { "\u00DAhel dopadu se rovn\u00E1 \u00FAhlu odrazu", "\u00DAhel dopadu je v\u017Edy men\u0161\u00ED", "Sv\u011Btlo se nikdy neodraz\u00ED" }, 0,
                "Na rovn\u00E9m zrcadle se sv\u011Btlo odraz\u00ED stejn\u011B, jako dopadlo - oba \u00FAhly jsou stejn\u00E9."),
            A("Co zp\u016Fsob\u00ED lom sv\u011Btla?",
                new[] { "P\u0159echod do jin\u00E9ho prost\u0159ed\u00ED", "Teplo vzduchu", "Odraz od zrcadla" }, 0,
                "Kdy\u017E sv\u011Btlo p\u0159ejde ze vzduchu do vody, zm\u011Bn\u00ED sm\u011Br - to je lom."),
            A("Jak se chov\u00E1 spojn\u00E1 \u010Do\u010Dka?",
                new[] { "Soust\u0159e\u010Fuje sv\u011Btlo", "Rozptyluje sv\u011Btlo", "Nepropou\u0161t\u00ED sv\u011Btlo" }, 0,
                "Spojn\u00E1 \u010Do\u010Dka je na okraj\u00EDch ten\u010D\u00ED ne\u017E ve st\u0159edu a sb\u00EDh\u00E1 paprsky do ohniska."),
            A("Co je zdroj sv\u011Btla?",
                new[] { "T\u011Bleso, kter\u00E9 sv\u011Btlo samo vyza\u0159uje", "T\u011Bleso, kter\u00E9 sv\u011Btlo jen odr\u00E1\u017E\u00ED", "Zrcadlo" }, 0,
                "Zdroj sv\u011Btlo vyza\u0159uje (Slunce, \u017E\u00E1rovka). M\u011Bs\u00EDc sv\u011Btlo jen odr\u00E1\u017E\u00ED."),
            A("Co vznikne, kdy\u017E sv\u011Btlo proch\u00E1z\u00ED nepr\u016Fhledn\u00FDm p\u0159edm\u011Btem?",
                new[] { "St\u00EDn", "Ohnisko", "Odraz" }, 0,
                "Nepr\u016Fhledn\u00FD p\u0159edm\u011Bt zv\u011Bt\u0161uje st\u00EDn, proto\u017Ee sv\u011Btlo neproch\u00E1z\u00ED."),
            A("Jak se sv\u011Btlo \u0161\u00ED\u0159\u00ED?",
                new[] { "P\u0159\u00EDmo\u010Da\u0159e", "Po k\u0159ivk\u00E1ch", "Jen dol\u016F" }, 0,
                "Ve stejnorod\u00E9m prost\u0159ed\u00ED se sv\u011Btlo \u0161\u00ED\u0159\u00ED p\u0159\u00EDmo\u010Da\u0159e."),
            A("Jak se jmenuje \u010D\u00E1st oka, na kterou dopad\u00E1 obraz?",
                new[] { "S\u00EDtnice", "Rohovka", "Zornice" }, 0,
                "S\u00EDtnice je na zadn\u00ED st\u011Bn\u011B oka a obsahuje receptory pro sv\u011Btlo."),
            A("Jak\u00E1 \u010Do\u010Dka je vhodn\u00E1 pro kr\u00E1tkozrak\u00E9ho \u010Dlov\u011Bka?",
                new[] { "Rozptyln\u00E1", "Spojn\u00E1", "Pl\u00E1nov\u00E1" }, 0,
                "Kr\u00E1tkozrak\u00FD vid\u00ED bl\u00EDzk\u00E9 p\u0159edm\u011Bty jasn\u011B, pot\u0159ebuje rozptyln\u00ED \u010Do\u010Dku, kter\u00E1 paprsky rozptyluje."),
            A("Pro\u010D vypad\u00E1 tu\u017Eka pono\u0159en\u00E1 do vody zlomen\u00E1?",
                new[] { "Proto\u017Ee se sv\u011Btlo v \u010Daji vody lom\u00ED", "Proto\u017Ee je voda t\u011B\u017E\u0161\u00ED", "Proto\u017Ee se tu\u017Eka ohne" }, 0,
                "Sv\u011Btlo se na rozhran\u00ED vody a vzduchu lom\u00ED, proto oko vid\u00ED tu\u017Eku posunutou."),
            A("Jak se li\u0161\u00ED pr\u016Fhledn\u00E9 a nepr\u016Fhledn\u00E9 l\u00E1tky?",
                new[] { "Pr\u016Fhledn\u00E9 sv\u011Btlo propou\u0161t\u011Bj\u00ED, nepr\u016Fhledn\u00E9 ne", "Nepr\u016Fhledn\u00E9 l\u00E1tky sv\u011Btlo zrychluj\u00ED", "Li\u0161\u00ED se jen barvou" }, 0,
                "Sklo je pr\u016Fhledn\u00E9, d\u0159evo nepr\u016Fhledn\u00E9. Nepr\u016Fhledn\u00E1 l\u00E1tka tvo\u0159\u00ED st\u00EDn."),
            A("Co je ohnisko \u010Do\u010Dky?",
                new[] { "M\u00EDsto, kam se sb\u00EDhaj\u00ED rovnob\u011B\u017En\u00E9 paprsky", "St\u0159ed \u010Do\u010Dky", "M\u00EDsto, kde \u010Do\u010Dka za\u010D\u00EDn\u00E1" }, 0,
                "Rovnob\u011B\u017En\u00E9 paprsky se za spojnou \u010Do\u010Dkou sb\u00EDhaj\u00ED do ohniska."),
            A("K\u00E1men hozen\u00FD do vody vytvo\u0159\u00ED vlny. Jak se to li\u0161\u00ED od vln\u011Bn\u00ED sv\u011Btla?",
                new[] { "Vodn\u00ED vlny se \u0161\u00ED\u0159\u00ED vodou, sv\u011Btlo nepot\u0159ebuje prost\u0159ed\u00ED", "Vodn\u00ED vlny jsou stejn\u011B rychl\u00E9", "Vodn\u00ED vlny se ne\u0161\u00ED\u0159\u00ED" }, 0,
                "Sv\u011Btlo je elektromagnetick\u00E9 vln\u011Bn\u00ED a \u0161\u00ED\u0159\u00ED se i vakuem. Vodn\u00ED vlny pot\u0159ebuj\u00ED vodu."),
        };
    }

    // ---- 9) Astronomie --------------------------------------------------

    public static LessonTopic Astronomie()
    {
        return new LessonTopic(
            "Astronomie",
            "Slune\u010Dn\u00ED soustava, hv\u011Bzdy, M\u011Bs\u00EDc a ro\u010Dn\u00ED obdob\u00ED",
            "Tip: Zem\u011B ob\u00EDh\u00E1 Slunce asi za 365 dn\u00ED, M\u011Bs\u00EDc ob\u00EDh\u00E1 Zemi asi za 29 dn\u00ED. Ro\u010Dn\u00ED obdob\u00ED zp\u016Fsobuje sklon zemsk\u00E9 osy.",
            new[]
            {
                "Slune\u010Dn\u00ED soustava",
                "Planety",
                "Slunce",
                "M\u011Bs\u00EDc",
                "F\u00E1ze M\u011Bs\u00EDce",
                "Ro\u010Dn\u00ED obdob\u00ED",
                "Hv\u011Bzdy a souhv\u011Bzd\u00ED",
            },
            new[]
            {
                "Slune\u010Dn\u00ED soustava je Slunce a t\u011Blesa, kter\u00E1 kolem n\u011Bj ob\u00EDhaj\u00ED - osm planet, trpasli\u010D\u00ED planety, m\u011Bs\u00EDce a asteroidy.",
                "Po\u0159ad\u00ED planet od Slunce: Merkur, Venu\u0161e, Zem\u011B, Mars, Jupiter, Saturn, Uran, Neptun.",
                "Slunce je hv\u011Bzda - koule plynu, kter\u00E1 vyza\u0159uje sv\u011Btlo a teplo. Je zdrojem energie pro \u017Eivot na Zemi.",
                "M\u011Bs\u00EDc je p\u0159irozen\u00FD satelit Zem\u011B. Nevyza\u0159uje sv\u011Btlo, vid\u00EDme odr\u00E1\u017Een\u00E9 sv\u011Btlo Slunce.",
                "F\u00E1ze M\u011Bs\u00EDce vznikaj\u00ED podle toho, jak je osv\u011Btlena \u010D\u00E1st M\u011Bs\u00EDce viditeln\u00E1 ze Zem\u011B: nov, \u010Dtvr\u0165, \u00FApln\u011Bk.",
                "Ro\u010Dn\u00ED obdob\u00ED vznikaj\u00ED sklonem zemsk\u00E9 osy, ne vzd\u00E1lenost\u00ED od Slunce. V l\u00E9t\u011B je severn\u00ED polokoule p\u0159iklon\u011Bn\u00E1 ke Slunci.",
                "Hv\u011Bzdy jsou vzd\u00E1len\u00E1 t\u011Blesa, kter\u00E1 vlastn\u00EDm sv\u011Btlem z\u00E1\u0159\u00ED. Souhv\u011Bzd\u00ED jsou obrazy hv\u011Bzd na obloze (Velk\u00E1 medv\u011Bdice).",
            },
            AstronomieBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] AstronomieBank()
    {
        return new QuizQuestion[]
        {
            A("Kolik planet m\u00E1 Slune\u010Dn\u00ED soustava?",
                new[] { "Osm", "P\u011Bt", "Dvan\u00E1ct" }, 0,
                "Osm planet: Merkur, Venu\u0161e, Zem\u011B, Mars, Jupiter, Saturn, Uran, Neptun."),
            A("Kter\u00E1 planeta je nejbl\u00ED\u017Ee Slunci?",
                new[] { "Merkur", "Zem\u011B", "Venu\u0161e" }, 0,
                "Merkur ob\u00EDh\u00E1 Slunce nejbl\u00ED\u017E, hned za n\u00EDm je Venu\u0161e."),
            A("Jak dlouho ob\u00EDh\u00E1 Zem\u011B Slunce?",
                new[] { "Asi 365 dn\u00ED", "Asi 29 dn\u00ED", "Asi 24 hodin" }, 0,
                "Jeden ob\u011Bh Zem\u011B kolem Slunce trv\u00E1 asi 365 dn\u016F - jeden rok."),
            A("Co je Slunce?",
                new[] { "Hv\u011Bzda", "Planeta", "M\u011Bs\u00EDc" }, 0,
                "Slunce je hv\u011Bzda - samo vyza\u0159uje sv\u011Btlo a teplo. Planety sv\u011Btlo jen odr\u00E1\u017Eej\u00ED."),
            A("Pro\u010D M\u011Bs\u00EDc vid\u00EDme sv\u00EDtit?",
                new[] { "Odr\u00E1\u017E\u00ED sv\u011Btlo Slunce", "S\u00E1m vyza\u0159uje sv\u011Btlo", "Sv\u00EDt\u00ED d\u00EDky Zemi" }, 0,
                "M\u011Bs\u00EDc nen\u00ED zdroj sv\u011Btla. Vid\u00EDme tu \u010D\u00E1st, kter\u00E1 odr\u00E1\u017E\u00ED sv\u011Btlo Slunce."),
            A("Kolik f\u00E1z\u00ED m\u00E1 M\u011Bs\u00EDc z\u00E1kladn\u011B?",
                new[] { "Nov, \u010Dtvr\u0165 a \u00FApln\u011Bk", "Jen \u00FApln\u011Bk", "P\u011Bt f\u00E1z\u00ED" }, 0,
                "Z\u00E1kladn\u00ED f\u00E1ze: nov (neviditeln\u00FD), \u010Dtvr\u0165 (p\u016Flkruh) a \u00FApln\u011Bk (cel\u00FD kruh)."),
            A("Jak\u00FD m\u011Bs\u00EDc je nejv\u011Bt\u0161\u00ED planeta?",
                new[] { "Jupiter", "Mars", "Saturn" }, 0,
                "Jupiter je nejv\u011Bt\u0161\u00ED planeta Slune\u010Dn\u00ED soustavy."),
            A("Co zp\u016Fsobuje ro\u010Dn\u00ED obdob\u00ED?",
                new[] { "Sklon zemsk\u00E9 osy", "Vzd\u00E1lenost Zem\u011B od Slunce", "Ot\u00E1\u010Den\u00ED M\u011Bs\u00EDce" }, 0,
                "Ro\u010Dn\u00ED obdob\u00ED vznikaj\u00ED sklonem zemsk\u00E9 osy v\u016F\u010Di rovin\u011B ob\u011Bhu, ne vzd\u00E1lenost\u00ED od Slunce."),
            A("Jak\u00E1 je nejv\u011Bt\u0161\u00ED planeta Slune\u010Dn\u00ED soustavy s prstencem?",
                new[] { "Saturn", "Venu\u0161e", "Mars" }, 0,
                "Saturn je zn\u00E1m\u00FD sv\u00FDmi prstenci z ledu a kamene."),
            A("Co je M\u011Bs\u00EDc?",
                new[] { "P\u0159irozen\u00FD satelit Zem\u011B", "Planeta", "Hv\u011Bzda" }, 0,
                "M\u011Bs\u00EDc je p\u0159irozen\u00FD satelit - ob\u00EDh\u00E1 Zemi."),
            A("Kter\u00E1 planeta je \u010Derven\u00E1 a naz\u00FDvan\u00E1 rudou planetou?",
                new[] { "Mars", "Venu\u0161e", "Uran" }, 0,
                "Mars m\u00E1 \u010Dervenou barvu d\u00EDky oxid\u016Fm \u017Eeleza v zemin\u011B."),
            A("Jak se jmenuje \u00FAtvar, kter\u00FD tvo\u0159\u00ED mnoho hv\u011Bzd na obloze?",
                new[] { "Souhv\u011Bzd\u00ED", "Galaxie", "Planeta" }, 0,
                "Souhv\u011Bzd\u00ED je skupina hv\u011Bzd, kter\u00E1 tvo\u0159\u00ED obraz na obloze - nap\u0159\u00EDklad Velk\u00E1 medv\u011Bdice."),
            A("Jak dlouho trv\u00E1 ob\u011Bh M\u011Bs\u00EDce kolem Zem\u011B?",
                new[] { "Asi 29 dn\u00ED", "Asi 365 dn\u00ED", "Asi 1 den" }, 0,
                "M\u011Bs\u00EDc ob\u011Bhne Zemi p\u0159ibli\u017En\u011B za 29 dn\u016F."),
            A("Co je Slunce pro Zemi?",
                new[] { "Zdroj sv\u011Btla a tepla", "M\u011Bs\u00EDc", "Planeta" }, 0,
                "Slunce je hlavn\u00EDm zdrojem sv\u011Btla a tepla pro \u017Eivot na Zemi."),
            A("Kolik m\u011Bs\u00EDc\u016F m\u00E1 M\u011Bs\u00EDc, tedy m\u011Bs\u00ED\u010Dn\u00ED?",
                new[] { "\u017D\u00E1dn\u00FD - M\u011Bs\u00EDc je satelit", "Osm", "Dva" }, 0,
                "M\u011Bs\u00EDc nem\u00E1 m\u011Bs\u00EDce. Ob\u00EDh\u00E1 kolem Zem\u011B."),
            A("Kter\u00E1 planeta je nejvzd\u00E1len\u011Bj\u0161\u00ED od Slunce?",
                new[] { "Neptun", "Mars", "Jupiter" }, 0,
                "Neptun je osm\u00E1 a nejvzd\u00E1len\u011Bj\u0161\u00ED planeta Slune\u010Dn\u00ED soustavy."),
            A("Co je to nov M\u011Bs\u00EDce?",
                new[] { "F\u00E1ze, kdy M\u011Bs\u00EDc nen\u00ED vid\u011Bt z osv\u011Btlen\u00E9 strany Zem\u011B", "Kdy\u017E M\u011Bs\u00EDc sv\u00EDt\u00ED nejv\u00EDc", "Kdy\u017E M\u011Bs\u00EDc zmiz\u00ED nav\u017Edy" }, 0,
                "P\u0159i novu je M\u011Bs\u00EDc mezi Zem\u00ED a Sluncem, osv\u011Btlen\u00E1 \u010D\u00E1st je odvr\u00E1cena od Zem\u011B, proto ho nevid\u00EDme."),
        };
    }
}
