using System;
using System.Collections.Generic;

/// <summary>
/// Postupne priklady pro okruhy dejepisu. Kazdy priklad ma zadani a kroky -
/// casova osa, priciny, dusledky - takze se k odpovedi jde krok za krokem.
/// </summary>
public static class HistoryStepContent
{
    private static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }

    public static Dictionary<string, StepBank> Build(Dictionary<string, StepBank> banks)
    {
        banks["Prav\u011Bk"] = Pravek();
        banks["Starov\u011Bk"] = Starovek();
        banks["St\u0159edov\u011Bk"] = Stredovek();
        banks["Novov\u011Bk"] = Novovek();
        banks["1. sv\u011Btov\u00E1 v\u00E1lka"] = PrvniValka();
        banks["2. sv\u011Btov\u00E1 v\u00E1lka"] = DruhaValka();
        banks["Studen\u00E1 v\u00E1lka"] = StudenaValka();
        banks["\u010Cesko 1918\u20131993"] = Cesko();
        banks["Kultura a vyn\u00E1lezy"] = Kultura();
        return banks;
    }

    private static StepBank Pravek()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Neolitick\u00E1 revoluce", "Zad\u00E1n\u00ED: zm\u011Bna \u017Eivota v prav\u011Bku",
                "Lid\u00E9 se usadili a za\u010Dali p\u011Bstovat plodiny",
                new[]
                {
                    "Nejd\u0159\u00EDv byli lovci",
                    "P\u0159i\u0161lo zem\u011Bd\u011Blstv\u00ED",
                    "Vznikly vesnice",
                },
                new[]
                {
                    "V dobe kamenn\u00E9 lid\u00E9 lovili a sb\u00EDrali, \u010Dasto se st\u011Bhovali.",
                    "Asi 10 000 let p\u0159. n. l. za\u010Dali lid\u00E9 p\u011Bstovat rostliny a chovat zv\u00ED\u0159ata.",
                    "Usadili se na jednom m\u00EDst\u011B a vznikly prvn\u00ED vesnice a hrn\u010D\u00ED\u0159stv\u00ED.",
                }),
            Ex("Doba bronzov\u00E1 a \u017Eelezn\u00E1", "Zad\u00E1n\u00ED: podle \u010Deho d\u011Bl\u00EDme prav\u011Bk",
                "Podle materi\u00E1lu n\u00E1stroj\u016F",
                new[]
                {
                    "K\u00E1men",
                    "Bronz",
                    "\u017Delezo",
                },
                new[]
                {
                    "Nejstar\u0161\u00ED n\u00E1stroje byly z kamene - doba kamenn\u00E1.",
                    "Pozd\u011Bji lid\u00E9 tavili m\u011B\u010F a c\u00EDn a vyrab\u011Bli bronz - doba bronzov\u00E1.",
                    "\u017Delezo bylo tvrd\u0161\u00ED a dostupn\u011Bj\u0161\u00ED - doba \u017Eelezn\u00E1.",
                }),
            Ex("Keltov\u00E9 v Evrop\u011B", "Zad\u00E1n\u00ED: kdo \u017Eil v dobe \u017Eelezn\u00E9",
                "Keltov\u00E9, Germ\u00E1ni a Slovan\u00E9",
                new[]
                {
                    "Doba \u017Eelezn\u00E1",
                    "Kmeny",
                    "Na\u0161e \u00FAzem\u00ED",
                },
                new[]
                {
                    "V dobe \u017Eelezn\u00E9 se v Evrop\u011B objevily nov\u00E9 kmeny.",
                    "Byli to Keltov\u00E9, Germ\u00E1ni a Slovan\u00E9.",
                    "Slovan\u00E9 pozd\u011Bji ob\u00FDvali na\u0161e \u00FAzem\u00ED - jsou p\u0159edky \u010Cech\u016F.",
                }),
        });
    }

    private static StepBank Starovek()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Egypt u Nilu", "Zad\u00E1n\u00ED: pro\u010D vznikl Egypt pr\u00E1v\u011B u Nilu",
                "Nil dal vodu i \u00FArodnou p\u016Fdu",
                new[]
                {
                    "Poloha",
                    "\u0158eka",
                    "Z\u00E1plavy",
                },
                new[]
                {
                    "Egypt le\u017E\u00ED v pou\u0161ti, kde je vody m\u00E1lo.",
                    "Nil je velk\u00E1 \u0159eka, kter\u00E1 prot\u00E9k\u00E1 celou zem\u00ED.",
                    "Ka\u017Ed\u00FD rok se Nil rozlil - p\u0159inesl vodu a \u00FArodnou p\u016Fdu, tak\u017Ee se u n\u011Bj dalo p\u011Bstovat.",
                }),
            Ex("Ath\u00E9ny a demokracie", "Zad\u00E1n\u00ED: jak vznikla demokracie",
                "Ob\u010Dan\u00E9 rozhodovali na sn\u011Bmu",
                new[]
                {
                    "Poli\u0161",
                    "Sn\u011Bm",
                    "Hlasov\u00E1n\u00ED",
                },
                new[]
                {
                    "\u0158eck\u00E9 m\u011Bsto se naz\u00FDvalo polis - nap\u0159\u00EDklad Ath\u00E9ny.",
                    "Svobodn\u00ED ob\u010Dan\u00E9 se sch\u00E1zeli na sn\u011Bmu.",
                    "Na sn\u011Bmu hlasovali o z\u00E1konech a v\u00E1lce - tak vznikla demokracie.",
                }),
            Ex("\u0158\u00EDmsk\u00E1 \u0159\u00ED\u0161e", "Zad\u00E1n\u00ED: \u010D\u00EDm byl \u0159\u00EDm",
                "Nejd\u0159\u00EDv republika, pozd\u011Bji c\u00EDsa\u0159stv\u00ED",
                new[]
                {
                    "Vznik",
                    "Republika",
                    "C\u00EDsa\u0159stv\u00ED",
                },
                new[]
                {
                    "\u0158\u00EDm vznikl v 8. stolet\u00ED p\u0159. n. l. v It\u00E1lii.",
                    "Od 6. stolet\u00ED p\u0159. n. l. byl \u0159\u00EDm republikou - vl\u00E1dli volen\u00ED \u00FA\u0159edn\u00EDci.",
                    "Za Augusta se z republiky stalo c\u00EDsa\u0159stv\u00ED, kter\u00E9 ovl\u00E1dlo cel\u00FD St\u0159edozemn\u00ED.",
                }),
        });
    }

    private static StepBank Stredovek()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Feudalismus", "Zad\u00E1n\u00ED: jak fungovala spole\u010Dnost",
                "P\u016Fda v\u00FDm\u011Bnou za slu\u017Ebu",
                new[]
                {
                    "Panovn\u00EDk",
                    "\u0160lechta",
                    "Sedl\u00E1ci",
                },
                new[]
                {
                    "Panovn\u00EDk vlastnil celou zemi a rozd\u011Bloval ji.",
                    "\u0160lechtici dostali p\u016Fdu v\u00FDm\u011Bnou za v\u011Brnost a vojenskou slu\u017Ebu.",
                    "Na pansk\u00E9 p\u016Fd\u011B pracovali sedl\u00E1ci, kte\u0159\u00ED odv\u00E1d\u011Bli d\u00E1vky p\u00E1novi.",
                }),
            Ex("Karel IV.", "Zad\u00E1n\u00ED: co Karel IV. zalo\u017Eil",
                "Univerzitu v Praze a Karl\u016Fv most",
                new[]
                {
                    "Kr\u00E1l",
                    "Univerzita",
                    "Stavby",
                },
                new[]
                {
                    "Karel IV. byl \u010Desk\u00FD kr\u00E1l a \u0159\u00EDmsk\u00FD c\u00EDsa\u0159.",
                    "Roku 1348 zalo\u017Eil v Praze univerzitu - prvn\u00ED ve st\u0159edn\u00ED Evrop\u011B.",
                    "Nechal postavit Karl\u016Fv most a Nov\u00E9 M\u011Bsto pra\u017Esk\u00E9.",
                }),
            Ex("Husitsk\u00E9 v\u00E1lky", "Zad\u00E1n\u00ED: jak za\u010Daly a skon\u010Dily",
                "1419\u20131434",
                new[]
                {
                    "Jan Hus",
                    "Up\u00E1len\u00ED",
                    "V\u00E1lky",
                },
                new[]
                {
                    "Jan Hus kritizoval c\u00EDrkev a \u017E\u00E1dal n\u00E1pravu.",
                    "Roku 1415 ho up\u00E1lili v Kostnici - jeho p\u0159\u00EDznivci se bou\u0159ili.",
                    "Husitsk\u00E9 v\u00E1lky trvaly 1419\u20131434 a skon\u010Dily u Lipan.",
                }),
        });
    }

    private static StepBank Novovek()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Objeven\u00ED Ameriky", "Zad\u00E1n\u00ED: pro\u010D plul Kolumbus na z\u00E1pad",
                "Hledal cestu do Indie",
                new[]
                {
                    "Obchod",
                    "Cesta",
                    "Objev",
                },
                new[]
                {
                    "Evropan\u00E9 cht\u011Bli obchodovat s Indi\u00ED - ko\u0159en\u00ED a zlato.",
                    "Suchozemsk\u00E1 cesta byla nebezpe\u010Dn\u00E1, proto hledali cestu po mo\u0159i.",
                    "Kolumbus plul na z\u00E1pad a roku 1492 dorazil k Americe, o n\u00ED\u017E si myslel, \u017Ee je Indie.",
                }),
            Ex("Reformace", "Zad\u00E1n\u00ED: co kritizoval Martin Luther",
                "Prod\u00E1v\u00E1n\u00ED odpustk\u016F",
                new[]
                {
                    "C\u00EDrkve",
                    "Odpustky",
                    "Protestanti",
                },
                new[]
                {
                    "C\u00EDrkve byla bohat\u00E1 a m\u011Bla velk\u00FD vliv.",
                    "Prod\u00E1vala odpustky - lid\u00E9 platili za odpu\u0161t\u011Bn\u00ED h\u0159\u00EDch\u016F.",
                    "Luther roku 1517 proti tomu protestoval a vznikly protestantsk\u00E9 c\u00EDrkve.",
                }),
            Ex("Pr\u016Fmyslov\u00E1 revoluce", "Zad\u00E1n\u00ED: co se zm\u011Bnilo ve v\u00FDrob\u011B",
                "Stroje nahradily ru\u010Dn\u00ED pr\u00E1ci",
                new[]
                {
                    "Parn\u00ED stroj",
                    "Tov\u00E1rny",
                    "M\u011Bsta",
                },
                new[]
                {
                    "James Watt zdokonalil parn\u00ED stroj - zdroj energie pro stroje.",
                    "Vznikly tov\u00E1rny, kde u stroj\u016F pracovalo mnoho lid\u00ED.",
                    "Lid\u00E9 se st\u011Bhovali z vesnic do m\u011Bst za prac\u00ED.",
                }),
        });
    }

    private static StepBank PrvniValka()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Cesta k v\u00E1lce", "Zad\u00E1n\u00ED: jak za\u010Dala 1. sv\u011Btov\u00E1 v\u00E1lka",
                "Atent\u00E1t v Sarajevu",
                new[]
                {
                    "Nap\u011Bt\u00ED",
                    "Sarajevo",
                    "Vyhl\u00E1\u0161en\u00ED",
                },
                new[]
                {
                    "Mocnosti soupe\u0159ily a zbrojily - ka\u017Ed\u00E1 m\u011Bla spojence.",
                    "28. \u010Dervna 1914 zabil Princip v Sarajevu arciv\u00E9vodu Franti\u0161ka Ferdinanda.",
                    "Rakousko-Uhersko vyhl\u00E1silo v\u00E1lku Srbsku a spojenci se p\u0159ipojili.",
                }),
            Ex("Z\u00E1kopov\u00E1 v\u00E1lka", "Zad\u00E1n\u00ED: pro\u010D se bojovalo v z\u00E1kopech",
                "Fronta se nehnula",
                new[]
                {
                    "Fronta",
                    "Z\u00E1kopy",
                    "Bl\u00E1to",
                },
                new[]
                {
                    "Vojska se st\u0159etla na z\u00E1padn\u00ED front\u011B ve Francii.",
                    "Ob\u011B strany si vykopaly z\u00E1kopy s d\u011Blost\u0159electvem a ostnat\u00FDm dr\u00E1tem.",
                    "Ani jedna strana nedok\u00E1zala prorazit - voj\u00E1ci \u017Eili m\u011Bs\u00EDce v bl\u00E1t\u011B.",
                }),
            Ex("Vznik \u010Ceskoslovenska", "Zad\u00E1n\u00ED: kdy a jak vzniklo",
                "28. \u0159\u00EDjna 1918",
                new[]
                {
                    "Odboj",
                    "Rok 1918",
                    "Prezident",
                },
                new[]
                {
                    "Masaryk, Bene\u0161 a \u0160tef\u00E1nik vedli odboj v zahrani\u010D\u00ED.",
                    "Rakousko-Uhersko se rozpadalo a 28. \u0159\u00EDjna 1918 vzniklo \u010Ceskoslovensko.",
                    "Masaryk se stal prvn\u00EDm prezidentem nov\u00E9 republiky.",
                }),
        });
    }

    private static StepBank DruhaValka()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Vp\u00E1d do Polska", "Zad\u00E1n\u00ED: jak za\u010Dala 2. sv\u011Btov\u00E1 v\u00E1lka",
                "1. z\u00E1\u0159\u00ED 1939",
                new[]
                {
                    "Hitler",
                    "Polsko",
                    "Spojenci",
                },
                new[]
                {
                    "Po 1. sv\u011Btov\u00E9 v\u00E1lce byla n\u011Bmeck\u00E1 ekonomika v krizi a Hitler sliboval moc.",
                    "1. z\u00E1\u0159\u00ED 1939 napadlo N\u011Bmecko Polsko.",
                    "Brit\u00E1nie a Francie vyhl\u00E1sily N\u011Bmecku v\u00E1lku - za\u010Dala 2. sv\u011Btov\u00E1 v\u00E1lka.",
                }),
            Ex("Mnichovsk\u00E1 dohoda", "Zad\u00E1n\u00ED: co se stalo roku 1938",
                "\u010Ceskoslovensko ztratilo pohrani\u010D\u00ED",
                new[]
                {
                    "Dohoda",
                    "Pohrani\u010D\u00ED",
                    "D\u016Fsledek",
                },
                new[]
                {
                    "V Mnichov\u011B se se\u0161ly N\u011Bmecko, It\u00E1lie, Brit\u00E1nie a Francie - bez \u010Ceskoslovenska.",
                    "Dohodly se, \u017Ee \u010Ceskoslovensko vyd\u00E1 pohrani\u010D\u00ED N\u011Bmecku.",
                    "Zem\u011B ztratila opevn\u011Bn\u00ED a roku 1939 vznikl Protektor\u00E1t.",
                }),
            Ex("Konec v\u00E1lky", "Zad\u00E1n\u00ED: kdy skon\u010Dila v Evrop\u011B",
                "Kapitulac\u00ED N\u011Bmecka v kv\u011Btnu 1945",
                new[]
                {
                    "Fronty",
                    "Praha",
                    "Kapitulace",
                },
                new[]
                {
                    "Sov\u011Btsk\u00E1 a spojeneck\u00E1 vojska postupovala do N\u011Bmecka.",
                    "Praha byla osvobozena 9. kv\u011Btna 1945.",
                    "N\u011Bmecko kapitulovalo 8. kv\u011Btna 1945 - v Evrop\u011B v\u00E1lka skon\u010Dila.",
                }),
        });
    }

    private static StepBank StudenaValka()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Rozd\u011Blen\u00FD sv\u011Bt", "Zad\u00E1n\u00ED: jak vznikl v\u00FDchodn\u00ED a z\u00E1padn\u00ED blok",
                "P\u0159\u00ED\u010Dinou bylo soupe\u0159en\u00ED USA a SSSR",
                new[]
                {
                    "Po v\u00E1lce",
                    "Dva bloky",
                    "\u017Delezn\u00E1 opona",
                },
                new[]
                {
                    "Po 2. sv\u011Btov\u00E9 v\u00E1lce se sv\u011Bt rozd\u011Blil na sf\u00E9ry vlivu.",
                    "Z\u00E1padn\u00ED blok vedl USA, v\u00FDchodn\u00ED blok SSSR.",
                    "Hranici mezi nimi se \u0159\u00EDkalo \u017Eelezn\u00E1 opona - lid\u00E9 nemohli voln\u011B cestovat.",
                }),
            Ex("Vesm\u00EDrn\u00FD z\u00E1vod", "Zad\u00E1n\u00ED: kdo byl prvn\u00ED ve vesm\u00EDru",
                "Sputnik a Gagarin",
                new[]
                {
                    "Dru\u017Eice",
                    "Gagarin",
                    "M\u011Bs\u00EDc",
                },
                new[]
                {
                    "Roku 1957 vypustil SSSR prvn\u00ED dru\u017Eici Sputnik.",
                    "Roku 1961 let\u011Bl Jurij Gagarin jako prvn\u00ED \u010Dlov\u011Bk do vesm\u00EDru.",
                    "USA odpov\u011Bd\u011Bly roku 1969 p\u0159ist\u00E1n\u00EDm na M\u011Bs\u00EDc.",
                }),
            Ex("P\u00E1d berl\u00EDnsk\u00E9 zdi", "Zad\u00E1n\u00ED: kdy padla ze\u010F",
                "9. listopadu 1989",
                new[]
                {
                    "Ze\u010F",
                    "Protesty",
                    "P\u00E1d",
                },
                new[]
                {
                    "Berl\u00EDnsk\u00E1 ze\u010F byla postavena roku 1961 a rozd\u011Blila m\u011Bsto.",
                    "V 80. letech lid\u00E9 v\u00FDchodn\u00EDho bloku protestovali za svobodu.",
                    "Ze\u010F padla 9. listopadu 1989 - za\u010D\u00E1tek konce studen\u00E9 v\u00E1lky.",
                }),
        });
    }

    private static StepBank Cesko()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Komunistick\u00FD p\u0159evrat", "Zad\u00E1n\u00ED: kdy komunist\u00E9 p\u0159evzali moc",
                "\u00DAnor 1948",
                new[]
                {
                    "Po v\u00E1lce",
                    "Volby",
                    "P\u0159evrat",
                },
                new[]
                {
                    "Po 2. sv\u011Btov\u00E9 v\u00E1lce bylo \u010Ceskoslovensko obnoveno jako demokracie.",
                    "Komunist\u00E9 ziskali vliv a v \u00FAnoru 1948 obsadili vl\u00E1du.",
                    "Prezidentem se stal Klement Gottwald - za\u010Dala komunistick\u00E1 vl\u00E1da.",
                }),
            Ex("Pra\u017Esk\u00E9 jaro", "Zad\u00E1n\u00ED: co se stalo roku 1968",
                "Reformy skon\u010Dily okupac\u00ED",
                new[]
                {
                    "Dub\u010Dek",
                    "Reformy",
                    "Okupace",
                },
                new[]
                {
                    "Alexander Dub\u010Dek zah\u00E1jil reformy - pra\u017Esk\u00E9 jaro.",
                    "Lid\u00E9 cht\u011Bli v\u011Bt\u0161\u00ED svobodu a reformy.",
                    "V srpnu 1968 vstoupila s\u00F3v\u011Btsk\u00E1 vojska a reformy skon\u010Dily.",
                }),
            Ex("Sametov\u00E1 revoluce", "Zad\u00E1n\u00ED: jak padla komunistick\u00E1 vl\u00E1da",
                "Listopad 1989",
                new[]
                {
                    "Protest",
                    "St\u00E1vka",
                    "Nov\u00FD prezident",
                },
                new[]
                {
                    "17. listopadu 1989 vy\u0161li studenti na protest proti re\u017Eimu.",
                    "Lid\u00E9 se p\u0159idali a za\u010Dala gener\u00E1ln\u00ED st\u00E1vka.",
                    "Vl\u00E1da padla a prezidentem se stal V\u00E1clav Havel.",
                }),
        });
    }

    private static StepBank Kultura()
    {
        return new StepBank("Krok za krokem", new[]
        {
            Ex("Knihtisk", "Zad\u00E1n\u00ED: jak se \u0161\u00ED\u0159ily knihy",
                "Gutenberg a knihtisk",
                new[]
                {
                    "Opisov\u00E1n\u00ED",
                    "Knihtisk",
                    "Knihy",
                },
                new[]
                {
                    "Ve st\u0159edov\u011Bku mnichov\u00E9 opisovali knihy ru\u010Dn\u011B - bylo to drah\u00E9 a pomal\u00E9.",
                    "Kolem roku 1450 vynalezl Johannes Gutenberg knihtisk.",
                    "Knihy se za\u010Daly tisknout a v\u011Bd\u011Bn\u00ED se \u0161\u00ED\u0159ilo rychleji.",
                }),
            Ex("Renesance", "Zad\u00E1n\u00ED: \u010D\u00EDm se inspirovali renesan\u010Dn\u00ED um\u011Blci",
                "Antick\u00FDm \u0159eckem a \u0159\u00EDmem",
                new[]
                {
                    "N\u00E1vrat",
                    "Leonardo",
                    "Architektura",
                },
                new[]
                {
                    "Renesance znamen\u00E1 obnovu - um\u011Blci se vraceli k antice.",
                    "Leonardo da Vinci maloval Mona Lisu a zkoumal lidsk\u00E9 t\u011Blo.",
                    "Stav\u011Bly se pal\u00E1ce s kupolemi a sloupy jako v antick\u00E9m \u0159\u00EDm\u011B.",
                }),
            Ex("Vyn\u00E1lez \u017E\u00E1rovky", "Zad\u00E1n\u00ED: kdo zdokonalil \u017E\u00E1rovku",
                "Thomas Edison",
                new[]
                {
                    "Sv\u011Btlo",
                    "Edison",
                    "Zm\u011Bna",
                },
                new[]
                {
                    "Lid\u00E9 sv\u00EDtili sv\u00ED\u010Dkami a petrolejov\u00FDmi lampami.",
                    "Thomas Edison roku 1879 zdokonalil \u017E\u00E1rovku s vl\u00E1knem.",
                    "Dom\u00E1cnosti i ulice se osv\u011Btlovaly elekt\u0159inou.",
                }),
        });
    }
}
