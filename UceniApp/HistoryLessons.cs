using System;
using System.Drawing;

/// <summary>
/// Ucebni obsah dejepisu: pra vek, starovek, stredovek, novovek, svetove valky,
/// studena valka, ceske dejjiny 20. stoleti a kultura. Kazdy okruh ma karticky
/// s vykladem, tip a banku otazek s vysvetlenim.
/// </summary>
public static class HistoryLessons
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

    // ---- 1) Pravek -----------------------------------------------------

    public static LessonTopic Pravek()
    {
        return new LessonTopic(
            "Prav\u011Bk",
            "Nejstar\u0161\u00ED d\u011Bjiny \u2013 lovci, prvn\u00ED zem\u011Bd\u011Blci a doba kov\u016F",
            "Tip: prav\u011Bk d\u011Bl\u00EDme podle materi\u00E1lu na dobu kamennou, bronzovou a \u017Eeleznou.",
            new[]
            {
                "Co je prav\u011Bk",
                "Doba kamenn\u00E1",
                "Neolitick\u00E1 revoluce",
                "Doba bronzov\u00E1",
                "Doba \u017Eelezn\u00E1",
                "Archeologie",
            },
            new[]
            {
                "Prav\u011Bk je nejd\u00E9l\u0161\u00ED obdob\u00ED lidsk\u00FDch d\u011Bjin. Kon\u010D\u00ED tehdy, kdy\u017E lid\u00E9 za\u010Dnou ps\u00E1t \u2013 asi 3000 let p\u0159. n. l.",
                "Lid\u00E9 v\u00E1l\u00E1\u017E\u00EDli k\u00E1men, \u017Eivili se lovem a sb\u011Brem a p\u0159esouv\u00E1vali se za potravou. \u017Divot v jeskyn\u00EDch a jednoduch\u00E9 jazyky.",
                "Asi 10 000 let p\u0159. n. l. lid\u00E9 za\u010Dali p\u011Bstovat rostliny a chovat zv\u00ED\u0159ata. Usadili se ve vesnic\u00EDch, vzniklo zem\u011Bd\u011Blstv\u00ED a hrn\u010D\u00ED\u0159stv\u00ED.",
                "Bronz je slitina m\u011Bdi a c\u00EDnu. Rozvinula se v\u00FDroba zbran\u00ED a \u0161perk\u016F, obchod na velk\u00E9 vzd\u00E1lenosti a vznikaly prvn\u00ED \u00FAtvary opevn\u011Bn\u00FDch s\u00EDdel.",
                "\u017Delezo bylo tvrd\u0161\u00ED a dostupn\u011Bj\u0161\u00ED ne\u017E bronz. V Evrop\u011B vznikly kmeny Kelt\u016F, Germ\u00E1n\u016F a Slovan\u016F.",
                "Archeologie zkoum\u00E1 vykop\u00E1vky \u2013 hroby, s\u00EDdli\u0161t\u011B a n\u00E1stroje. D\u011Bjiny do vzniku p\u00EDsma pozn\u00E1v\u00E1me pr\u00E1v\u011B d\u00EDky n\u00ED.",
            },
            PravekBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] PravekBank()
    {
        return new QuizQuestion[]
        {
            A("\u010C\u00EDm kon\u010D\u00ED prav\u011Bk a za\u010D\u00EDn\u00E1 starov\u011Bk?",
                new[] { "Vznikem p\u00EDsma", "Objevem oh\u0148e", "Vznikem \u017Eeleza" }, 0,
                "D\u011Bjiny d\u011Bl\u00EDme podle vzniku p\u00EDsma \u2013 od t\u00E9to chv\u00EDle m\u00E1me p\u00EDsemn\u00E9 pam\u00E1tky."),
            A("Jak se \u017Eivili lid\u00E9 v dobe kamenn\u00E9?",
                new[] { "Lovem a sb\u011Brem", "Zem\u011Bd\u011Blstv\u00EDm", "Obchodem s bronzem" }, 0,
                "Lovci a sb\u011Bra\u010Di chodili za potravou. Zem\u011Bd\u011Blstv\u00ED p\u0159i\u0161lo a\u017E pozd\u011Bji."),
            A("Co je tzv. neolitick\u00E1 revoluce?",
                new[] { "P\u0159echod od lovu k zem\u011Bd\u011Blstv\u00ED a trval\u00E9mu usazen\u00ED", "Vyn\u00E1lez kola", "Objev p\u00EDsma" }, 0,
                "Asi 10 000 let p\u0159. n. l. lid\u00E9 za\u010Dali p\u011Bstovat rostliny a usadili se \u2013 to je neolitick\u00E1 revoluce."),
            A("Z jak\u00FDch kov\u016F se vyr\u00E1b\u00ED bronz?",
                new[] { "Z m\u011Bdi a c\u00EDnu", "Z \u017Eeleza a uhl\u00EDku", "Ze zlata a st\u0159\u00EDbra" }, 0,
                "Bronz je slitina m\u011Bdi a c\u00EDnu \u2013 proto doba bronzov\u00E1."),
            A("Kter\u00E1 doba p\u0159i\u0161la po dob\u011B bronzov\u00E9?",
                new[] { "Doba \u017Eelezn\u00E1", "Doba kamenn\u00E1", "Doba m\u011Bd\u011Bn\u00E1" }, 0,
                "Po dob\u011B bronzov\u00E9 n\u00E1sleduje doba \u017Eelezn\u00E1 \u2013 \u017Eelezo bylo tvrd\u0161\u00ED a dostupn\u011Bj\u0161\u00ED."),
            A("Co zkoum\u00E1 archeologie?",
                new[] { "Vykop\u00E1vky, n\u00E1stroje a star\u00E9 osady", "P\u00EDsemn\u00E9 z\u00E1znamy", "Jazyky sv\u011Bta" }, 0,
                "Archeologov\u00E9 zkoumaj\u00ED stopy po lidech \u2013 hroby, s\u00EDdli\u0161t\u011B a p\u0159edm\u011Bty."),
            A("Kter\u00E9 n\u00E1stroje m\u011Bli lid\u00E9 v dobe kamenn\u00E9?",
                new[] { "Kamenn\u00E9 n\u00E1stroje a zbran\u011B", "Ocelov\u00E9 me\u010De", "Bronzov\u00E9 \u0161perky" }, 0,
                "Kamenn\u00E1 doba je pojmenovan\u00E1 podle kamen\u016F \u2013 lid\u00E9 je opracov\u00E1vali na n\u00E1stroje."),
            A("Pro\u010D v\u00E1l\u00E1\u017Em\u00EDme prav\u011Bk do dob podle kov\u016F?",
                new[] { "Podle materi\u00E1lu, z kter\u00E9ho se vyrabely n\u00E1stroje", "Podle barev n\u00E1dob\u00ED", "Podle po\u010Das\u00ED" }, 0,
                "Zm\u011Bna materi\u00E1lu zm\u011Bnila \u017Eivot lid\u00ED, proto d\u011Bl\u00EDme prav\u011Bk na dobu kamennou, bronzovou a \u017Eeleznou."),
            A("Jak\u00FD byl objev nejd\u016Fle\u017Eit\u011Bj\u0161\u00ED pro lidstvo v dobe kamenn\u00E9?",
                new[] { "Ohe\u0148", "P\u00EDsmo", "Kolo" }, 0,
                "Objev ohn\u011B umo\u017Enil va\u0159en\u00ED, teplo a ochranu p\u0159ed zv\u00ED\u0159aty."),
            A("Kdo \u017Eil v Evrop\u011B v dobe \u017Eelezn\u00E9?",
                new[] { "Keltov\u00E9, Germ\u00E1ni a Slovane", "Egyp\u0165an\u00E9", "\u0158\u00EDman\u00E9" }, 0,
                "V Evrop\u011B se objevily kmeny Kelt\u016F, Germ\u00E1n\u016F a Slovan\u016F \u2013 jejich p\u0159edci ob\u00FDvali na\u0161e \u00FAzem\u00ED."),
            A("Kde \u017Eili lid\u00E9 v dobe kamenn\u00E9 nej\u010Dast\u011Bji?",
                new[] { "V jeskyn\u00EDch a jednoduch\u00FDch p\u0159\u00EDst\u0159e\u0161\u00EDch", "Ve m\u011Bstech", "Na lod\u00EDch" }, 0,
                "Usazen\u00E9 domy p\u0159i\u0161ly a\u017E s neolitickou revoluc\u00ED, do t\u00E9 doby se lid\u00E9 schov\u00E1vali v jeskyn\u00EDch."),
            A("Co to znamen\u00E1, \u017Ee byli prav\u011Bk\u00FD lid\u00E9 ko\u010Dovn\u00EDci?",
                new[] { "\u010Casto m\u011Bnili m\u00EDsto pobytu", "Stav\u011Bli hrady", "Znali p\u00EDsmo" }, 0,
                "Ko\u010Dovn\u00EDci se p\u0159esouv\u00E1vali za potravou \u2013 lovem a sb\u011Brem."),
            A("Kdy asi vzniklo zem\u011Bd\u011Blstv\u00ED?",
                new[] { "Asi 10 000 let p\u0159. n. l.", "Asi 1000 let p\u0159. n. l.", "Ve st\u0159edov\u011Bku" }, 0,
                "Neolitick\u00E1 revoluce prob\u011Bhla asi 10 000 let p\u0159. n. l."),
        };
    }

    // ---- 2) Starovek ---------------------------------------------------

    public static LessonTopic Starovek()
    {
        return new LessonTopic(
            "Starov\u011Bk",
            "Egypt, \u0159ecko a \u0159\u00EDm \u2013 prvn\u00ED velk\u00E9 civilizace",
            "Tip: starov\u011Bk u\u017E m\u00E1 p\u00EDsemn\u00E9 pam\u00E1tky \u2013 pyramidy, eposy, z\u00E1kony a prvn\u00ED olympijsk\u00E9 hry.",
            new[]
            {
                "Mezopot\u00E1mie",
                "Starov\u011Bk\u00FD Egypt",
                "Starov\u011Bk\u00E9 \u0159ecko",
                "Starov\u011Bk\u00FD \u0159\u00EDm",
                "N\u00E1bo\u017Eenstv\u00ED",
                "V\u011Bda a um\u011Bn\u00ED",
            },
            new[]
            {
                "Mezopot\u00E1mie le\u017E\u00ED mezi \u0159ekami Eufratem a Tigridem. Vzniklo tam kl\u00EDnov\u00E9 p\u00EDsmo a prvn\u00ED m\u011Bsta.",
                "Egypt \u017Eil u \u0159eky Nilu. Faraon byl v\u016Fdcem a synem boha. Staveli pyramidy a mumifikovali mrtv\u00E9.",
                "V \u0159eck\u00FDch m\u011Bstech (poli\u0161\u00EDch) vl\u00E1dli ob\u010Dan\u00E9. Vznikla demokracie, divadlo, olympijsk\u00E9 hry a filozofie.",
                "\u0158\u00EDm byl nejd\u0159\u00EDv republika, pozd\u011Bji c\u00EDsa\u0159stv\u00ED. Vybudoval silnice, akvadukty a rozs\u00E1hlou \u0159\u00ED\u0161i kolem St\u0159edozemn\u00EDho mo\u0159e.",
                "Ve starov\u011Bku vznikla n\u00E1bo\u017Eenstv\u00ED s mnoha bohy. \u017Did\u00E9 uct\u00EDvali jednoho Boha, z jejich v\u00EDry vze\u0161lo k\u0159es\u0165anstv\u00ED.",
                "\u0158ekov\u00E9 zkoumali matematiku (Pythagoras), leka\u0159stv\u00ED (Hippokrates) a staveli chramy. \u0158\u00EDman\u00E9 staveli akvadukty a silnice.",
            },
            StarovekBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] StarovekBank()
    {
        return new QuizQuestion[]
        {
            A("Kter\u00E1 \u0159eka tekla kolem starov\u011Bk\u00E9ho Egypta?",
                new[] { "Nil", "Tigris", "R\u00F3na" }, 0,
                "Egypt \u017Eil d\u00EDky z\u00E1plav\u00E1m Nilu \u2013 \u0159eka d\u00E1vala vodu i \u00FArodnou p\u016Fdu."),
            A("Jak se naz\u00FDval n\u011Bjak\u00FD panovn\u00EDk starov\u011Bk\u00E9ho Egypta?",
                new[] { "Faraon", "Kr\u00E1l", "C\u00EDsa\u0159" }, 0,
                "Faraon byl v\u016Fdcem Egypta a pokl\u00E1dali ho za syna boh\u016F."),
            A("Kde le\u017E\u00ED Mezopot\u00E1mie?",
                new[] { "Mezi \u0159ekami Eufrat a Tigris", "Pod \u00FAdol\u00EDm Nilu", "Na b\u0159ehu Dunaje" }, 0,
                "N\u00E1zev Mezopot\u00E1mie znamen\u00E1 zem\u011B mezi \u0159ekami \u2013 Eufratem a Tigridem."),
            A("Co je kl\u00EDnov\u00E9 p\u00EDsmo?",
                new[] { "Nejstar\u0161\u00ED p\u00EDsmo z Mezopot\u00E1mie", "P\u00EDsmo Egyp\u0165an\u016F", "P\u00EDsmo \u0159eck\u00FDch filozof\u016F" }, 0,
                "Kl\u00EDnov\u00E9 p\u00EDsmo se psalo do hlin\u011Bn\u00FDch desti\u010Dek. Vzniklo v Mezopot\u00E1mii."),
            A("Kde vznikla prvn\u00ED demokracie?",
                new[] { "V Ath\u00E9n\u00E1ch", "V \u0158\u00EDm\u011B", "V Egypt\u011B" }, 0,
                "Demokracie se zrodila v Ath\u00E9n\u00E1ch \u2013 ob\u010Dan\u00E9 rozhodovali na sn\u011Bmu."),
            A("Jak se naz\u00FDvalo \u0159eck\u00E9 m\u011Bsto ve starov\u011Bku?",
                new[] { "Polis", "Forum", "Kolon\u00E1da" }, 0,
                "\u0159eck\u00E9 m\u011Bsto se naz\u00FDvalo polis, nap\u0159\u00EDklad Ath\u00E9ny nebo Sparta."),
            A("Kde se konaly prvn\u00ED olympijsk\u00E9 hry?",
                new[] { "Ve Starov\u011Bk\u00E9m \u0159ecku", "Ve starov\u011Bk\u00E9m \u0159\u00EDm\u011B", "V Egypt\u011B" }, 0,
                "Olympijsk\u00E9 hry vznikly v \u0159ecku, konaly se na po\u010Dest boha Dia."),
            A("\u010C\u00EDm byl \u0159\u00EDm ve starov\u011Bku?",
                new[] { "Nejd\u0159\u00EDv republikou, pozd\u011Bji c\u00EDsa\u0159stv\u00EDm", "V\u017Edy kr\u00E1lovstv\u00EDm", "Mal\u00E1 vesnice" }, 0,
                "\u0158\u00EDm byl od 6. stolet\u00ED p\u0159. n. l. republikou. C\u00EDsa\u0159stv\u00ED vzniklo za Augusta."),
            A("Co je Forum Romanum?",
                new[] { "N\u00E1m\u011Bst\u00ED ve st\u0159edu \u0159\u00EDma", "Chr\u00E1m v Ath\u00E9n\u00E1ch", "\u0158eka v \u0159\u00EDm\u011B" }, 0,
                "Forum bylo centrum \u0159\u00EDmsk\u00E9ho \u017Eivota \u2013 obchody, soudy a politika."),
            A("Jak\u00E9 pam\u00E1tky po sob\u011B zanechali sta\u0159\u00ED \u0158\u00EDman\u00E9?",
                new[] { "Silnice, akvadukty a l\u00E1zn\u011B", "Pyramidy", "Kl\u00EDnov\u00E9 desti\u010Dky" }, 0,
                "\u0158\u00EDman\u00E9 byli slavn\u00ED in\u017Een\u00FD\u0159i \u2013 stav\u011Bli silnice, vodovody a ve\u0159ejn\u00E9 l\u00E1zn\u011B."),
            A("Pro\u010D stav\u011Bli Egyp\u0165an\u00E9 pyramidy?",
                new[] { "Byly to hrobky faraon\u016F", "Byla to obytn\u00E1 s\u00EDdli\u0161t\u011B", "Slou\u017Eily jako tr\u017Enice" }, 0,
                "Pyramidy chr\u00E1nily mrtv\u00E9 t\u011Blo faraona a v\u011Bci, kter\u00E9 si vzal s sebou na onen sv\u011Bt."),
            A("Kter\u00E1 v\u011Btev um\u011Bn\u00ED byla typick\u00E1 pro \u0159ecko?",
                new[] { "Divadlo a socha\u0159stv\u00ED", "V\u00FDroba kl\u00EDnov\u00E9ho p\u00EDsma", "Malov\u00E1n\u00ED pyramid" }, 0,
                "\u0159ekov\u00E9 h\u00E1li divadlo - dramata i komedie - a sochy boh\u016F a atlet\u016F."),
            A("Jak\u00E9 n\u00E1bo\u017Eenstv\u00ED vze\u0161lo z \u0161\u00ED\u0159en\u00ED \u017Eidovsk\u00E9 v\u00EDry?",
                new[] { "K\u0159es\u0165anstv\u00ED", "Buddhismus", "Isl\u00E1m" }, 0,
                "K\u0159es\u0165anstv\u00ED vzniklo v 1. stolet\u00ED na\u0161eho letopo\u010Dtu v Judsku, nav\u00E1zalo na \u017Eidovskou v\u00EDru."),
        };
    }

    // ---- 3) Stredovek --------------------------------------------------

    public static LessonTopic Stredovek()
    {
        return new LessonTopic(
            "St\u0159edov\u011Bk",
            "Ryt\u00ED\u0159i, hrady, k\u0159es\u0165anstv\u00ED a husit\u00E9",
            "Tip: st\u0159edov\u011Bk trval zhruba od rozpadu \u0159\u00EDmsk\u00E9 \u0159\u00ED\u0161e (476) do objeven\u00ED Ameriky (1492).",
            new[]
            {
                "\u00DAvod do st\u0159edov\u011Bku",
                "Feudalismus",
                "K\u0159es\u0165anstv\u00ED",
                "K\u0159\u00ED\u017Eov\u00E9 v\u00FDpravy",
                "Karel IV.",
                "Husit\u00E9",
            },
            new[]
            {
                "St\u0159edov\u011Bk za\u010D\u00EDn\u00E1 rozpadem \u0159\u00EDmsk\u00E9 \u0159\u00ED\u0161e (476) a kon\u010D\u00ED objeven\u00EDm Ameriky (1492). V\u011Bt\u0161ina lid\u00ED \u017Eila na vesnici.",
                "Feudalismus je syst\u00E9m, kdy vl\u00E1dce d\u00E1val p\u016Fdu \u0161lechtic\u016Fm v\u00FDm\u011Bnou za slu\u017Ebu a v\u011Brnost. Sedl\u00E1ci pracovali na pansk\u00E9 p\u016Fd\u011B.",
                "K\u0159es\u0165anstv\u00ED bylo hlavn\u00ED n\u00E1bo\u017Eenstv\u00ED Evropy. Kostely a kl\u00E1\u0161tery byly centry vzd\u011Bl\u00E1n\u00ED a um\u011Bn\u00ED.",
                "K\u0159\u00ED\u017Eov\u00E9 v\u00FDpravy byly vojensk\u00E9 cesty do Svat\u00E9 zem\u011B od 11. stolet\u00ED. P\u0159inesly obchod a nov\u00E9 znalosti z v\u00FDchodu.",
                "Karel IV. byl \u010Desk\u00FD kr\u00E1l a \u0159\u00EDmsk\u00FD c\u00EDsa\u0159. Zalo\u017Eil univerzitu v Praze (1348) a nechal postavit Karl\u016Fv most.",
                "Husit\u00E9 byli stoupenci Jana Husa, kter\u00FD kritizoval c\u00EDrkev a byl up\u00E1len v Kostnici (1415). Husitsk\u00E9 v\u00E1lky trvaly 1419\u20131434.",
            },
            StredovekBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] StredovekBank()
    {
        return new QuizQuestion[]
        {
            A("Kdy st\u0159edov\u011Bk za\u010Dal?",
                new[] { "Roku 476 rozpadem \u0159\u00EDmsk\u00E9 \u0159\u00ED\u0161e", "Roku 1492", "Roku 1000" }, 0,
                "St\u0159edov\u011Bk za\u010D\u00EDn\u00E1 rokem 476, kdy padla z\u00E1pado\u0159\u00EDmsk\u00E1 \u0159\u00ED\u0161e."),
            A("Kdy st\u0159edov\u011Bk skon\u010Dil?",
                new[] { "Objeven\u00EDm Ameriky roku 1492", "Rokem 1000", "Rokem 1415" }, 0,
                "Objeven\u00ED Ameriky Kry\u0161tofem Kolumbem roku 1492 uzav\u00EDr\u00E1 st\u0159edov\u011Bk."),
            A("Co je feudalismus?",
                new[] { "Syst\u00E9m p\u016Fdy v\u00FDm\u011Bnou za slu\u017Ebu \u0161lechtic\u016Fm", "Obchod s ko\u0159en\u00EDm", "P\u00EDsmo mnich\u016F" }, 0,
                "Panovn\u00EDk d\u00E1val p\u016Fdu v\u00FDm\u011Bnou za v\u011Brnost a vojenskou slu\u017Ebu - to je feudalismus."),
            A("Kdo byl Karel IV.?",
                new[] { "\u010Cesk\u00FD kr\u00E1l a \u0159\u00EDmsk\u00FD c\u00EDsa\u0159", "Pape\u017E", "Husitsk\u00FD vojev\u016Fdce" }, 0,
                "Karel IV. byl \u010Desk\u00FD kr\u00E1l a c\u00EDsa\u0159. Zavedl \u010Desk\u00E9 kr\u00E1lovstv\u00ED do pop\u0159ed\u00ED Evropy."),
            A("Kterou univerzitu zalo\u017Eil Karel IV.?",
                new[] { "Univerzitu Karlovu v Praze", "Univerzitu v Pa\u0159\u00ED\u017Ei", "Univerzitu v Oxfordu" }, 0,
                "Karel IV. zalo\u017Eil pra\u017Eskou univerzitu roku 1348."),
            A("Kdo byl Jan Hus?",
                new[] { "Kritik cirkve, kter\u00FD byl up\u00E1len v Kostnici", "\u010Cesk\u00FD kr\u00E1l", "Pape\u017E" }, 0,
                "Jan Hus kritizoval c\u00EDrkev a byl ob\u017Ealov\u00E1n z kac\u00ED\u0159stv\u00ED. Up\u00E1lili ho v Kostnici roku 1415."),
            A("V kter\u00E9m stolet\u00ED prob\u00EDhaly k\u0159\u00ED\u017Eov\u00E9 v\u00FDpravy?",
                new[] { "Od 11. stolet\u00ED", "Od 5. stolet\u00ED", "Od 16. stolet\u00ED" }, 0,
                "Prvn\u00ED k\u0159\u00ED\u017Eov\u00E1 v\u00FDprava za\u010Dala roku 1096, dal\u0161\u00ED n\u00E1sledovaly v dal\u0161\u00EDch stolet\u00EDch."),
            A("Co byl hlavn\u00ED c\u00EDl k\u0159\u00ED\u017Eov\u00FDch v\u00FDprav?",
                new[] { "Z\u00EDskat Svatou zemi (Jeruzal\u00E9m)", "Objevit Ameriku", "Obl\u00E9hat \u0158\u00EDm" }, 0,
                "K\u0159es\u0165an\u00E9 cht\u011Bli zp\u011Bt Svatou zemi, kde \u017Eil Je\u017E\u00ED\u0161."),
            A("Co je hrad ve st\u0159edov\u011Bku?",
                new[] { "Opevn\u011Bn\u00E9 s\u00EDdlo \u0161lechty", "Kostel", "Tr\u017Enice" }, 0,
                "Hrady chr\u00E1nily \u0161lechtu p\u0159ed nep\u0159\u00E1teli a b\u00FDvaly s\u00EDdlem feud\u00E1ln\u00EDho p\u00E1na."),
            A("Kde \u017Eila v\u011Bt\u0161ina lid\u00ED ve st\u0159edov\u011Bku?",
                new[] { "Na venkov\u011B ve vesnic\u00EDch", "Ve m\u011Bstech", "V kl\u00E1\u0161terech" }, 0,
                "V\u011Bt\u0161ina lid\u00ED byli sedl\u00E1ci, kte\u0159\u00ED pracovali na poli. M\u011Bsta byla men\u0161\u00ED a \u017Eilo v nich m\u00E9n\u011B lid\u00ED."),
            A("V jak\u00FDch letech prob\u00EDhaly husitsk\u00E9 v\u00E1lky?",
                new[] { "1419\u20131434", "1348\u20131357", "1618\u20131648" }, 0,
                "Husitsk\u00E9 v\u00E1lky za\u010Daly roku 1419 a skon\u010Dily por\u00E1\u017Ekou u Lipan roku 1434."),
            A("Kdo byl Jan \u017Di\u017Eka?",
                new[] { "Husitsk\u00FD vojev\u016Fdce", "\u010Cesk\u00FD kr\u00E1l", "C\u00EDsa\u0159" }, 0,
                "\u017Di\u017Eka vedl husitsk\u00E1 vojska a porazil k\u0159\u00ED\u017Eov\u00E9 v\u00FDpravy proti husit\u016Fm."),
            A("Kter\u00E1 budova vznikla za Karla IV. v Praze?",
                new[] { "Karl\u016Fv most", "Pra\u017Esk\u00FD hrad", "Betl\u00E9msk\u00E1 kaple" }, 0,
                "Karl\u016Fv most za\u010Dal stav\u011Bt Karel IV. roku 1357 a nese jeho jm\u00E9no."),
        };
    }

    // ---- 4) Novovek ----------------------------------------------------

    public static LessonTopic Novovek()
    {
        return new LessonTopic(
            "Novov\u011Bk",
            "Z\u00E1mo\u0159sk\u00E9 plavby, reformace a revoluce",
            "Tip: novov\u011Bk za\u010D\u00EDn\u00E1 objeven\u00EDm Ameriky (1492) a trv\u00E1 a\u017E do 1. sv\u011Btov\u00E9 v\u00E1lky.",
            new[]
            {
                "\u00DAvod do novov\u011Bku",
                "Z\u00E1mo\u0159sk\u00E9 objevy",
                "Reformace",
                "V\u011Bdeck\u00E1 revoluce",
                "Velk\u00E1 francouzsk\u00E1 revoluce",
                "Pr\u016Fmyslov\u00E1 revoluce",
            },
            new[]
            {
                "Novov\u011Bk za\u010Dalo objeven\u00ED Ameriky (1492) a kon\u010D\u00ED 1. sv\u011Btovou v\u00E1lkou (1914).",
                "Mo\u0159eplavci (Kolumbus, Magalh\u00E3es, Vasco da Gama) objevili nov\u00E9 sv\u011Btad\u00EDly. Vznikly z\u00E1mo\u0159sk\u00E9 obchodn\u00ED cesty.",
                "Martin Luther kritizoval prod\u00E1v\u00E1n\u00ED odpustk\u016F a zalo\u017Eil protestantsk\u00E9 c\u00EDrkve (1517).",
                "V\u011Bda se op\u0159ela o pokusy \u2013 Kopern\u00EDk, Galileo, Newton. Vynalezen byl tisk a dalekohled.",
                "Roku 1789 vzpl\u00E1la francouzsk\u00E1 revoluce. Zru\u0161ila monarchii a zavedla rovnost a heslo svoboda, rovn\u00E1 pr\u00E1va, bratrstv\u00ED.",
                "Pr\u016Fmyslov\u00E1 revoluce (od 18. stolet\u00ED) p\u0159inesla parn\u00ED stroje, tov\u00E1rny a \u017Eeleznice. Lid\u00E9 se st\u011Bhovali do m\u011Bst.",
            },
            NovovekBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] NovovekBank()
    {
        return new QuizQuestion[]
        {
            A("Kdo objevil Ameriku roku 1492?",
                new[] { "Kry\u0161tof Kolumbus", "Fern\u00E3o Magalh\u00E3es", "Vasco da Gama" }, 0,
                "Kolumbus plul na z\u00E1pad a roku 1492 dorazil k Americe, i kdy\u017E si myslel, \u017Ee je to Indie."),
            A("Kdo jako prvn\u00ED obeplul Zemi?",
                new[] { "V\u00FDprava Fern\u00E3a Magalh\u00E3ese", "Kolumbus", "Cook" }, 0,
                "V\u00FDprava Magalh\u00E3ese obeplula Zemi v letech 1519\u20131522. S\u00E1m Magalh\u00E3es na cest\u011B zem\u0159el."),
            A("Kdo zalo\u017Eil protestantsk\u00E9 c\u00EDrkve?",
                new[] { "Martin Luther", "Jan Hus", "Galileo Galilei" }, 0,
                "Martin Luther roku 1517 kritizoval odpustky a zalo\u017Eil evangelick\u00E9 c\u00EDrkve."),
            A("Kdy za\u010Dala velk\u00E1 francouzsk\u00E1 revoluce?",
                new[] { "1789", "1492", "1914" }, 0,
                "Revoluce za\u010Dala dobyt\u00EDm Bastily 14. \u010Dervence 1789."),
            A("Co p\u0159inesla pr\u016Fmyslov\u00E1 revoluce?",
                new[] { "Parn\u00ED stroje, tov\u00E1rny a \u017Eeleznice", "Objev Ameriky", "Vznik p\u00EDsma" }, 0,
                "Pr\u016Fmyslov\u00E1 revoluce zm\u011Bnila v\u00FDrobu \u2013 stroje nahradily ru\u010Dn\u00ED pr\u00E1ci."),
            A("Kter\u00FD v\u011Bdec zjistil, \u017Ee Zemi ob\u00EDh\u00E1 Slunce?",
                new[] { "Mikul\u00E1\u0161 Kopern\u00EDk", "Kry\u0161tof Kolumbus", "Martin Luther" }, 0,
                "Kopern\u00EDk vyslovil heliocentrick\u00FD n\u00E1zor \u2013 Zemi ob\u00EDh\u00E1 Slunce."),
            A("Kdy skon\u010Dil novov\u011Bk?",
                new[] { "Roku 1914 za\u010D\u00E1tkem 1. sv\u011Btov\u00E9 v\u00E1lky", "Roku 1789", "Roku 1492" }, 0,
                "Novov\u011Bk kon\u010D\u00ED prvn\u00ED sv\u011Btovou v\u00E1lkou, po n\u00ED za\u010D\u00EDn\u00E1 modern\u00ED doba."),
            A("Jak\u00E9 heslo hl\u00E1sala francouzsk\u00E1 revoluce?",
                new[] { "Svoboda, rovn\u00E1 pr\u00E1va, bratrstv\u00ED", "B\u016Fh, kr\u00E1l a v\u00EDra", "Pr\u00E1ce a kapit\u00E1l" }, 0,
                "Heslo svoboda, rovn\u00E1 pr\u00E1va, bratrstv\u00ED vyjad\u0159uje c\u00EDle revoluce."),
            A("Kde vznikl knihtisk?",
                new[] { "V N\u011Bmecku, u Johannese Gutenberga", "V \u010Cech\u00E1ch", "V Egypt\u011B" }, 0,
                "Gutenberg vynalezl knihtisk kolem roku 1450. Knihtisk roz\u0161\u00ED\u0159il knihy a v\u011Bd\u011Bn\u00ED."),
            A("Kter\u00E1 zem\u011B byla prvn\u00ED evropskou mocnost\u00ED, kter\u00E1 hledala cestu do Indie po mo\u0159i?",
                new[] { "Portugalsko", "Anglie", "N\u011Bmecko" }, 0,
                "Vasco da Gama doplul do Indie roku 1498 v portugalsk\u00E9 slu\u017Eb\u011B."),
            A("Co byl otroctv\u00ED v z\u00E1mo\u0159sk\u00E9m obchodu?",
                new[] { "N\u00E1siln\u00E9 p\u0159ev\u00E1\u017Een\u00ED Afri\u010Dan\u016F do Ameriky", "Obchod s ko\u0159en\u00EDm", "P\u0159evoz knih" }, 0,
                "Z\u00E1mo\u0159sk\u00FD obchod p\u0159inesl i krut\u00E9 otroctv\u00ED \u2013 Afri\u010Dan\u00E9 byli p\u0159ev\u00E1\u017Eeni jako otroci."),
            A("Kter\u00FD vyn\u00E1lez pomohl v\u011Bdc\u016Fm zkoumat oblohu?",
                new[] { "Dalekohled", "Parn\u00ED stroj", "Telegraf" }, 0,
                "Galileo pou\u017Eil dalekohled k pozorov\u00E1n\u00ED M\u011Bs\u00EDce a planet."),
            A("Kde prob\u011Bhla pr\u016Fmyslov\u00E1 revoluce nejd\u0159\u00EDv?",
                new[] { "V Anglii", "V \u010Cesk\u00E9m kr\u00E1lovstv\u00ED", "Ve \u0160pan\u011Blsku" }, 0,
                "Pr\u016Fmyslov\u00E1 revoluce za\u010Dala v Anglii kolem roku 1760 - uhl\u00ED, \u017Eelezo a parn\u00ED stroje."),
        };
    }

    // ---- 5) 1. svetova valka -------------------------------------------

    public static LessonTopic PrvniValka()
    {
        return new LessonTopic(
            "1. sv\u011Btov\u00E1 v\u00E1lka",
            "L\u00E9ta 1914\u20131918 a vznik \u010Ceskoslovenska",
            "Tip: 1. sv\u011Btov\u00E1 v\u00E1lka za\u010Dala atent\u00E1tem na rakousk\u00E9ho n\u00E1stupn\u00EDka v Sarajevu a skon\u010Dila roku 1918.",
            new[]
            {
                "P\u0159\u00ED\u010Diny v\u00E1lky",
                "Atent\u00E1t v Sarajevu",
                "Z\u00E1kopy",
                "V\u00E1lka na mo\u0159i a v ovzdu\u0161\u00ED",
                "Rusko a revoluce",
                "Konec v\u00E1lky",
                "\u010Ceskoslovensko",
            },
            new[]
            {
                "V\u00E1lku zp\u016Fsobily soupe\u0159en\u00ED mocnost\u00ED, zbrojen\u00ED a spojenectv\u00ED. Rakousko-Uhersko, N\u011Bmecko a Osmansk\u00E1 \u0159\u00ED\u0161e bojovaly proti Francii, Brit\u00E1nii a Rusku.",
                "28. \u010Dervna 1914 zabil Gavrilo Princip v Sarajevu arciv\u00E9vodu Franti\u0161ka Ferdinanda. Rakousko-Uhersko pak vyhl\u00E1silo v\u00E1lku Srbsku.",
                "Bojovalo se v z\u00E1kopech, voj\u00E1ci \u017Eili v bl\u00E1t\u011B, zimn\u011B a d\u011Blost\u0159electv\u011B. V\u00E1lka byla statick\u00E1 a krvav\u00E1.",
                "Poprv\u00E9 se naplno pou\u017Eily letadla, ponorky a tanky. N\u011Bmecko pot\u00E1p\u011Blo lod\u011B v\u010Detn\u011B civiln\u00EDch.",
                "V Rusku roku 1917 prob\u011Bhla revoluce. Bol\u0161evici veden\u00ED Leninem svrhli cara a Rusko vystoupilo z v\u00E1lky.",
                "V\u00E1lka skon\u010Dila 11. listopadu 1918 p\u0159\u00EDm\u011B\u0159\u00EDm v Compi\u00E8gne. Podeps\u00E1na byla Versaillsk\u00E1 smlouva roku 1919.",
                "Dne 28. \u0159\u00EDjna 1918 vzniklo \u010Ceskoslovensko. Prezidentem byl Tom\u00E1\u0161 Garrigue Masaryk.",
            },
            PrvniValkaBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] PrvniValkaBank()
    {
        return new QuizQuestion[]
        {
            A("Kdy za\u010Dala 1. sv\u011Btov\u00E1 v\u00E1lka?",
                new[] { "Roku 1914", "Roku 1918", "Roku 1939" }, 0,
                "1. sv\u011Btov\u00E1 v\u00E1lka za\u010Dala roku 1914 po atent\u00E1tu v Sarajevu."),
            A("Kdo byl zavra\u017Ed\u011Bn v Sarajevu?",
                new[] { "Arciv\u00E9voda Franti\u0161ek Ferdinand", "C\u00EDsa\u0159 Franti\u0161ek Josef", "Tom\u00E1\u0161 Masaryk" }, 0,
                "Atent\u00E1t na n\u00E1stupn\u00EDka rakousk\u00E9ho tr\u016Fnu Franti\u0161ka Ferdinanda zp\u016Fsobil Gavrilo Princip."),
            A("Kdy a jak skon\u010Dila 1. sv\u011Btov\u00E1 v\u00E1lka?",
                new[] { "11. listopadu 1918 p\u0159\u00EDm\u011B\u0159\u00EDm", "Roku 1919 Versaillskou smlouvou", "Roku 1917 revoluc\u00ED" }, 0,
                "P\u0159\u00EDm\u011B\u0159\u00ED bylo podeps\u00E1no 11. listopadu 1918 ve vlaku v Compi\u00E8gne."),
            A("Jak se bojovalo v z\u00E1kopech zapadn\u00ED fronty?",
                new[] { "Z\u00E1kop na z\u00E1kop, voj\u00E1ci \u017Eili v bl\u00E1t\u011B", "Letadly proti ponork\u00E1m", "Na kon\u00EDch" }, 0,
                "Z\u00E1kopov\u00E1 v\u00E1lka znamenala m\u011Bs\u00EDce v bl\u00E1t\u011B a mnoho mrtv\u00FDch."),
            A("Kdy vzniklo \u010Ceskoslovensko?",
                new[] { "28. \u0159\u00EDjna 1918", "28. \u0159\u00EDjna 1914", "1. ledna 1919" }, 0,
                "28. \u0159\u00EDjna 1918 vzniklo samostatn\u00E9 \u010Ceskoslovensko."),
            A("Kdo byl prvn\u00EDm prezidentem \u010Ceskoslovenska?",
                new[] { "Tom\u00E1\u0161 Garrigue Masaryk", "Edvard Bene\u0161", "Karel Kram\u00E1\u0159" }, 0,
                "Masaryk se stal prezidentem roku 1918, znovu zvolen byl t\u0159ikr\u00E1t."),
            A("Kter\u00E9 nov\u00E9 zbran\u011B se poprv\u00E9 pou\u017Eily v 1. sv\u011Btov\u00E9 v\u00E1lce?",
                new[] { "Tanky a letadla", "Luky a \u0161\u00EDpy", "Ku\u0161e" }, 0,
                "Poprv\u00E9 se objevily tanky, letadla a ponorky - v\u00E1lka se p\u0159esunula do vzduchu."),
            A("Co se stalo v Rusku roku 1917?",
                new[] { "Revoluce, po kter\u00E9 Rusko vystoupilo z v\u00E1lky", "Rusko vyhr\u00E1lo v\u00E1lku", "Rusko se p\u0159ipojilo k N\u011Bmecku" }, 0,
                "Bol\u0161evick\u00E1 revoluce vedla k vystoupen\u00ED Ruska z v\u00E1lky v b\u0159eznu 1918."),
            A("Kdo byli \u010Dlenov\u00E9 \u010Deskoslovensk\u00E9 n\u00E1rodn\u00ED rady?",
                new[] { "Masaryk, Bene\u0161 a \u0160tef\u00E1nik", "Hus, \u017Di\u017Eka a Rokycan", "Palack\u00FD a Havl\u00ED\u010Dek" }, 0,
                "Masaryk, Bene\u0161 a \u0160tef\u00E1nik vedli n\u00E1rodn\u00ED odboj a p\u0159ipravili vznik \u010Ceskoslovenska."),
            A("Kter\u00E9 zem\u011B pat\u0159ily k Trojspolku?",
                new[] { "N\u011Bmecko, Rakousko-Uhersko, It\u00E1lie", "Francie, Rusko, Brit\u00E1nie", "\u010Ceskoslovensko, Polsko, Ma\u010Farsko" }, 0,
                "Trojspolek tvo\u0159ily N\u011Bmecko, Rakousko-Uhersko a It\u00E1lie (It\u00E1lie pozd\u011Bji p\u0159e\u0161la k Trojdohod\u011B)."),
            A("Kter\u00FD rok je \u010Dasto ozna\u010Dov\u00E1n jako nejkr\u00E1vav\u011Bj\u0161\u00ED rok v\u00E1lky?",
                new[] { "1916", "1914", "1918" }, 0,
                "Roku 1916 se bojovalo u Verdunu a na Somm\u011B \u2013 statis\u00EDce mrtv\u00FDch."),
            A("Jak\u00E9 byly d\u016Fsledky 1. sv\u011Btov\u00E1 v\u00E1lky pro Rakousko-Uhersko?",
                new[] { "Rozpadlo se na nov\u00E9 st\u00E1ty", "Zv\u011Bt\u0161ilo se", "Z\u016Fstalo stejn\u00E9" }, 0,
                "Rakousko-Uhersko se rozpadlo \u2013 vznikly \u010Ceskoslovensko, Rakousko, Ma\u010Farsko a dal\u0161\u00ED st\u00E1ty."),
            A("Kde byla podeps\u00E1na m\u00EDrov\u00E1 smlouva s N\u011Bmeckem roku 1919?",
                new[] { "Ve Versailles", "V Compi\u00E8gne", "V Sarajevu" }, 0,
                "Versaillsk\u00E1 smlouva z 28. \u010Dervna 1919 ukon\u010Dila v\u00E1lku s N\u011Bmeckem a p\u0159ipsala mu odpov\u011Bdnost."),
        };
    }

    // ---- 6) 2. svetova valka -------------------------------------------

    public static LessonTopic DruhaValka()
    {
        return new LessonTopic(
            "2. sv\u011Btov\u00E1 v\u00E1lka",
            "L\u00E9ta 1939\u20131945, okupace a osvobozen\u00ED",
            "Tip: 2. sv\u011Btov\u00E1 v\u00E1lka za\u010Dala vp\u00E1dem do Polska 1. z\u00E1\u0159\u00ED 1939 a skon\u010Dila roku 1945.",
            new[]
            {
                "P\u0159\u00ED\u010Diny v\u00E1lky",
                "Vp\u00E1d do Polska",
                "Mnichovsk\u00E1 dohoda",
                "Protektor\u00E1t",
                "Holocaust",
                "Konec v\u00E1lky",
            },
            new[]
            {
                "Po 1. sv\u011Btov\u00E9 v\u00E1lce byla n\u011Bmeck\u00E1 ekonomika v krizi. Hitler a nacist\u00E9 sl\u00EDbili obnovit moc N\u011Bmecka.",
                "1. z\u00E1\u0159\u00ED 1939 napadlo N\u011Bmecko Polsko. Brit\u00E1nie a Francie vyhl\u00E1sily v\u00E1lku.",
                "Roku 1938 se v Mnichov\u011B dohodly mocnosti, \u017Ee \u010Ceskoslovensko vyd\u00E1 pohrani\u010D\u00ED N\u011Bmecku. \u010Ceskoslovensko p\u0159i\u0161lo o pevnosti i \u00FAzem\u00ED.",
                "15. b\u0159ezna 1939 vznikl Protektor\u00E1t \u010Cechy a Morava. Prezident H\u00E1cha podepsal souhlas pod n\u00E1tlakem.",
                "Nacist\u00E9 vyvra\u017Edili asi \u0161est milion\u016F \u017Eid\u016F v koncentra\u010Dn\u00EDch t\u00E1borech. Terez\u00EDn, Osv\u011Bt\u00EDm a Treblinka se staly m\u00EDsty smrti.",
                "V\u00E1lka skon\u010Dila kapitulac\u00ED N\u011Bmecka v kv\u011Btnu 1945. Praha byla osvobozena 9. kv\u011Btna 1945.",
            },
            DruhaValkaBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] DruhaValkaBank()
    {
        return new QuizQuestion[]
        {
            A("Kdy za\u010Dala 2. sv\u011Btov\u00E1 v\u00E1lka?",
                new[] { "1. z\u00E1\u0159\u00ED 1939", "1. z\u00E1\u0159\u00ED 1938", "1. z\u00E1\u0159\u00ED 1941" }, 0,
                "1. z\u00E1\u0159\u00ED 1939 napadlo N\u011Bmecko Polsko a v\u00E1lka za\u010Dala."),
            A("Kter\u00FD st\u00E1t napadlo N\u011Bmecko jako prvn\u00ED?",
                new[] { "Polsko", "Francii", "Rusko" }, 0,
                "V\u00E1lka za\u010Dala \u00FAtokem na Polsko."),
            A("Co obsahovala Mnichovsk\u00E1 dohoda roku 1938?",
                new[] { "Postoupen\u00ED pohrani\u010D\u00ED \u010Ceskoslovenska N\u011Bmecku", "Rozd\u011Blen\u00ED N\u011Bmecka", "Z\u00E1kaz v\u00E1lky" }, 0,
                "Pohrani\u010D\u00ED \u010Ceskoslovenska p\u0159ipadlo N\u011Bmecku \u2013 \u010Ceskoslovensko se nemohlo br\u00E1nit."),
            A("Kdy vznikl Protektor\u00E1t \u010Cechy a Morava?",
                new[] { "15. b\u0159ezna 1939", "28. \u0159\u00EDjna 1938", "9. kv\u011Btna 1945" }, 0,
                "15. b\u0159ezna 1939 vznikl Protektor\u00E1t \u010Cechy a Morava jako sou\u010D\u00E1st nacistick\u00E9ho N\u011Bmecka."),
            A("Kdo byl hlavn\u00EDm organiz\u00E1torem holocaustu?",
                new[] { "Adolf Hitler a nacist\u00E9", "Stalin", "Churchill" }, 0,
                "Nacistick\u00FD re\u017Eim vyvra\u017Edil asi \u0161est milion\u016F \u017Eid\u016F a dal\u0161\u00ED ob\u011Bti."),
            A("Kdy skon\u010Dila 2. sv\u011Btov\u00E1 v\u00E1lka?",
                new[] { "Kapitulac\u00ED N\u011Bmecka v kv\u011Btnu 1945", "Roku 1944", "Roku 1946" }, 0,
                "N\u011Bmecko kapitulovalo 8. kv\u011Btna 1945. Praha byla osvobozena 9. kv\u011Btna."),
            A("Kter\u00E9 zem\u011B se p\u0159ipojily k N\u011Bmecku jako spojenci?",
                new[] { "It\u00E1lie a Japonsko", "Rusko a Francie", "\u010Ceskoslovensko a Polsko" }, 0,
                "Osa Berl\u00EDn\u2013\u0158\u00EDm\u2013Tokio tvo\u0159ila spojenectv\u00ED N\u011Bmecka, It\u00E1lie a Japonska."),
            A("Co se stalo v Terez\u00EDn\u011B?",
                new[] { "Nacist\u00E9 tam p\u0159es\u00EDdlili \u017Eidovsk\u00E9 obyvatelstvo", "Vznikla tam univerzita", "Byla tam bitva" }, 0,
                "Terez\u00EDn byl p\u0159echodn\u00ED t\u00E1bor \u2013 odtud byli lid\u00E9 pos\u00EDl\u00E1ni do vyhlazovac\u00EDch t\u00E1bor\u016F."),
            A("Kdo byl Tom\u00E1\u0161 Garrigue Masaryk?",
                new[] { "Prvn\u00ED prezident \u010Ceskoslovenska", "N\u011Bmeck\u00FD c\u00EDsa\u0159", "Pape\u017E" }, 0,
                "Masaryk byl prezidentem \u010Ceskoslovenska v letech 1918\u20131935."),
            A("Kter\u00E1 bitva je pova\u017Eov\u00E1na za obrat ve v\u00E1lce na v\u00FDchod\u011B roku 1943?",
                new[] { "Stalingrad", "Verdun", "Sarajevo" }, 0,
                "Obkl\u00ED\u010Den\u00ED n\u011Bmeck\u00E9 arm\u00E1dy u Stalingradu roku 1943 znamenalo obrat."),
            A("Jak\u00E1 akce \u010Desk\u00FDch a slovensk\u00FDch para\u0161utist\u016F roku 1942 je pam\u00E1tn\u00E1?",
                new[] { "Atent\u00E1t na Reinharda Heydricha", "Osvobozen\u00ED Prahy", "Vznik \u010Ceskoslovenska" }, 0,
                "Para\u0161utist\u00ED z operace Anthropoid zranili Heydricha, kter\u00FD na n\u00E1sledky zem\u0159el."),
            A("Co je Norimbersk\u00FD proces?",
                new[] { "Soudn\u00ED proces s nacistick\u00FDmi v\u00E1le\u010Dn\u00FDmi zlo\u010Dinci", "M\u00EDrov\u00E1 smlouva", "V\u011Bdeck\u00E1 konference" }, 0,
                "V Norimberku byli souzeni nacisti\u010Dt\u00ED v\u016Fdc\u00ED za zlo\u010Diny proti lidskosti."),
            A("Kter\u00E1 zem\u011B m\u011Bla pakt o nenapaden\u00ED s N\u011Bmeckem v roce 1939 a pozd\u011Bji jej poru\u0161ila?",
                new[] { "Sov\u011Btsk\u00FD svaz", "Polsko", "Anglie" }, 0,
                "Smlouva o nenapaden\u00ED mezi N\u011Bmeckem a SSSR z roku 1939 nevydr\u017Eela - roku 1941 N\u011Bmecko SSSR napadlo."),
        };
    }

    // ---- 7) Studena valka ----------------------------------------------

    public static LessonTopic StudenaValka()
    {
        return new LessonTopic(
            "Studen\u00E1 v\u00E1lka",
            "L\u00E9ta 1945\u20131991 \u2013 soupe\u0159en\u00ED USA a SSSR",
            "Tip: studen\u00E1 v\u00E1lka nebyla ozbrojen\u00FDm st\u0159etnut\u00EDm USA a SSSR, ale soupe\u0159en\u00EDm o vl\u00E1du a zbrojen\u00EDm.",
            new[]
            {
                "\u00DAvod do studen\u00E9 v\u00E1lky",
                "\u017Delezn\u00E1 opona",
                "Atomov\u00E1 bomba",
                "Vesm\u00EDrn\u00FD z\u00E1vod",
                "Berl\u00EDnsk\u00E1 ze\u010F",
                "Konec studen\u00E9 v\u00E1lky",
            },
            new[]
            {
                "Po 2. sv\u011Btov\u00E9 v\u00E1lce se sv\u011Bt rozd\u011Blil na z\u00E1padn\u00ED (kapitalistick\u00FD) a v\u00FDchodn\u00ED (komunistick\u00FD) blok. USA a SSSR \u010Delily sv\u011Bt na sf\u00E9ry vlivu.",
                "\u017Delezn\u00E1 opona je n\u00E1zev pro hranici mezi Z\u00E1padem a V\u00FDchodem. V\u00FDchod byl pod kontrolou SSSR a lid\u00E9 nemohli voln\u011B cestovat.",
                "Roku 1945 svrhly USA atomov\u00E9 bomby na Hiro\u0161imu a Nagasaki. Ob\u011B velmoci pak za\u010Daly zbrojit jadern\u00FDmi zbran\u011Bmi.",
                "Roku 1957 vypustil SSSR prvn\u00ED dru\u017Eici Sputnik, roku 1961 let\u011Bl Gagarin. USA odpov\u011Bd\u011Bly roku 1969 p\u0159ist\u00E1n\u00EDm na M\u011Bs\u00EDc.",
                "Berl\u00EDnsk\u00E1 ze\u010F byla postavena roku 1961 a rozd\u011Blila m\u011Bsto. Padla 9. listopadu 1989.",
                "Znamen\u00EDm konce studen\u00E9 v\u00E1lky je rozpad SSSR roku 1991.",
            },
            StudenaValkaBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] StudenaValkaBank()
    {
        return new QuizQuestion[]
        {
            A("Mezi kter\u00FDmi st\u00E1ty prob\u00EDhala studen\u00E1 v\u00E1lka?",
                new[] { "USA a SSSR", "Francie a N\u011Bmecko", "\u010Ceskoslovensko a Polsko" }, 0,
                "Studen\u00E1 v\u00E1lka byl souboj USA a jejich spojenc\u016F proti Sov\u011Btsk\u00E9mu svazu."),
            A("Co je z\u00E1elezn\u00E1 opona?",
                new[] { "Hranice mezi z\u00E1padn\u00EDm a v\u00FDchodn\u00EDm blokem", "Ze\u010F v Berl\u00EDn\u011B", "Most v Praze" }, 0,
                "\u017Delezn\u00E1 opona odd\u011Blila Z\u00E1pad od komunistick\u00E9ho V\u00FDchodu."),
            A("Kdy padla berl\u00EDnsk\u00E1 ze\u010F?",
                new[] { "9. listopadu 1989", "9. listopadu 1991", "28. \u0159\u00EDjna 1989" }, 0,
                "Ze\u010F padla 9. listopadu 1989 - za\u010D\u00E1tek konce rozd\u011Blen\u00E9ho sv\u011Bta."),
            A("Kdo jako prvn\u00ED vystoupil do vesm\u00EDru?",
                new[] { "Jurij Gagarin", "Neil Armstrong", "V\u00E1clav R\u00E1\u017E" }, 0,
                "Gagarin let\u011Bl do vesm\u00EDru 12. dubna 1961."),
            A("Kdy byl na M\u011Bs\u00EDc vysl\u00E1n prvn\u00ED \u010Dlov\u011Bk?",
                new[] { "1969", "1957", "1961" }, 0,
                "Armstrong a Aldrin p\u0159ist\u00E1li na M\u011Bs\u00EDci 20. \u010Dervence 1969."),
            A("Kdy se rozpadl Sov\u011Btsk\u00FD svaz?",
                new[] { "1991", "1989", "1980" }, 0,
                "Rozpad SSSR roku 1991 znamenal konec studen\u00E9 v\u00E1lky."),
            A("Kdy vznikla berl\u00EDnsk\u00E1 ze\u010F?",
                new[] { "1961", "1945", "1975" }, 0,
                "Berl\u00EDnsk\u00E1 ze\u010F byla postavena roku 1961."),
            A("Co je NATO?",
                new[] { "Vojensk\u00E1 aliance z\u00E1padn\u00EDch st\u00E1t\u016F", "Obchodn\u00ED spole\u010Dnost", "V\u011Bdeck\u00E1 organizace" }, 0,
                "NATO vzniklo roku 1949 jako vojensk\u00E1 obrana z\u00E1padn\u00EDch st\u00E1t\u016F proti SSSR."),
            A("Kter\u00E1 zem\u011B m\u011Bla pod kontrolou v\u00FDchodn\u00ED Evropu b\u011Bhem studen\u00E9 v\u00E1lky?",
                new[] { "SSSR", "USA", "Velk\u00E1 Brit\u00E1nie" }, 0,
                "St\u00E1ty v\u00FDchodn\u00ED Evropy pat\u0159ily do sf\u00E9ry vlivu SSSR."),
            A("Co znamenala kub\u00E1nsk\u00E1 krize roku 1962?",
                new[] { "P\u0159\u00EDm\u00E9 ohro\u017Een\u00ED jadernou v\u00E1lkou", "Vznik \u010Ceskoslovenska", "Konec studen\u00E9 v\u00E1lky" }, 0,
                "Na Kub\u011B byly rozm\u00EDst\u011Bny s\u00F3v\u011Btsk\u00E9 jadern\u00E9 rakety a sv\u011Bt byl na pokraji atomov\u00E9 v\u00E1lky."),
            A("Co je tzv. v\u00FDchodn\u00ED blok?",
                new[] { "St\u00E1ty pod politick\u00FDm vlivem SSSR", "St\u00E1ty v Asii", "\u010Cleny NATO" }, 0,
                "Polsko, \u010Ceskoslovensko, Ma\u010Farsko a dal\u0161\u00ED st\u00E1ty pat\u0159ily do v\u00FDchodn\u00EDho bloku."),
            A("Kter\u00E1 ud\u00E1lost roku 1980 za\u010Dala novou f\u00E1zi studen\u00E9 v\u00E1lky?",
                new[] { "Sov\u011Btsk\u00FD vp\u00E1d do Afgh\u00E1nist\u00E1nu", "P\u00E1d berl\u00EDnsk\u00E9 zdi", "Vznik NATO" }, 0,
                "Sov\u011Btsk\u00FD vp\u00E1d do Afgh\u00E1nist\u00E1nu v roce 1979 znamenal dal\u0161\u00ED vyost\u0159en\u00ED."),
            A("Kdo byl posledn\u00EDm s\u00F3v\u011Btsk\u00FDm prezidentem?",
                new[] { "Michail Gorba\u010Dov", "Lenin", "Stalin" }, 0,
                "Gorba\u010Dov zavedl perestrojku a glasnost a roku 1991 \u0159\u00ED\u0161i rozpustil."),
        };
    }

    // ---- 8) cesko 1918-1993 --------------------------------------------

    public static LessonTopic Cesko()
    {
        return new LessonTopic(
            "\u010Cesko 1918\u20131993",
            "\u010Ceskoslovenska republika, komunismus a rozd\u011Blen\u00ED",
            "Tip: \u010Ceskoslovensko vzniklo 1918. Roku 1989 se zhroutil komunismus a roku 1993 se st\u00E1t rozd\u011Blil.",
            new[]
            {
                "Prvn\u00ED republika",
                "Druh\u00E1 republika a okupace",
                "Komunistick\u00FD p\u0159evrat",
                "Pra\u017Esk\u00E9 jaro",
                "Listopad 1989",
                "Rozd\u011Blen\u00ED \u010Ceskoslovenska",
            },
            new[]
            {
                "Prvn\u00ED republika (1918\u20131938) byla z\u00E1kladem demokratick\u00E9ho \u010Ceskoslovenska. Prezidentem byl Masaryk, pozd\u011Bji Bene\u0161.",
                "Roku 1938 \u010Ceskoslovensko ztratilo pohrani\u010D\u00ED, roku 1939 vznikl Protektor\u00E1t. N\u00E1sledky v\u00E1lky a okupace byly t\u011B\u017Ek\u00E9.",
                "Roku 1948 p\u0159evzali v zemi moc komunist\u00E9. Prezidentem byl Klement Gottwald. Lid\u00E9 byli pos\u00EDl\u00E1ni do v\u011Bzen\u00ED a \u017Eili ve strachu.",
                "Roku 1968 zah\u00E1jil Alexander Dub\u010Dek reformy \u2013 tzv. pra\u017Esk\u00E9 jaro. V srpnu 1968 vstoupila s\u00F3v\u011Btsk\u00E1 vojska a reformy skon\u010Dily.",
                "17. listopadu 1989 za\u010Dala sametov\u00E1 revoluce. Komunistick\u00E1 vl\u00E1da padla a prezidentem se stal V\u00E1clav Havel.",
                "1. ledna 1993 se \u010Ceskoslovensko rozd\u011Blilo na \u010Cesko a Slovensko.",
            },
            CeskoBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] CeskoBank()
    {
        return new QuizQuestion[]
        {
            A("Kter\u00FD prezident vl\u00E1dl v prvn\u00ED republice?",
                new[] { "Tom\u00E1\u0161 Garrigue Masaryk", "V\u00E1clav Havel", "Klement Gottwald" }, 0,
                "Masaryk byl prvn\u00EDm prezidentem (1918\u20131935), po n\u011Bm p\u0159evzal \u00FA\u0159ad Bene\u0161."),
            A("Kdy prob\u011Bhl komunistick\u00FD p\u0159evrat v \u010Ceskoslovensku?",
                new[] { "1948", "1968", "1989" }, 0,
                "Komunist\u00E9 p\u0159evzali moc v \u00FAnoru 1948."),
            A("Kdo za\u010Dal pra\u017Esk\u00E9 jaro roku 1968?",
                new[] { "Alexander Dub\u010Dek", "Klement Gottwald", "Jan Palach" }, 0,
                "Dub\u010Dek zah\u00E1jil reformy pra\u017Esk\u00E9ho jara, kter\u00E9 ukon\u010Dila s\u00F3v\u011Btsk\u00E1 okupace."),
            A("Kdy za\u010Dala sametov\u00E1 revoluce?",
                new[] { "17. listopadu 1989", "17. listopadu 1968", "17. listopadu 1948" }, 0,
                "Dne 17. listopadu 1989 za\u010Dal studentsk\u00FD protest a lid\u00E9 se shrom\u00E1\u017Edili na V\u00E1clavsk\u00E9m n\u00E1m\u011Bst\u00ED."),
            A("Kdo byl prvn\u00EDm prezidentem po roce 1989?",
                new[] { "V\u00E1clav Havel", "Gust\u00E1v Hus\u00E1k", "Anton\u00EDn Novotn\u00FD" }, 0,
                "V\u00E1clav Havel byl zvolen prezidentem v prosinci 1989."),
            A("Jak se rozd\u011Blilo \u010Ceskoslovensko?",
                new[] { "Na \u010Cesko a Slovensko roku 1993", "Na \u010Cesko a Moravu", "Na Prahu a Brno" }, 0,
                "K 1. lednu 1993 vznikly \u010Cesk\u00E1 republika a Slovensk\u00E1 republika."),
            A("Kdy bylo \u010Ceskoslovensko okupov\u00E1no s\u00F3v\u011Btsk\u00FDmi vojska?",
                new[] { "Srpen 1968", "\u00DAnor 1948", "Listopad 1989" }, 0,
                "Vojska Var\u0161avsk\u00E9 smlouvy vstoupila do \u010Ceskoslovenska v noci z 20. na 21. srpna 1968."),
            A("Co je akce Charta 77?",
                new[] { "Prohl\u00E1\u0161en\u00ED na obranu lidsk\u00FDch pr\u00E1v", "Hospod\u00E1\u0159sk\u00FD pl\u00E1n", "Z\u00E1kon o j\u00E1dru" }, 0,
                "Chartu 77 podepsali lid\u00E9, kte\u0159\u00ED se postavili za dodr\u017Eov\u00E1n\u00ED lidsk\u00FDch pr\u00E1v."),
            A("Kdy vznikla prvn\u00ED republika?",
                new[] { "1918", "1948", "1968" }, 0,
                "Prvn\u00ED republika vznikla 28. \u0159\u00EDjna 1918 a trvala do roku 1938."),
            A("Kdo se up\u00E1lil roku 1969 na protest proti okupaci?",
                new[] { "Jan Palach", "Jan Hus", "V\u00E1clav Havel" }, 0,
                "Jan Palach se up\u00E1lil 16. ledna 1969 na V\u00E1clavsk\u00E9m n\u00E1m\u011Bst\u00ED na protest proti s\u00F3v\u011Btsk\u00E9 okupaci."),
            A("Co byl proces s tzv. disidenty v 70. letech?",
                new[] { "Pron\u00E1sledov\u00E1n\u00ED lid\u00ED za nesouhlas s re\u017Eimem", "V\u011Bdeck\u00FD kongres", "Politick\u00E1 reforma" }, 0,
                "Disidenti jako Havel \u010Di Pato\u010Dka byli pos\u00EDl\u00E1ni do v\u011Bzen\u00ED za kritiku vl\u00E1dy."),
            A("Kter\u00FD rok je pova\u017Eov\u00E1n za konec komunismu v \u010Ceskoslovensku?",
                new[] { "1989", "1968", "1993" }, 0,
                "Listopadov\u00E1 revoluce 1989 ukon\u010Dila komunistick\u00FD re\u017Eim."),
            A("Kdo byl posledn\u00EDm komunistick\u00FDm prezidentem?",
                new[] { "Gust\u00E1v Hus\u00E1k", "V\u00E1clav Havel", "Klement Gottwald" }, 0,
                "Gust\u00E1v Hus\u00E1k vl\u00E1dl v letech 1975\u20131989 a byl symbolem normalizace."),
        };
    }

    // ---- 9) Kultura a vynalezy -----------------------------------------

    public static LessonTopic Kultura()
    {
        return new LessonTopic(
            "Kultura a vyn\u00E1lezy",
            "P\u00EDsmo, knihtisk, stroje a um\u011Bn\u00ED v pr\u016Fb\u011Bhu d\u011Bjin",
            "Tip: d\u011Bjiny pozn\u00E1v\u00E1me i podle knih, obraz\u016F a vyn\u00E1lez\u016F \u2013 ka\u017Ed\u00E1 doba p\u0159inesla n\u011Bco nov\u00E9ho.",
            new[]
            {
                "P\u00EDsmo",
                "Knihtisk a knihy",
                "Vyn\u00E1lezy",
                "Um\u011Bn\u00ED a architektura",
                "Hudba",
                "V\u011Bda",
            },
            new[]
            {
                "P\u00EDsmo vzniklo asi 3000 let p\u0159. n. l. v Mezopot\u00E1mii. D\u00EDky n\u011Bmu m\u00E1me dnes zpr\u00E1vy o star\u00FDch panovn\u00EDc\u00EDch.",
                "Gutenberg vynalezl knihtisk kolem roku 1450. Knihy se za\u010Daly tisknout a v\u011Bd\u011Bn\u00ED se \u0161\u00ED\u0159ilo rychleji.",
                "Kolo, parn\u00ED stroj, \u017E\u00E1rovka, telefon, letadlo. Ka\u017Ed\u00FD vyn\u00E1lez zm\u011Bnil \u017Eivot lid\u00ED.",
                "Gotick\u00E9 katedr\u00E1ly, renesan\u010Dn\u00ED pal\u00E1ce, barokn\u00ED kostely. Um\u011Bn\u00ED ukazuje, jak lid\u00E9 vid\u011Bli sv\u011Bt.",
                "Hudba se vyv\u00EDjela od gregori\u00E1nsk\u00E9ho chor\u00E1lu po klasicismus (Mozart, Beethoven).",
                "V\u011Bda se vyv\u00EDjela od astronomie a matematiky a\u017E po fyziku a chemii. Pokusy pomohly pochopit sv\u011Bt.",
            },
            KulturaBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] KulturaBank()
    {
        return new QuizQuestion[]
        {
            A("Kdo vynalezl knihtisk?",
                new[] { "Johannes Gutenberg", "Leonardo da Vinci", "Isaac Newton" }, 0,
                "Gutenberg vynalezl knihtisk kolem roku 1450 v N\u011Bmecku."),
            A("Kdy vzniklo p\u00EDsmo?",
                new[] { "Asi 3000 let p\u0159. n. l.", "Roku 1492", "Ve st\u0159edov\u011Bku" }, 0,
                "Nejstar\u0161\u00ED p\u00EDsma vznikla v Mezopot\u00E1mii asi 3000 let p\u0159ed na\u0161\u00EDm letopo\u010Dtem."),
            A("Kdo namaloval Mona Lisu?",
                new[] { "Leonardo da Vinci", "Mikul\u00E1\u0161 Kopern\u00EDk", "Mozart" }, 0,
                "Mona Lisa vznikla kolem roku 1503 a jej\u00EDm autorem je Leonardo da Vinci."),
            A("Kter\u00FD hudebn\u00ED skladatel pat\u0159\u00ED do klasicismu?",
                new[] { "Wolfgang Amadeus Mozart", "Johann Sebastian Bach", "Karel Gott" }, 0,
                "Mozart, Haydn a Beethoven tvo\u0159ili v dob\u011B klasicismu."),
            A("Kter\u00FD vyn\u00E1lez z\u00E1sadn\u011B zm\u011Bnil dopravu na za\u010D\u00E1tku 19. stolet\u00ED?",
                new[] { "Parn\u00ED stroj", "Televize", "Po\u010D\u00EDta\u010D" }, 0,
                "Parn\u00ED stroj poh\u00E1n\u011Bl vlaky a lod\u011B \u2013 revoluci dopravy."),
            A("Co je gotick\u00FD sloh typick\u00FD?",
                new[] { "Vysok\u00E9 katedr\u00E1ly s lomen\u00FDmi oblouky", "Kopule", "Drev\u011Bn\u00E9 ch\u00FD\u0161e" }, 0,
                "Gotika stav\u011Bla vysok\u00E9 katedr\u00E1ly, jako je sv. V\u00EDt v Praze."),
            A("Kdo vyslovil heliocentrick\u00FD n\u00E1zor?",
                new[] { "Mikul\u00E1\u0161 Kopern\u00EDk", "Galileo Galilei", "Isaac Newton" }, 0,
                "Kopern\u00EDk tvrdil, \u017Ee Zemi ob\u00EDh\u00E1 Slunce."),
            A("Kdo vynalezl \u017E\u00E1rovku?",
                new[] { "Thomas Edison", "James Watt", "Alexander Bell" }, 0,
                "Edison zdokonalil \u017E\u00E1rovku roku 1879."),
            A("Kde vznikla prvn\u00ED univerzita v \u010Cech\u00E1ch?",
                new[] { "V Praze", "V Brn\u011B", "V Olomouci" }, 0,
                "Karel IV. zalo\u017Eil pra\u017Eskou univerzitu roku 1348."),
            A("Co je to renesance?",
                new[] { "Obdob\u00ED n\u00E1vratu k antick\u00E9mu um\u011Bn\u00ED", "Gotick\u00E1 doba", "St\u0159edov\u011Bk\u00E9 vojensk\u00E9 t\u00E1bory" }, 0,
                "Renesance znamen\u00E1 obnovu \u2013 um\u011Blci se inspirovali antick\u00FDm \u0159eckem a \u0159\u00EDmem."),
            A("Kdo byl prvn\u00ED \u010Desk\u00FD spisovatel, kter\u00FD psal v \u010De\u0161tin\u011B?",
                new[] { "Jan Hus", "Karel \u010Capek", "Bo\u017Eena N\u011Bmcov\u00E1" }, 0,
                "Jan Hus psal v \u010De\u0161tin\u011B a pomohl rozvoji spisovn\u00E9 \u010De\u0161tin\u011B."),
            A("Kter\u00FD vyn\u00E1lez umo\u017Enil l\u00E9tat?",
                new[] { "Letadlo brat\u0159\u00ED Wright\u016F", "Telefon", "Radar" }, 0,
                "Brat\u0159\u00ED Wrightov\u00E9 poprv\u00E9 let\u011Bli motorov\u00FDm letadlem roku 1903."),
            A("Co znamen\u00E1 baroko?",
                new[] { "Um\u011Bleck\u00FD styl 17. a 18. stolet\u00ED s bohatou v\u00FDzdobou", "Staro\u0159eck\u00E9 divadlo", "Knihtisk" }, 0,
                "Baroko je zdobn\u00FD styl, jeho\u017E typick\u00FDmi stavbami jsou kostely a z\u00E1mky."),
        };
    }
}
