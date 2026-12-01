using System;
using System.Drawing;

/// <summary>
/// Ucebni obsah ceskeho jazyka pro 9. tridu. Kazda metoda vraci jeden okruh:
/// karticky s pravidly a banku otazek s vysvetlenim.
/// </summary>
public static class CzechLessons
{
    // ---- pomocky pro kratky zapis otazek --------------------------------

    /// <summary>Otazka se tremi odpovedmi, spravna je prvni (pred zamichanim).</summary>
    private static QuizQuestion Q(string prompt, string[] options, string explain)
    {
        return new QuizQuestion(prompt, options, 0, explain);
    }

    // ---- 1) Pravopis i/y -----------------------------------------------

    public static LessonTopic Pravopis()
    {
        return new LessonTopic(
            "Pravopis i/y",
            "Pravidla i/y a kr\u00E1tk\u00FD test s vysv\u011Btlen\u00EDm ka\u017Ed\u00E9 odpov\u011Bdi",
            "Tip: pravopis i/y je o tom, co stoj\u00ED p\u0159ed i/y a o tvaru slova. V testu ti ka\u017Ed\u00E1 odpov\u011B\u010F \u0159ekne, pro\u010D je spr\u00E1vn\u011B \u010Di ne.",
            new[]
            {
                "O co jde",
                "Tvrd\u00E9 souhl\u00E1sky",
                "M\u011Bkk\u00E9 souhl\u00E1sky",
                "Koncovky podstatn\u00FDch jmen",
                "Shoda podm\u011Btu s p\u0159\u00EDsudkem",
                "Vyjmenovan\u00E1 slova",
            },
            new[]
            {
                "i/y se p\u00ED\u0161e podle toho, kde ve slov\u011B stoj\u00ED a o jak\u00FD slovn\u00ED druh jde.",
                "Po tvrd\u00FDch souhl\u00E1sk\u00E1ch h, ch, k, r, d, t, n se p\u00ED\u0161e y (nap\u0159. hrad, chytat, ruka, d\u016Fm).",
                "Po m\u011Bkk\u00FDch souhl\u00E1sk\u00E1ch \u017E, \u0161, \u010D, \u0159, c, j, \u010F, \u0165, \u0148 se p\u00ED\u0161e i (nap\u0159. \u017Eidle, \u0161\u00EDt, \u010Dty\u0159i).",
                "V koncovk\u00E1ch podstatn\u00FDch jmen se i/y \u0159\u00EDd\u00ED koncovkou vzoru (p\u00E1ni, stroje, r\u016F\u017Ee).",
                "Shoda podm\u011Btu s p\u0159\u00EDsudkem: jeden podm\u011Bt = i, v\u00EDce podm\u011Bt\u016F a mu\u017Esk\u00FD rod = y.",
                "U vyjmenovan\u00FDch slov po b, f, l, m, p, s, v, z se p\u00ED\u0161e y (nap\u0159. byt, fyzika, lyska).",
            },
            PravopisBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    /// <summary>Banka otazek k pravopisu i/y.</summary>
    public static QuizQuestion[] PravopisBank()
    {
        return new QuizQuestion[]
        {
            Q("Ve slov\u011B \u201Ehrad\u201C se p\u00ED\u0161e tvrd\u00E9 y. Pro\u010D?",
                new[] { "Po souhl\u00E1sce h se p\u00ED\u0161e y", "Jde o v\u00FDjimku", "Je to sloveso" },
                "Po tvrd\u00FDch souhl\u00E1sk\u00E1ch (h, ch, k, r, d, t, n) se p\u00ED\u0161e y."),
            Q("Ve slov\u011B \u201E\u017Eidle\u201C je m\u011Bkk\u00E9 i. Pro\u010D?",
                new[] { "Po \u017E se p\u00ED\u0161e i", "Po \u017E se p\u00ED\u0161e y", "Je to podstatn\u00E9 jm\u00E9no \u017Eensk\u00E9ho rodu" },
                "Po m\u011Bkk\u00FDch souhl\u00E1sk\u00E1ch (\u017E, \u0161, \u010D, \u0159, c, j) se p\u00ED\u0161e i."),
            Q("Ve v\u011Bt\u011B \u201EP\u00E1ni \u0161li dom\u016F\u201C je i. Pro\u010D?",
                new[] { "\u017Divotn\u00FD mu\u017Esk\u00FD rod a vzor p\u00E1n", "Jde o v\u00FDjimku", "Proto\u017Ee je to \u010D\u00EDslovka" },
                "Podstatn\u00E9 jm\u00E9no p\u00E1n m\u00E1 v 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla koncovku -i (p\u00E1ni)."),
            Q("Ve slov\u011B \u201Evoz\u00EDm\u201C je \u00ED. Pro\u010D?",
                new[] { "Je to 4. slovesn\u00E1 t\u0159\u00EDda (pros\u00ED)", "Jde o 1. slovesnou t\u0159\u00EDdu", "Je to ciz\u00ED slovo" },
                "Sloveso vozit pat\u0159\u00ED do 4. slovesn\u00E9 t\u0159\u00EDdy, jej\u00EDm vzorem je prosit - pros\u00ED."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y? (1)",
                new[] { "\u017DENY \u0161ly do obchodu.", "\u017DENY \u0161li do obchodu.", "\u017DENA \u0161li do obchodu." },
                "Podm\u011Bt \u017Eeny je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku -y (\u0161ly)."),
            Q("Ve slov\u011B \u201Ebych\u201C se p\u00ED\u0161e y. Pro\u010D?",
                new[] { "Jde o tvrd\u00E9 y v tvaru slovesa b\u00FDt", "Jde o v\u00FDjimku", "Po b se p\u00ED\u0161e y" },
                "Sloveso b\u00FDt m\u00E1 v kondicion\u00E1lu tvary bych, bys, by - psan\u00FD s y."),
            Q("Kter\u00E1 souhl\u00E1ska je m\u011Bkk\u00E1?",
                new[] { "\u010D", "h", "k" },
                "\u010D je m\u011Bkk\u00E1 souhl\u00E1ska - po n\u00ED se p\u00ED\u0161e i. H a k jsou naopak tvrd\u00E9."),
            Q("Ve slov\u011B \u201Ekluka\u201C a \u201Ekluci\u201C - v kter\u00E9m je m\u011Bkk\u00E9 i?",
                new[] { "V \u201Ekluci\u201C", "V \u201Ekluka\u201C", "V obou" },
                "Kluk je \u017Eivotn\u00FD mu\u017Esk\u00FD rod. V 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku -i (kluci)."),
            Q("Ve slov\u011B \u201Eryba\u201C je y. Pro\u010D?",
                new[] { "R je tvrd\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e y", "Po r se p\u00ED\u0161e i", "Jde o v\u00FDjimku" },
                "R je tvrd\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e y."),
            Q("Ve slov\u011B \u201E\u0159\u00EDkat\u201C je \u00ED. Pro\u010D?",
                new[] { "\u0158 je m\u011Bkk\u00E1 souhl\u00E1ska", "\u0158 je tvrd\u00E1 souhl\u00E1ska", "Jde o vyjmenovan\u00E9 slovo" },
                "\u0158 pat\u0159\u00ED mezi m\u011Bkk\u00E9 souhl\u00E1sky, po n\u00ED se p\u00ED\u0161e i/\u00ED."),
            Q("Ve slov\u011B \u201Ev\u00FDjimka\u201C je y po v. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po v", "Jde o p\u00E1dovou koncovku", "Po v se v\u017Edy p\u00ED\u0161e y" },
                "Po v se y p\u00ED\u0161e u vyjmenovan\u00FDch slov (vy, v\u00FDr, v\u00FDhled, v\u00FDjimka)."),
            Q("Ve slov\u011B \u201Estrom\u016F\u201C je \u016F. Pro\u010D?",
                new[] { "Mu\u017Esk\u00FD rod, 2. p\u00E1d mno\u017En\u00E9ho \u010D\u00EDsla", "Jde o v\u00FDjimku", "Po \u016F se p\u00ED\u0161e y" },
                "Strom je mu\u017Esk\u00FD rod, v 2. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku -\u016F (strom\u016F)."),
            Q("Ve slov\u011B \u201Et\u0159\u00EDda\u201C je \u00ED. Pro\u010D?",
                new[] { "Po \u0159 se p\u00ED\u0161e i", "Po t se p\u00ED\u0161e y", "Jde o vyjmenovan\u00E9 slovo" },
                "T\u0159\u00EDda obsahuje m\u011Bkk\u00E9 \u0159 (t\u0159), po n\u011Bm\u017E se p\u00ED\u0161e i."),
            Q("Ve slov\u011B \u201Echystat\u201C je y. Pro\u010D?",
                new[] { "Ch je tvrd\u00E1 souhl\u00E1ska, p\u00ED\u0161e se po n\u00ED y", "Po ch se p\u00ED\u0161e i", "Jde o v\u00FDjimku" },
                "Ch je tvrd\u00E1 souhl\u00E1ska, p\u00ED\u0161e se po n\u00ED y (chytat, chystat)."),
            Q("Ve slov\u011B \u201E\u0161\u00EDt\u201C je \u00ED. Pro\u010D?",
                new[] { "Po \u0161 se p\u00ED\u0161e i", "Po \u0161 se p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "\u0160 je m\u011Bkk\u00E1 souhl\u00E1ska, p\u00ED\u0161e se po n\u00ED i."),
            Q("Ve slov\u011B \u201Ecyklista\u201C je i. Pro\u010D?",
                new[] { "Po c se p\u00ED\u0161e i", "Po c se p\u00ED\u0161e y", "Jde o vyjmenovan\u00E9 slovo" },
                "C je m\u011Bkk\u00E1 souhl\u00E1ska, po n\u00ED se p\u00ED\u0161e i (cyklista, cihla)."),
            Q("Ve slov\u011B \u201Ej\u00EDt\u201C je \u00ED. Pro\u010D?",
                new[] { "Po j se p\u00ED\u0161e i", "Po j se p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "J pat\u0159\u00ED mezi m\u011Bkk\u00E9 souhl\u00E1sky (jedle, j\u00EDst, jin\u00FD)."),
            Q("Ve slov\u011B \u201Ed\u016Fm\u201C se p\u00ED\u0161e \u016F. Pro\u010D?",
                new[] { "Mu\u017Esk\u00FD rod, 1. p\u00E1d jednotn\u00E9ho \u010D\u00EDsla", "Jde o v\u00FDjimku", "Po d se p\u00ED\u0161e \u016F" },
                "D\u016Fm je mu\u017Esk\u00FD rod, 1. p\u00E1d jednotn\u00E9ho \u010D\u00EDsla. S t\u00EDmto \u016F se p\u00ED\u0161\u00ED d\u016Fm, k\u016Fl, st\u016Fl, s\u016Fl."),
            Q("Ve slov\u011B \u201Ebyt\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po b", "Po b se v\u017Edy p\u00ED\u0161e y", "Jde o podstatn\u00E9 jm\u00E9no" },
                "B\u00FDt je vyjmenovan\u00E9 slovo, proto m\u00E1 y. Ale v b\u00EDt (tlouct) a b\u00EDl\u00FD je i."),
            Q("Pro\u010D se ve slov\u011B \u201Efyzika\u201C p\u00ED\u0161e y?",
                new[] { "Jde o p\u0159ejat\u00E9 slovo", "Jde o vyjmenovan\u00E9 slovo po f", "Po f se v\u017Edy p\u00ED\u0161e y" },
                "F je obojetn\u00E1 souhl\u00E1ska. Fyzika je p\u0159ejat\u00E9 slovo, proto m\u00E1 y."),
            Q("Ve slov\u011B \u201Elysina\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po l", "Po l se v\u017Edy p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "Po l se y p\u00ED\u0161e u vyjmenovan\u00FDch slov (lys\u00FD, l\u00FDko, lysina)."),
            Q("Ve slov\u011B \u201Emy\u0161lenka\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po m", "Po m se v\u017Edy p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "My\u0161lenka pat\u0159\u00ED mezi vyjmenovan\u00E1 slova po m (m\u00FDt, myslet, my\u0161lenka)."),
            Q("Ve slov\u011B \u201Epy\u0161n\u00FD\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po p", "Po p se v\u017Edy p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "Py\u0161n\u00FD je vyjmenovan\u00E9 slovo po p (py\u0161n\u00FD, pysk, pytel, p\u00FDr)."),
            Q("Ve slov\u011B \u201Esyn\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po s", "Po s se v\u017Edy p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "Syn je vyjmenovan\u00E9 slovo po s (syn, s\u00FDr, syrov\u00FD, syt\u00FD)."),
            Q("Ve slov\u011B \u201Evydra\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po v", "Po v se v\u017Edy p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "Vydra je vyjmenovan\u00E9 slovo po v (vy, v\u00FDr, vydra, vysok\u00FD)."),
            Q("Ve slov\u011B \u201Ezvyk\u201C je y. Pro\u010D?",
                new[] { "Jde o vyjmenovan\u00E9 slovo po z", "Po z se v\u017Edy p\u00ED\u0161e y", "Jde o v\u00FDjimku" },
                "Zvyk je vyjmenovan\u00E9 slovo po z (zvyk, z\u00FDvat, brzy, jazyk)."),
            Q("Ve slov\u011B \u201E\u017Eidle\u201C a \u201Et\u0159\u00EDda\u201C se p\u00ED\u0161e i. Pro\u010D?",
                new[] { "Po \u017E i \u0159 se p\u00ED\u0161e i", "Jde o v\u00FDjimku", "Po \u017E a \u0159 se p\u00ED\u0161e y" },
                "\u017D i \u0159 jsou m\u011Bkk\u00E9 souhl\u00E1sky, po nich\u017E se p\u00ED\u0161e i."),
            Q("Ve slov\u011B \u201Ekluci\u201C je i. Pro\u010D?",
                new[] { "\u017Divotn\u00FD mu\u017Esk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla", "Jde o v\u00FDjimku", "Po k se p\u00ED\u0161e y" },
                "Kluk je \u017Eivotn\u00FD mu\u017Esk\u00FD rod, v 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku -i (kluci)."),
            Q("Ve slov\u011B \u201Ehrady\u201C je y. Pro\u010D?",
                new[] { "Ne\u017Eivotn\u00FD mu\u017Esk\u00FD rod, koncovka -y", "Po h se p\u00ED\u0161e i", "Jde o v\u00FDjimku" },
                "Hrad je ne\u017Eivotn\u00FD mu\u017Esk\u00FD rod, v 1. p\u00E1d\u011B mno\u017En\u00E9ho \u010D\u00EDsla m\u00E1 koncovku -y (hrady)."),
            Q("Kter\u00E1 mo\u017Enost je spr\u00E1vn\u011B?",
                new[] { "Na stole le\u017Eely knihy.", "Na stole le\u017Eeli knihy.", "Na stole le\u017Eelo knihy." },
                "Podm\u011Bt knihy je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 koncovku -y."),
            Q("Ve slov\u011B \u201Ed\u011Bti\u201C se p\u00ED\u0161e:",
                new[] { "M\u011Bkk\u00E9 i", "Tvrd\u00E9 y", "Z\u00E1le\u017E\u00ED na rod\u011B" },
                "Po \u010F, \u0165 a \u0148 se p\u00ED\u0161e m\u011Bkk\u00E9 i (d\u011Bti, \u0161\u0165astn\u00FD, k\u016F\u0148)."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y? (2)",
                new[] { "Chlapci se sm\u00E1li.", "Chlapci se sm\u00E1ly.", "Chlapci se sm\u00E1lo." },
                "Podm\u011Bt chlapci je \u017Eivotn\u00FD mu\u017Esk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla, p\u0159\u00EDsudek m\u00E1 -i."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y? (3)",
                new[] { "\u0160t\u011Bn\u011Bta a psi \u0161t\u011Bkali.", "\u0160t\u011Bn\u011Bta a psi \u0161t\u011Bkaly.", "\u0160t\u011Bn\u011Bta a psi \u0161t\u011Bkala." },
                "Je-li mezi podm\u011Bty alespo\u0148 jeden \u017Eivotn\u00ED mu\u017Esk\u00FD rod, m\u00E1 p\u0159\u00EDsudek -i (psi \u0161t\u011Bkali)."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y? (4)",
                new[] { "D\u011Bti si h\u00E1zely m\u00ED\u010Dem.", "D\u011Bti si h\u00E1zeli m\u00ED\u010Dem.", "D\u011Bti si h\u00E1zelo m\u00ED\u010Dem." },
                "D\u011Bti je \u017Eensk\u00FD rod mno\u017En\u00E9ho \u010D\u00EDsla (vzor kost), p\u0159\u00EDsudek m\u00E1 -y (h\u00E1zely)."),
            Q("Kter\u00E9 z t\u011Bchto slov m\u00E1 chybu? (1)",
                new[] { "vysok\u00FD", "v\u00FDhled", "v\u00FDr" },
                "Vysok\u00FD je vyjmenovan\u00E9 slovo po v - s y. V\u00FDr a v\u00FDhled jsou spr\u00E1vn\u011B."),
            Q("Kter\u00E9 z t\u011Bchto slov m\u00E1 chybu? (2)",
                new[] { "l\u00EDpa", "l\u00FDko", "liska" },
                "L\u00FDko pat\u0159\u00ED k vyjmenovan\u00FDm slov\u016Fm (s y). Spr\u00E1vn\u011B je l\u00EDska (m\u011Bkk\u00E9 i)."),
            Q("Kter\u00E9 z t\u011Bchto slov m\u00E1 chybu? (3)",
                new[] { "pytel", "p\u00FDr", "p\u00EDsek" },
                "Pytel a p\u00FDr jsou vyjmenovan\u00E1 slova po p (s y). P\u00EDsek se p\u00ED\u0161e s \u00ED."),
Q("Kter\u00E9 slovo pat\u0159\u00ED mezi vyjmenovan\u00E1 po v?",
    new[] { "v\u00FDr", "vyr", "vyra" },
    "Po v se p\u00ED\u0161e y ve vyjmenovan\u00FDch slovech: vy, v\u00FDr, v\u00FD\u0161ka, vysok\u00FD a dal\u0161\u00ED; slovo v\u00FDr m\u00E1 v\u017Edy \u00FD."),
Q("Ve kter\u00E9 v\u011Bt\u011B je pravopis spr\u00E1vn\u011B?",
    new[] { "Pes hn\u011Bviv\u011B zavr\u010Del, ale z\u016Fstal klidn\u00FD.", "Pes hn\u011Bviv\u011B zavr\u010Del, ale z\u016Fstal klydn\u00FD.", "Pes hn\u011Bviv\u011B zavr\u010Del, ale z\u016Fstal klidn\u00FD i klydn\u00FD." },
    "P\u0159\u00EDdavn\u00E9 jm\u00E9no klidn\u00FD m\u00E1 m\u011Bkkou souhl\u00E1sku d, proto v n\u011Bm i."),
Q("Kter\u00FD tvar slovesa b\u00FDt je naps\u00E1n spr\u00E1vn\u011B?",
    new[] { "byl jsem", "bil jsem", "b\u00FDl jsem" },
    "Od slovesa b\u00FDt je tvar byl (vyjmenovan\u00E9 slovo po b). Sloveso b\u00EDt m\u00E1 tvar bil."),
Q("V kter\u00E9 v\u011Bt\u011B je v\u0161echno spr\u00E1vn\u011B?",
    new[] { "S\u00FDkorka zp\u00EDv\u00E1, proto\u017Ee m\u00E1 hlad.", "S\u00FDkorka zp\u00EDv\u00E1, proto\u017Ee m\u00E1 hlyd.", "Sikorka zp\u00EDv\u00E1, proto\u017Ee m\u00E1 hlad." },
    "S\u00FDkorka je vyjmenovan\u00E9 slovo po s (dlouh\u00E9 \u00FD), hlad m\u00E1 tvrdou souhl\u00E1sku h."),
Q("Kter\u00E1 koncovka je zapsan\u00E1 spr\u00E1vn\u011B pro vzor r\u016F\u017Ee?",
    new[] { "v lese, ve \u0161kole", "v lesu, ve \u0161kol\u011B", "v lese, ve \u0161kol\u011B" },
    "Koncovky se \u0159\u00EDd\u00ED vzorem \u2013 u 6. p\u00E1du jednotn\u00E9ho \u010D\u00EDsla \u017Eensk\u00E9ho rodu a st\u0159edn\u00EDho rodu p\u0159eva\u017Euje -e."),

        };
    }

    // ---- 2) Slovni druhy ------------------------------------------------

    public static LessonTopic SlovniDruhy()
    {
        return new LessonTopic(
            "Slovn\u00ED druhy",
            "Deset slovn\u00EDch druh\u016F, rozli\u0161ov\u00E1n\u00ED ohebn\u00FDch a neohebn\u00FDch",
            "Tip: nejd\u0159\u00EDv se ptej, jestli se slovo oh\u00FDb\u00E1, a pak podle v\u00FDznamu, co d\u011Bl\u00E1. Slova na -n\u00ED jsou v\u011Bt\u0161inou podstatn\u00E1 jm\u00E9na.",
            new[]
            {
                "Podstatn\u00E1 jm\u00E9na",
                "P\u0159\u00EDdavn\u00E1 jm\u00E9na",
                "Z\u00E1jmena",
                "\u010C\u00EDslovky",
                "Slovesa",
                "P\u0159\u00EDslovce",
                "P\u0159edlo\u017Eky, spojky, \u010D\u00E1stice",
                "Citoslovce",
            },
            new[]
            {
                "Podstatn\u00E1 jm\u00E9na ozna\u010Duj\u00ED osoby, zv\u00ED\u0159ata, v\u011Bci, vlastnosti. Pt\u00E1me se Kdo? Co? (m\u011Bsto, u\u010Ditel, l\u00E1ska).",
                "P\u0159\u00EDdavn\u00E1 jm\u00E9na vyjad\u0159uj\u00ED vlastnosti: velk\u00FD, \u010Derven\u00FD, babi\u010Din. Ptej se Jak\u00FD? Kter\u00FD? \u010C\u00ED?",
                "Z\u00E1jmena zastupuj\u00ED jm\u00E9na (j\u00E1, ty, on, kdo, n\u011Bco).",
                "\u010C\u00EDslovky vyjad\u0159uj\u00ED po\u010Det nebo po\u0159ad\u00ED (p\u011Bt, dvac\u00E1t\u00FD, mnoho).",
                "Slovesa vyjad\u0159uj\u00ED d\u011Bj nebo stav (b\u011B\u017Eet, ps\u00E1t, onemocn\u011Bt).",
                "P\u0159\u00EDslovce ur\u010Duj\u00ED okolnosti d\u011Bje - Jak? Kde? Kdy? (rychle, doma, z\u00EDtra).",
                "P\u0159edlo\u017Eky spojuj\u00ED s p\u00E1dem (v, na, do). Spojky spojuj\u00ED v\u011Bty (a, ale, \u017Ee). \u010C\u00E1stice dotv\u00E1\u0159\u00ED v\u011Btu (ano, ne, pr\u00FD).",
                "Citoslovce vyjad\u0159uj\u00ED city a zvuky (ach, j\u00FA, bum).",
            },
            SlovniDruhyBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] SlovniDruhyBank()
    {
        return new QuizQuestion[]
        {
            Q("Jak\u00FD slovn\u00ED druh je \u201Evelk\u00FD\u201C?",
                new[] { "P\u0159\u00EDdavn\u00E9 jm\u00E9no", "Podstatn\u00E9 jm\u00E9no", "Sloveso" },
                "Velk\u00FD vyjad\u0159uje vlastnost - je to p\u0159\u00EDdavn\u00E9 jm\u00E9no, odpov\u00EDd\u00E1 na Jak\u00FD?"),
            Q("Jak\u00FD slovn\u00ED druh je \u201Erychle\u201C?",
                new[] { "P\u0159\u00EDslovce", "P\u0159\u00EDdavn\u00E9 jm\u00E9no", "Spojka" },
                "Rychle odpov\u00EDd\u00E1 na Jak? - je to p\u0159\u00EDslovce, \u0159\u00EDk\u00E1 jak d\u011Bj prob\u00EDh\u00E1."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ea\u201C?",
                new[] { "Spojka", "P\u0159edlo\u017Eka", "P\u0159\u00EDslovce" },
                "A spojuje slova nebo v\u011Bty - je to spojka."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ej\u00E1\u201C?",
                new[] { "Z\u00E1jmeno", "\u010C\u00EDslovka", "P\u0159edlo\u017Eka" },
                "J\u00E1 je osobn\u00ED z\u00E1jmeno, zastupuje jm\u00E9no osoby."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ep\u011Bt\u201C?",
                new[] { "\u010C\u00EDslovka", "P\u0159\u00EDslovce", "Podstatn\u00E9 jm\u00E9no" },
                "P\u011Bt vyjad\u0159uje po\u010Det - je to \u010D\u00EDslovka."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Each\u201C?",
                new[] { "Citoslovce", "P\u0159\u00EDslovce", "Z\u00E1jmeno" },
                "Ach vyjad\u0159uje cit - je to citoslovce."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ev\u201C?",
                new[] { "P\u0159edlo\u017Eka", "Spojka", "P\u0159\u00EDslovce" },
                "V se poj\u00ED s p\u00E1dem (v dom\u011B, v Praze) - je to p\u0159edlo\u017Eka."),
            Q("Kolik slovn\u00EDch druh\u016F m\u00E1 \u010De\u0161tina?",
                new[] { "Deset", "Osm", "Dvan\u00E1ct" },
                "\u010Ce\u0161tina m\u00E1 deset slovn\u00EDch druh\u016F."),
            Q("Kter\u00FD slovn\u00ED druh je ohebn\u00FD?",
                new[] { "Podstatn\u00E9 jm\u00E9no", "P\u0159edlo\u017Eka", "P\u0159\u00EDslovce" },
                "Podstatn\u00E1, p\u0159\u00EDdavn\u00E1 jm\u00E9na, z\u00E1jmena, \u010D\u00EDslovky a slovesa se oh\u00FDbaj\u00ED (sklo\u0148uj\u00ED nebo \u010Dasuj\u00ED)."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Evoda\u201C?",
                new[] { "Podstatn\u00E9 jm\u00E9no", "P\u0159\u00EDdavn\u00E9 jm\u00E9no", "Sloveso" },
                "Voda ozna\u010Duje v\u011Bc - je to podstatn\u00E9 jm\u00E9no."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Eps\u00E1t\u201C?",
                new[] { "Sloveso", "Podstatn\u00E9 jm\u00E9no", "\u010C\u00EDslovka" },
                "Ps\u00E1t vyjad\u0159uje d\u011Bj - je to sloveso."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ene\u201C?",
                new[] { "\u010C\u00E1stice", "Spojka", "P\u0159edlo\u017Eka" },
                "Ne dotv\u00E1\u0159\u00ED v\u011Btu (vyjad\u0159uje nesouhlas) - je to \u010D\u00E1stice."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ep\u0159edseda\u201C?",
                new[] { "Podstatn\u00E9 jm\u00E9no", "P\u0159\u00EDdavn\u00E9 jm\u00E9no", "Z\u00E1jmeno" },
                "P\u0159edseda ozna\u010Duje osobu - je to podstatn\u00E9 jm\u00E9no."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ekr\u00E1sn\u011B\u201C?",
                new[] { "P\u0159\u00EDslovce", "P\u0159\u00EDdavn\u00E9 jm\u00E9no", "Spojka" },
                "Kr\u00E1sn\u011B odpov\u00EDd\u00E1 na Jak? - je to p\u0159\u00EDslovce."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Ena\u0161e\u201C?",
                new[] { "Z\u00E1jmeno", "\u010C\u00EDslovka", "P\u0159edlo\u017Eka" },
                "Na\u0161e je p\u0159ivlast\u0148ovac\u00ED z\u00E1jmeno."),
            Q("Jak\u00FD slovn\u00ED druh je \u201E\u017Ee\u201C?",
                new[] { "Spojka", "\u010C\u00E1stice", "P\u0159edlo\u017Eka" },
                "\u017De spojuje v\u011Bty (mysl\u00EDm, \u017Ee p\u0159ijde) - je to spojka."),
            Q("Jak\u00FD slovn\u00ED druh je \u201Epr\u00FD\u201C?",
                new[] { "\u010C\u00E1stice", "Spojka", "P\u0159\u00EDslovce" },
                "Pr\u00FD vyjad\u0159uje, \u017Ee jde o nes\u00EDlu \u010Di domn\u011Bnku - je to \u010D\u00E1stice."),
        };
    }

    // ---- 3) Vetna skladba ----------------------------------------------

    public static LessonTopic VetnaSkladba()
    {
        return new LessonTopic(
            "V\u011Btn\u00E1 skladba",
            "V\u011Btn\u00E9 \u010Dleny, podm\u011Bt, p\u0159\u00EDsudek a z\u00E1kladn\u00ED v\u011Btky",
            "Tip: v\u011Bta m\u00E1 dva z\u00E1kladn\u00ED \u010Dleny - podm\u011Bt (kdo? co?) a p\u0159\u00EDsudek (co d\u011Bl\u00E1?). Na n\u011B se pt\u00E1me ostatn\u00EDmi \u010Dleny.",
            new[]
            {
                "Z\u00E1kladn\u00ED \u010Dleny",
                "Podm\u011Bt",
                "P\u0159\u00EDsudek",
                "P\u0159edm\u011Bt",
                "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED",
                "Souv\u011Bt\u00ED",
            },
            new[]
            {
                "Z\u00E1kladn\u00ED \u010Dleny v\u011Bty jsou podm\u011Bt a p\u0159\u00EDsudek. V\u011Bta je \u00FApln\u00E1, kdy\u017E m\u00E1 oba.",
                "Podm\u011Bt odpov\u00EDd\u00E1 na Kdo? Co? (Petr b\u011B\u017E\u00ED, d\u011Bti si hraj\u00ED).",
                "P\u0159\u00EDsudek vyjad\u0159uje, co podm\u011Bt d\u011Bl\u00E1 (b\u011B\u017E\u00ED, sp\u00ED, je vesel\u00FD).",
                "P\u0159edm\u011Bt odpov\u00EDd\u00E1 na p\u00E1dov\u00E9 ot\u00E1zky: \u010Dtu knihu (Co?), vol\u00E1m p\u0159\u00EDteli (Koho?).",
                "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED \u0159\u00EDk\u00E1 Jak? Kde? Kdy? (mluv\u00ED nahlas, bydl\u00ED v Brn\u011B, p\u0159ijde z\u00EDtra).",
                "Souv\u011Bt\u00ED jsou v\u011Bty spojen\u00E9 \u010D\u00E1rkou nebo spojkou. Pod\u0159ad\u00ED se \u0159\u00EDd\u00ED nad\u0159azenou v\u011Btou.",
            },
            VetnaSkladbaBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] VetnaSkladbaBank()
    {
        return new QuizQuestion[]
        {
            Q("Co je podm\u011Bt ve v\u011Bt\u011B \u201EPetr b\u011B\u017E\u00ED\u201C?",
                new[] { "Petr", "b\u011B\u017E\u00ED", "nen\u00ED tam" },
                "Na Kdo? odpov\u00EDd\u00E1 Petr - je to podm\u011Bt."),
            Q("Co je p\u0159\u00EDsudek ve v\u011Bt\u011B \u201ED\u011Bti si hraj\u00ED\u201C?",
                new[] { "hraj\u00ED", "d\u011Bti", "si" },
                "Hraj\u00ED \u0159\u00EDk\u00E1, co d\u011Bti d\u011Blaj\u00ED - je to p\u0159\u00EDsudek."),
            Q("Na jakou ot\u00E1zku odpov\u00EDd\u00E1 podm\u011Bt?",
                new[] { "Kdo? Co?", "Jak?", "Kdy?" },
                "Podm\u011Bt odpov\u00EDd\u00E1 na Kdo? nebo Co? (M\u00E1ma va\u0159\u00ED, d\u00E9\u0161\u0165 pad\u00E1)."),
            Q("Na jakou ot\u00E1zku odpov\u00EDd\u00E1 p\u0159\u00EDsudek?",
                new[] { "Co d\u011Bl\u00E1 podm\u011Bt?", "Kdo?", "Kde?" },
                "P\u0159\u00EDsudek \u0159\u00EDk\u00E1, co podm\u011Bt d\u011Bl\u00E1, nebo jak\u00E1 je."),
            Q("Ve v\u011Bt\u011B \u201E\u010Ctu knihu\u201C je p\u0159edm\u011Bt:",
                new[] { "knihu", "\u010Ctu", "\u017E\u00E1dn\u00FD" },
                "Knihu odpov\u00EDd\u00E1 na Co? (4. p\u00E1d) - je to p\u0159edm\u011Bt."),
            Q("Ve v\u011Bt\u011B \u201EBydl\u00EDm v Brn\u011B\u201C je p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED m\u00EDsta:",
                new[] { "v Brn\u011B", "Bydl\u00EDm", "nen\u00ED tam" },
                "V Brn\u011B odpov\u00EDd\u00E1 na Kde? - je to p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED m\u00EDsta."),
            Q("Kolik z\u00E1kladn\u00EDch v\u011Btn\u00FDch \u010Dlen\u016F m\u00E1 v\u011Bta?",
                new[] { "Dva", "T\u0159i", "Jeden" },
                "Z\u00E1kladn\u00ED \u010Dleny jsou dva: podm\u011Bt a p\u0159\u00EDsudek."),
            Q("Ve v\u011Bt\u011B \u201EMluv\u00ED nahlas\u201C je \u201Enahlas\u201C:",
                new[] { "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED zp\u016Fsobu", "P\u0159edm\u011Bt", "Podm\u011Bt" },
                "Nahlas odpov\u00EDd\u00E1 na Jak? - je to p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED zp\u016Fsobu."),
            Q("Co je p\u0159edm\u011Bt ve v\u011Bt\u011B \u201Evol\u00E1m p\u0159\u00EDteli\u201C?",
                new[] { "p\u0159\u00EDteli", "vol\u00E1m", "nen\u00ED tam" },
                "P\u0159\u00EDteli odpov\u00EDd\u00E1 na Koho? (7. p\u00E1d) - je to p\u0159edm\u011Bt."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 podm\u011Bt i p\u0159\u00EDsudek?",
                new[] { "M\u00E1ma va\u0159\u00ED ob\u011Bd.", "Dobr\u00FD den.", "Na st\u016Fl!" },
                "M\u00E1ma je podm\u011Bt, va\u0159\u00ED p\u0159\u00EDsudek - v\u011Bta m\u00E1 oba z\u00E1kladn\u00ED \u010Dleny."),
            Q("Ve v\u011Bt\u011B \u201EZ\u00EDtra p\u0159ijdu\u201C je \u201Ez\u00EDtra\u201C:",
                new[] { "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED \u010Dasu", "P\u0159edm\u011Bt", "P\u0159\u00EDsudek" },
                "Z\u00EDtra odpov\u00EDd\u00E1 na Kdy? - je to p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED \u010Dasu."),
        };
    }

    // ---- 4) Slovni zasoba ----------------------------------------------

    public static LessonTopic SlovniZasoba()
    {
        return new LessonTopic(
            "Slovn\u00ED z\u00E1soba",
            "Synonyma, antonyma, homonyma a slova p\u0159ejat\u00E1",
            "Tip: synonyma znamenaj\u00ED tot\u00E9\u017E (kr\u00E1sn\u00FD = p\u011Bkn\u00FD), antonyma opak (velk\u00FD - mal\u00FD), homonyma zn\u011Bj\u00ED stejn\u011B, ale maj\u00ED jin\u00FD v\u00FDznam.",
            new[]
            {
                "Synonyma",
                "Antonyma",
                "Homonyma",
                "Slova p\u0159ejat\u00E1",
                "Odborn\u00E1 slova",
                "Zdrob\u011Bliny",
            },
            new[]
            {
                "Synonyma jsou slova se stejn\u00FDm nebo podobn\u00FDm v\u00FDznamem (kr\u00E1sn\u00FD - p\u011Bkn\u00FD, d\u00EDt\u011B - kluk).",
                "Slova s opa\u010Dn\u00FDm v\u00FDznamem: velk\u00FD - mal\u00FD, teplo - zima, za\u010D\u00E1tek - konec.",
                "Homonyma zn\u011Bj\u00ED stejn\u011B, ale maj\u00ED jin\u00FD v\u00FDznam (kohout - pt\u00E1k i vodovodn\u00ED kohout).",
                "P\u0159ejat\u00E1 slova poch\u00E1zej\u00ED z jin\u00FDch jazyk\u016F (po\u010D\u00EDta\u010D, televize, fotbal).",
                "Odborn\u00E1 (term\u00EDny) jsou p\u0159esn\u00E1 slova v oboru (d\u011Blo\u017Een\u00ED \u010Dlen, sval, p\u016Fdorys).",
                "Zdrob\u011Bliny vyjad\u0159uj\u00ED n\u011B\u017Enost nebo malou v\u011Bc (dome\u010Dek, kv\u011Btinka, ko\u0165\u00E1tko).",
            },
            SlovniZasobaBank(),
            TopicColors.Top(3), TopicColors.Bottom(3));
    }

    public static QuizQuestion[] SlovniZasobaBank()
    {
        return new QuizQuestion[]
        {
            Q("Co jsou synonyma?",
                new[] { "Slova se stejn\u00FDm v\u00FDznamem", "Slova s opa\u010Dn\u00FDm v\u00FDznamem", "Slova stejn\u011B zn\u011Bj\u00EDc\u00ED" },
                "Synonyma maj\u00ED stejn\u00FD nebo podobn\u00FD v\u00FDznam (kr\u00E1sn\u00FD - p\u011Bkn\u00FD)."),
            Q("Co jsou antonyma?",
                new[] { "Slova s opa\u010Dn\u00FDm v\u00FDznamem", "Slova se stejn\u00FDm v\u00FDznamem", "Slova p\u0159ejat\u00E1" },
                "Antonyma jsou opaky (velk\u00FD - mal\u00FD)."),
            Q("Jak\u00E9 slovo je synonymem ke \u201Ekr\u00E1sn\u00FD\u201C?",
                new[] { "P\u011Bkn\u00FD", "O\u0161kliv\u00FD", "Mal\u00FD" },
                "P\u011Bkn\u00FD znamen\u00E1 tot\u00E9\u017E co kr\u00E1sn\u00FD - jsou to synonyma."),
            Q("Kter\u00E9 slovo je antonymem ke \u201Evelk\u00FD\u201C?",
                new[] { "mal\u00FD", "obrovsk\u00FD", "\u0161irok\u00FD" },
                "Mal\u00FD je opakem velk\u00E9ho, jsou to antonyma."),
            Q("Co jsou homonyma?",
                new[] { "Slova stejn\u011B zn\u011Bj\u00EDc\u00ED, ale s jin\u00FDm v\u00FDznamem", "Slova se stejn\u00FDm v\u00FDznamem", "Slova s opa\u010Dn\u00FDm v\u00FDznamem" },
                "Homonyma se p\u00ED\u0161\u00ED stejn\u011B, ale maj\u00ED r\u016Fzn\u00FD v\u00FDznam (kohout, z\u00E1mek)."),
            Q("Kter\u00E9 slovo je p\u0159ejat\u00E9 z ciz\u00EDho jazyka?",
                new[] { "Televize", "Okno", "Voda" },
                "Televize je p\u0159ejat\u00E9 slovo. Okno a voda jsou star\u00E1 \u010Desk\u00E1 slova."),
            Q("Kter\u00E9 slovo je zdrobn\u011Blina?",
                new[] { "dome\u010Dek", "d\u016Fm", "byt" },
                "Dome\u010Dek vyjad\u0159uje mal\u00FD d\u016Fm - je to zdrobn\u011Blina."),
            Q("Kter\u00E9 slovo je odborn\u00E9 (term\u00EDn)?",
                new[] { "troj\u00FAheln\u00EDk", "kluk", "pes" },
                "Troj\u00FAheln\u00EDk je odborn\u00FD term\u00EDn z geometrie."),
            Q("Co znamen\u00E1 slovo \u201Ez\u00E1mek\u201C, kdy\u017E jde o homonymum?",
                new[] { "Stavba i z\u00E1mek na dve\u0159\u00EDch", "Jen stavba", "Jen d\u0159evo" },
                "Z\u00E1mek je stavba a z\u00E1rove\u0148 i za\u0159\u00EDzen\u00ED na otv\u00EDr\u00E1n\u00ED dve\u0159\u00ED - homonymum."),
            Q("Kter\u00E9 slovo je antonymem ke \u201Eza\u010D\u00E1tek\u201C?",
                new[] { "konec", "st\u0159ed", "pr\u016Fb\u011Bh" },
                "Konec je opakem za\u010D\u00E1tku."),
            Q("Kter\u00E9 slovo je synonymem ke \u201Erychl\u00FD\u201C?",
                new[] { "Svi\u017En\u00FD", "Pomal\u00FD", "T\u011B\u017Ek\u00FD" },
                "Svi\u017En\u00FD znamen\u00E1 rychl\u00FD - jsou to synonyma."),
            Q("Kter\u00E1 dvojice jsou synonyma?",
                new[] { "d\u00EDt\u011B - kluk", "velk\u00FD - mal\u00FD", "teplo - zima" },
                "D\u00EDt\u011B a kluk vyjad\u0159uj\u00ED podobn\u00FD v\u00FDznam. Velk\u00FD - mal\u00FD a teplo - zima jsou antonyma."),
        };
    }

    // ---- 5) Tvaroslovi -------------------------------------------------

    public static LessonTopic Tvaroslovi()
    {
        return new LessonTopic(
            "Tvaroslov\u00ED",
            "Mluvnick\u00E9 kategorie, vzory a sklo\u0148ov\u00E1n\u00ED",
            "Tip: podstatn\u00E1 jm\u00E9na maj\u00ED rod, \u010D\u00EDslo a p\u00E1d. P\u0159\u00EDdavn\u00E1 jm\u00E9na se s nimi shoduj\u00ED v rod\u011B, \u010D\u00EDsle a p\u00E1d\u011B.",
            new[]
            {
                "Rod",
                "\u010C\u00EDslo",
                "P\u00E1d",
                "Vzory",
                "Shoda p\u0159\u00EDdavn\u00FDch jmen",
                "Slovesn\u00E9 kategorie",
                "\u010Casov\u00E1n\u00ED",
            },
            new[]
            {
                "Rod je mu\u017Esk\u00FD (\u017Eivotn\u00FD a ne\u017Eivotn\u00FD), \u017Eensk\u00FD a st\u0159edn\u00ED (mu\u017E, \u017Eena, m\u011Bsto).",
                "\u010C\u00EDslo je jednotn\u00E9 (strom) nebo mno\u017En\u00E9 (stromy).",
                "P\u00E1d\u016F je sedm: 1. kdo/co, 2. koho/\u010Deho, 3. komu/\u010Demu, 4. koho/co, 5. osloven\u00ED, 6. o kom/\u010Dem, 7. k\u00FDm/\u010D\u00EDm.",
                "Vzory podle rod\u016F: p\u00E1n, mu\u017E, p\u0159edseda, soudce, hrad, stroj; \u017Eena, r\u016F\u017Ee, p\u00EDse\u0148, kost; m\u011Bsto, mo\u0159e, ku\u0159e, staven\u00ED.",
                "P\u0159\u00EDdavn\u00E9 jm\u00E9no se shoduje s podstatn\u00FDm v rod\u011B, \u010D\u00EDsle a p\u00E1d\u011B (velk\u00FD d\u016Fm - velk\u00E9 domy).",
                "Slovesa maj\u00ED osobu, \u010D\u00EDslo, \u010Das, zp\u016Fsob a rod (p\u00ED\u0161u, p\u00ED\u0161e\u0161, psal jsem).",
                "\u010Casov\u00E1n\u00ED sloves v p\u0159\u00EDtomn\u00E9m \u010Dase: j\u00E1 p\u00ED\u0161u, ty p\u00ED\u0161e\u0161, on p\u00ED\u0161e, my p\u00ED\u0161eme.",
            },
            TvarosloviBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] TvarosloviBank()
    {
        return new QuizQuestion[]
        {
            Q("Kolik p\u00E1d\u016F m\u00E1 \u010De\u0161tina?",
                new[] { "Sedm", "P\u011Bt", "Deset" },
                "\u010Ce\u0161tina m\u00E1 sedm p\u00E1d\u016F - od 1. (kdo/co) do 7. (k\u00FDm/\u010D\u00EDm)."),
            Q("Jak\u00FD je rod slova \u201Eokno\u201C?",
                new[] { "St\u0159edn\u00ED", "\u017Densk\u00FD", "Mu\u017Esk\u00FD" },
                "Okno je st\u0159edn\u00ED rod (sklo\u0148uje se podle vzoru m\u011Bsto)."),
            Q("Jak\u00FD je rod slova \u201E\u017Eena\u201C?",
                new[] { "\u017Densk\u00FD", "St\u0159edn\u00ED", "Mu\u017Esk\u00FD" },
                "\u017Dena je \u017Eensk\u00FD rod a z\u00E1rove\u0148 vzor."),
            Q("Co znamen\u00E1 \u010D\u00EDslo u podstatn\u00FDch jmen?",
                new[] { "Jednotn\u00E9 nebo mno\u017En\u00E9", "Kolik lid\u00ED mluv\u00ED", "Po\u010Det slabik" },
                "\u010C\u00EDslo vyjad\u0159uje, jestli je jm\u00E9no v jednotn\u00E9m nebo mno\u017En\u00E9m \u010D\u00EDsle."),
            Q("Na jakou ot\u00E1zku odpov\u00EDd\u00E1 4. p\u00E1d?",
                new[] { "Koho? Co?", "Kdo? Co?", "Kdy?" },
                "4. p\u00E1d odpov\u00EDd\u00E1 na Koho? Co? (vid\u00EDm psa, \u010Dtu knihu)."),
            Q("Jak se sklo\u0148uje slovo \u201Est\u016Fl\u201C ve 2. p\u00E1d\u011B?",
                new[] { "stolu", "stolem", "stole" },
                "St\u016Fl - stolu - stolu - st\u016Fl - stole - stolu - stolem."),
            Q("Jak\u00FD vzor m\u00E1 slovo \u201Em\u011Bsto\u201C?",
                new[] { "m\u011Bsto", "mo\u0159e", "ku\u0159e" },
                "M\u011Bsto je vzor pro st\u0159edn\u00ED rod. Mo\u0159e, ku\u0159e a staven\u00ED jsou dal\u0161\u00ED st\u0159edn\u00ED vzory."),
            Q("Jak\u00FD vzor m\u00E1 slovo \u201Ehrad\u201C?",
                new[] { "hrad", "p\u00E1n", "stroje" },
                "Hrad je vzor pro ne\u017Eivotn\u00FD mu\u017Esk\u00FD rod."),
            Q("V jak\u00E9 osob\u011B je sloveso \u201Ep\u00ED\u0161u\u201C?",
                new[] { "Prvn\u00ED", "Druh\u00E1", "T\u0159et\u00ED" },
                "P\u00ED\u0161u = j\u00E1 p\u00ED\u0161u, je to prvn\u00ED osoba jednotn\u00E9ho \u010D\u00EDsla."),
            Q("S \u010D\u00EDm se shoduje p\u0159\u00EDdavn\u00E9 jm\u00E9no?",
                new[] { "S podstatn\u00FDm jm\u00E9nem v rod\u011B, \u010D\u00EDsle a p\u00E1d\u011B", "Se slovesem", "S podm\u011Btem" },
                "P\u0159\u00EDdavn\u00E9 jm\u00E9no se shoduje s podstatn\u00FDm: velk\u00E9 domy, kr\u00E1sn\u00E1 \u017Eena."),
            Q("Jak se \u0159ekne \u201Ej\u00E1 p\u00ED\u0161u\u201C ve t\u0159et\u00ED osob\u011B?",
                new[] { "P\u00ED\u0161e", "P\u00ED\u0161e\u0161", "P\u00ED\u0161eme" },
                "On/ona p\u00ED\u0161e - t\u0159et\u00ED osoba jednotn\u00E9ho \u010D\u00EDsla."),
            Q("Jak\u00FD je rod slova \u201Ev\u016Fz\u201C?",
                new[] { "Mu\u017Esk\u00FD ne\u017Eivotn\u00FD", "Mu\u017Esk\u00FD \u017Eivotn\u00FD", "\u017Densk\u00FD" },
                "V\u016Fz je mu\u017Esk\u00FD ne\u017Eivotn\u00FD rod (sklo\u0148uje se podle vzoru hrad)."),
        };
    }

    // ---- 6) Souv\u011Bt\u00ED ------------------------------------------------

    public static LessonTopic Souveti()
    {
        return new LessonTopic(
            "Souv\u011Bt\u00ED",
            "Druhy souv\u011Bt\u00ED, pom\u011Bry mezi v\u011Btami a spojky",
            "Tip: v souv\u011Bt\u00ED mus\u00ED b\u00FDt alespo\u0148 dv\u011B v\u011Bty. Pod\u0159ad\u00E9 je \u0159\u00EDd\u00ED v\u011Bta hlavn\u00ED, v sou\u0159ad\u00E9m jsou v\u011Bty stejn\u011B v\u00FDznamn\u00E9 a b\u00FDvaj\u00ED odd\u011Blen\u00E9 \u010D\u00E1rkami nebo spojkami.",
            new[]
            {
                "Co je souv\u011Bt\u00ED",
                "Sou\u0159ad\u00E9 souv\u011Bt\u00ED",
                "Pod\u0159ad\u00E9 souv\u011Bt\u00ED",
                "Pom\u011Bry",
                "\u010C\u00E1rka v souv\u011Bt\u00ED",
                "Spojky",
            },
            new[]
            {
                "Souv\u011Bt\u00ED m\u00E1 dv\u011B a v\u00EDce v\u011Bt jednoduch\u00FDch (Pr\u0161elo a ne\u0161el jsem ven).",
                "Sou\u0159ad\u00E9 souv\u011Bt\u00ED m\u00E1 v\u011Bty na stejn\u00E9 \u00FArovni (J\u00E1 \u010Dtu a on p\u00ED\u0161e).",
                "Pod\u0159ad\u00E9 souv\u011Bt\u00ED m\u00E1 vedlej\u0161\u00ED v\u011Btu, kter\u00E1 rozv\u00EDj\u00ED v\u011Btu hlavn\u00ED (Nev\u00EDm, jestli p\u0159ijde).",
                "Pom\u011Bry: slu\u010Dovac\u00ED (a, i), odporovac\u00ED (ale, av\u0161ak), stup\u0148ovac\u00ED (ba, \u010Di), vylu\u010Dovac\u00ED (nebo).",
                "P\u0159ed vedlej\u0161\u00ED v\u011Btou se p\u00ED\u0161e \u010D\u00E1rka. \u010C\u00E1rka je i p\u0159ed odporovac\u00EDmi spojkami ale, av\u0161ak.",
                "Spojky: \u017Ee, jestli, a\u017E, proto\u017Ee (pod\u0159ad\u00EDc\u00ED); a, ale, nebo, proto (sou\u0159ad\u00EDc\u00ED).",
            },
            SouvetiBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] SouvetiBank()
    {
        return new QuizQuestion[]
        {
            Q("Kolik v\u011Bt mus\u00ED m\u00EDt souv\u011Bt\u00ED?",
                new[] { "Alespo\u0148 dv\u011B", "Jednu", "Alespo\u0148 t\u0159i" },
                "Souv\u011Bt\u00ED se skl\u00E1d\u00E1 z alespo\u0148 dvou v\u011Bt jednoduch\u00FDch."),
            Q("Kter\u00E1 spojka je pod\u0159ad\u00EDc\u00ED?",
                new[] { "\u017Ee", "a", "ale" },
                "\u017De uvozuje vedlej\u0161\u00ED v\u011Btu - je pod\u0159ad\u00EDc\u00ED spojka (mysl\u00EDm, \u017Ee p\u0159ijde)."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B \u010D\u00E1rku?",
                new[] { "Nev\u00EDm, jestli p\u0159ijde.", "Nev\u00EDm jestli, p\u0159ijde.", "Nev\u00EDm jestli p\u0159ijde," },
                "P\u0159ed vedlej\u0161\u00ED v\u011Btou uvozovanou spojkou se p\u00ED\u0161e \u010D\u00E1rka."),
            Q("Co je pom\u011Br odporovac\u00ED?",
                new[] { "V\u011Bty si odporuj\u00ED (ale, av\u0161ak)", "V\u011Bty se dopl\u0148uj\u00ED (a)", "V\u011Bty se vylu\u010Duj\u00ED (nebo)" },
                "Odporovac\u00ED pom\u011Br vyjad\u0159uje protiklad, spojky ale, av\u0161ak, v\u0161ak."),
            Q("Jak se pozn\u00E1 pod\u0159ad\u00E9 souv\u011Bt\u00ED?",
                new[] { "M\u00E1 vedlej\u0161\u00ED v\u011Btu rozv\u00EDjej\u00EDc\u00ED v\u011Btu hlavn\u00ED", "M\u00E1 dv\u011B v\u011Bty", "M\u00E1 hodn\u011B \u010D\u00E1rek" },
                "V pod\u0159ad\u00E9m souv\u011Bt\u00ED rozv\u00EDj\u00ED vedlej\u0161\u00ED v\u011Bta tu hlavn\u00ED (proto\u017Ee pr\u0161elo, z\u016Fstal jsem doma)."),
            Q("Jak\u00E1 spojka je sou\u0159ad\u00EDc\u00ED?",
                new[] { "ale", "proto\u017Ee", "\u017Ee" },
                "Ale spojuje rovnocenn\u00E9 v\u011Bty - je sou\u0159ad\u00EDc\u00ED."),
            Q("Co je pom\u011Br slu\u010Dovac\u00ED?",
                new[] { "V\u011Bty se dopl\u0148uj\u00ED (a, i)", "V\u011Bty si odporuj\u00ED", "Jedna v\u011Bta rozv\u00EDj\u00ED druhou" },
                "Slu\u010Dovac\u00ED pom\u011Br spojuje d\u011Bje (a, i, ani)."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B \u010D\u00E1rky?",
                new[] { "M\u00E1m r\u00E1d jablka, ale nem\u00E1m r\u00E1d hru\u0161ky.", "M\u00E1m r\u00E1d jablka ale, nem\u00E1m r\u00E1d hru\u0161ky.", "M\u00E1m r\u00E1d, jablka ale nem\u00E1m r\u00E1d hru\u0161ky." },
                "P\u0159ed odporovac\u00ED spojkou ale se p\u00ED\u0161e \u010D\u00E1rka."),
            Q("Jak\u00E1 spojka uvozuje vedlej\u0161\u00ED v\u011Btu p\u0159\u00ED\u010Dinn\u00E1?",
                new[] { "proto\u017Ee", "a", "nebo" },
                "Proto\u017Ee uvozuje d\u016Fvod - v\u011Bta p\u0159\u00ED\u010Dinn\u00E1."),
            Q("V souv\u011Bt\u00ED \u201EV\u00EDm, \u017Ee p\u0159ijde\u201C je vedlej\u0161\u00ED v\u011Bta:",
                new[] { "\u017Ee p\u0159ijde", "V\u00EDm", "\u017E\u00E1dn\u00E1" },
                "V\u00EDm je v\u011Bta hlavn\u00ED, \u017Ee p\u0159ijde vedlej\u0161\u00ED."),
            Q("Co je pom\u011Br stup\u0148ovac\u00ED?",
                new[] { "Druh\u00E1 v\u011Bta stup\u0148uje prvn\u00ED (ba, \u010Di)", "V\u011Bty se vylu\u010Duj\u00ED", "V\u011Bty si odporuj\u00ED" },
                "Stup\u0148ovac\u00ED pom\u011Br zd\u016Fraz\u0148uje (je chytr\u00FD, ba p\u0159\u00EDmo geni\u00E1ln\u00ED)."),
            Q("Jak se p\u00ED\u0161e \u010D\u00E1rka p\u0159ed spojkou a?",
                new[] { "V\u011Bt\u0161inou se nep\u00ED\u0161e", "V\u017Edy se p\u00ED\u0161e", "Nikdy" },
                "P\u0159ed slu\u010Dovac\u00ED spojkou a se \u010D\u00E1rka v\u011Bt\u0161inou nep\u00ED\u0161e (v\u00FDjimkou je v\u00FD\u010Det a pom\u011Br vylu\u010Dovac\u00ED)."),
        };
    }

    // ---- 7) Pravidla pravopisu -----------------------------------------

    public static LessonTopic PravidlaPravopisu()
    {
        return new LessonTopic(
            "Pravidla pravopisu",
            "Vlastn\u00ED jm\u00E9na, p\u0159edpony, velk\u00E1 p\u00EDsmena a \u010D\u00E1rky",
            "Tip: vlastn\u00ED jm\u00E9na se p\u00ED\u0161\u00ED s velk\u00FDm p\u00EDsmenem. P\u0159edpony s- a z- se p\u00ED\u0161\u00ED podle v\u00FDznamu.",
            new[]
            {
                "Velk\u00E1 p\u00EDsmena",
                "Vlastn\u00ED jm\u00E9na",
                "P\u0159edpony s-, z-",
                "Skupiny \u011B",
                "\u010C\u00E1rka ve v\u011Bt\u011B",
                "\u010C\u00E1rka v souv\u011Bt\u00ED",
            },
            new[]
            {
                "Na za\u010D\u00E1tku v\u011Bty a u vlastn\u00EDch jmen se p\u00ED\u0161e velk\u00E9 p\u00EDsmeno. Obecn\u00E1 jm\u00E9na (m\u011Bsto, \u0159eka) mal\u00E9.",
                "Vlastn\u00ED jm\u00E9na ozna\u010Duj\u00ED konkr\u00E9tn\u00ED osoby a m\u00EDsta (Praha, Jan Nov\u00E1k, Vltava).",
                "P\u0159edpona s- znamen\u00E1 dohromady nebo sm\u011Br dol\u016F (sb\u011Bh, sestoupit). Z- je zm\u011Bna stavu (zb\u011B\u017Eet, ztratit).",
                "Skupiny b\u011B, p\u011B, v\u011B, m\u011B se p\u00ED\u0161\u00ED s \u011B: b\u011Bhat, p\u011Bt, v\u011Bt\u0161ina, m\u011Bsto.",
                "Ve v\u00FD\u010Dtu se p\u0159ed posledn\u00ED polo\u017Ekou p\u00ED\u0161e \u010D\u00E1rka (jablka, hru\u0161ky a \u0161vestky).",
                "P\u0159ed vedlej\u0161\u00ED v\u011Btou a p\u0159ed odporovac\u00EDmi spojkami ale, av\u0161ak se p\u00ED\u0161e \u010D\u00E1rka.",
            },
            PravidlaBank(),
            TopicColors.Top(0), TopicColors.Bottom(0));
    }

    public static QuizQuestion[] PravidlaBank()
    {
        return new QuizQuestion[]
        {
            Q("Kter\u00E9 slovo se p\u00ED\u0161e s velk\u00FDm p\u00EDsmenem?",
                new[] { "Praha", "m\u011Bsto", "\u0159eka" },
                "Praha je vlastn\u00ED jm\u00E9no m\u011Bsta, proto velk\u00E9 p\u00EDsmeno. M\u011Bsto a \u0159eka jsou obecn\u00E1."),
            Q("Jak se p\u00ED\u0161e p\u0159edpona ve slove\u011B \u201Esb\u011Bh\u201C?",
                new[] { "S-", "Z-", "Ob\u011B jsou spr\u00E1vn\u011B" },
                "Sb\u011Bh znamen\u00E1 sebrat dohromady - p\u00ED\u0161e se s p\u0159edponou s-."),
            Q("Jak se p\u00ED\u0161e p\u0159edpona ve slove\u011B \u201Ezb\u011B\u017Eet\u201C?",
                new[] { "Z-", "S-", "Ob\u011B jsou spr\u00E1vn\u011B" },
                "Zb\u011B\u017Eet znamen\u00E1 zm\u011Bnu stavu - p\u00ED\u0161e se s p\u0159edponou z-."),
            Q("Kter\u00E9 slovo je spr\u00E1vn\u011B?",
                new[] { "kv\u011Btina", "kvetina", "kv\u011Btyna" },
                "Kv\u011Btina obsahuje skupinu v\u011B - p\u00ED\u0161e se s \u011B."),
            Q("Jak se p\u00ED\u0161e \u010D\u00E1rka ve v\u00FD\u010Dtu?",
                new[] { "P\u0159ed posledn\u00ED polo\u017Ekou spojkou a", "Za ka\u017Edou polo\u017Ekou", "V\u016Fbec se nep\u00ED\u0161e" },
                "Ve v\u00FD\u010Dtu se p\u00ED\u0161e \u010D\u00E1rka mezi polo\u017Ekami a p\u0159ed a u posledn\u00ED \u010D\u00E1rka nen\u00ED."),
            Q("Kdy\u017E je slovo \u201EVltava\u201C, p\u00ED\u0161e se:",
                new[] { "S velk\u00FDm V", "S mal\u00FDm v", "Z\u00E1le\u017E\u00ED na p\u00E1du" },
                "Vltava je vlastn\u00ED jm\u00E9no \u0159eky - p\u00ED\u0161e se s velk\u00FDm V."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E1 velk\u00E1 p\u00EDsmena?",
                new[] { "\u017Diji v Praze a na \u0159ece Vltav\u011B.", "\u017Diji v praze a na \u0159ece Vltav\u011B.", "\u017Diji v Praze a na \u0159ece vltav\u011B." },
                "Praha a Vltava jsou vlastn\u00ED jm\u00E9na - velk\u00E9 P a V. Obecn\u00E1 slova m\u011Bsto a \u0159eka maj\u00ED mal\u00E9 p\u00EDsmeno."),
            Q("Jak napsat spr\u00E1vn\u011B tvar slovesa vyj\u00EDt ze st\u0159echy?",
                new[] { "vyb\u011Bhl", "vyb\u011Blh", "vybj\u011Bhl" },
                "B\u011Bh (od b\u011Bhat) obsahuje \u011B a h - vyb\u011Bhl je spr\u00E1vn\u011B."),
            Q("Kter\u00E9 slovo m\u00E1 spr\u00E1vn\u011B p\u0159edponu?",
                new[] { "shrom\u00E1\u017Edit", "zhrom\u00E1\u017Edit", "shroma\u017Edit" },
                "Shrom\u00E1\u017Edit znamen\u00E1 sej\u00EDt dohromady - p\u0159edpona s- a skupina \u00E1."),
            Q("P\u0159ed spojkou \u201Eale\u201C se p\u00ED\u0161e:",
                new[] { "\u010C\u00E1rka", "Nic", "St\u0159edn\u00EDk" },
                "Ale je odporovac\u00ED spojka - p\u0159ed n\u00ED se p\u00ED\u0161e \u010D\u00E1rka."),
            Q("Kter\u00E9 slovo s p\u0159edponou \u201Es-\u201C je spr\u00E1vn\u011B?",
                new[] { "sestoupit", "zestoupit", "sestopit" },
                "Sestoupit znamen\u00E1 j\u00EDt dol\u016F - p\u0159edpona s-."),
        };
    }

    // ---- 8) Literarni teorie -------------------------------------------

    public static LessonTopic LiterarniTeorie()
    {
        return new LessonTopic(
            "Liter\u00E1rn\u00ED teorie",
            "\u017D\u00E1nry, tropy, figury a ver\u0161",
            "Tip: \u017E\u00E1nry d\u011Bl\u00ED literaturu (b\u00E1je, bajka, pov\u011Bst). Tropy p\u0159en\u00E1\u0161ej\u00ED v\u00FDznam (metafora), figury opakuj\u00ED zvuk \u010Di vzorec slov (r\u00FDm, epizeuxis).",
            new[]
            {
                "Liter\u00E1rn\u00ED druhy",
                "\u017D\u00E1nry",
                "Tropy",
                "Metafora a p\u0159irovn\u00E1n\u00ED",
                "Figury",
                "Ver\u0161 a r\u00FDm",
            },
            new[]
            {
                "Liter\u00E1rn\u00ED druhy: lyrika (pocity), epika (p\u0159\u00EDb\u011Bh), drama (divadlo).",
                "\u017D\u00E1nry: poh\u00E1dka (nadp\u0159irozen\u00E9 prvky), pov\u011Bst (historick\u00E1 ud\u00E1lost), bajka (zv\u00ED\u0159ata s lidsk\u00FDmi vlastnostmi), b\u00E1je (mytologie).",
                "Tropy jsou p\u0159enesen\u00E1 pojmenov\u00E1n\u00ED: metafora, metonymie, personifikace, hyperbola.",
                "Metafora p\u0159en\u00E1\u0161\u00ED v\u00FDznam bez spojky (m\u011Bs\u00EDc = st\u0159\u00EDbrn\u00FD tal\u00ED\u0159). P\u0159irovn\u00E1n\u00ED pou\u017E\u00EDv\u00E1 jako: jako m\u011Bs\u00EDc.",
                "Figury: r\u00FDm, aliterace (stejn\u00E9 po\u010D\u00E1te\u010Dn\u00ED h\u00E1sky), epizeuxis (opakov\u00E1n\u00ED slova), anafora (opakov\u00E1n\u00ED na za\u010D\u00E1tku ver\u0161\u016F).",
                "Ver\u0161 je jeden \u0159\u00E1dek b\u00E1sn\u011B. Sloka je skupina ver\u0161\u016F. R\u00FDm je zvukov\u00E1 shoda konc\u016F ver\u0161\u016F.",
            },
            LiterarniBank(),
            TopicColors.Top(1), TopicColors.Bottom(1));
    }

    public static QuizQuestion[] LiterarniBank()
    {
        return new QuizQuestion[]
        {
            Q("Co je metafora?",
                new[] { "P\u0159enesen\u00E9 pojmenov\u00E1n\u00ED bez spojky jako", "P\u0159irovn\u00E1n\u00ED se spojkou jako", "Opakov\u00E1n\u00ED slov" },
                "Metafora p\u0159en\u00E1\u0161\u00ED v\u00FDznam bez spojky (m\u011Bs\u00EDc = st\u0159\u00EDbrn\u00FD tal\u00ED\u0159)."),
            Q("Co je p\u0159irovn\u00E1n\u00ED?",
                new[] { "Pou\u017Eit\u00ED spojky jako", "Opakov\u00E1n\u00ED slov", "R\u00FDm" },
                "P\u0159irovn\u00E1n\u00ED pou\u017E\u00EDv\u00E1 jako: b\u00EDl\u00FD jako sn\u00EDh."),
            Q("Co je bajka?",
                new[] { "Kr\u00E1tk\u00FD p\u0159\u00EDb\u011Bh se zv\u00ED\u0159aty a ponau\u010Den\u00EDm", "Historick\u00E1 pov\u011Bst", "B\u00E1se\u0148 o l\u00E1sce" },
                "V bajce vystupuj\u00ED zv\u00ED\u0159ata s lidsk\u00FDmi vlastnostmi a na konci je ponau\u010Den\u00ED."),
            Q("Co je pov\u011Bst?",
                new[] { "Vypr\u00E1v\u011Bn\u00ED o historick\u00E9 ud\u00E1losti", "Kr\u00E1tk\u00E1 b\u00E1se\u0148", "Divadeln\u00ED hra" },
                "Pov\u011Bst vypr\u00E1v\u00ED o v\u00FDznamn\u00FDch historick\u00FDch osob\u00E1ch \u010Di m\u00EDstech."),
            Q("Co je lyrika?",
                new[] { "Literatura vyjad\u0159uj\u00EDc\u00ED pocity", "Literatura s p\u0159\u00EDb\u011Bhem", "Divadeln\u00ED hra" },
                "Lyrika vyjad\u0159uje pocity a n\u00E1lady, \u010Dasto b\u00E1sn\u011B."),
            Q("Co je r\u00FDm?",
                new[] { "Zvukov\u00E1 shoda konc\u016F ver\u0161\u016F", "Opakov\u00E1n\u00ED na za\u010D\u00E1tku", "P\u0159irovn\u00E1n\u00ED" },
                "R\u00FDm je zvukov\u00E1 shoda na konci ver\u0161\u016F (n\u00E1hle - t\u00E1hle)."),
            Q("Co je anafora?",
                new[] { "Opakov\u00E1n\u00ED slova na za\u010D\u00E1tku ver\u0161\u016F", "Opakov\u00E1n\u00ED na konci", "P\u0159irovn\u00E1n\u00ED" },
                "Anafora opakuje stejn\u00E9 slovo na za\u010D\u00E1tku n\u00E1sleduj\u00EDc\u00EDch ver\u0161\u016F."),
            Q("Co je hyperbola?",
                new[] { "Zveli\u010Den\u00ED (nads\u00E1zka)", "Zjem\u011Bn\u00ED", "Opakov\u00E1n\u00ED" },
                "Hyperbola p\u0159eh\u00E1n\u00ED (stokr\u00E1t siln\u011Bj\u0161\u00ED)."),
            Q("Co je drama?",
                new[] { "Liter\u00E1rn\u00ED druh pro divadlo", "Kr\u00E1tk\u00E1 b\u00E1se\u0148", "Pov\u011Bst" },
                "Drama je ur\u010Deno pro divadeln\u00ED p\u0159edstaven\u00ED (komedie, trag\u00E9die)."),
            Q("Co je personifikace?",
                new[] { "P\u0159i\u0159azen\u00ED lidsk\u00FDch vlastnost\u00ED nev\u011Bcem", "Opakov\u00E1n\u00ED slov", "Zveli\u010Den\u00ED" },
                "Personifikace p\u0159i\u0159azuje lidsk\u00E9 vlastnosti v\u011Bcem (\u017Eidle zp\u00EDv\u00E1, v\u011Btr si \u0161ept\u00E1)."),
            Q("Kdy\u017E b\u00E1se\u0148 kon\u010D\u00ED ver\u0161e podobn\u011B, jde o:",
                new[] { "r\u00FDm", "metaforu", "bajku" },
                "Podobn\u00E9 konce ver\u0161\u016F tvo\u0159\u00ED r\u00FDm."),
        };
    }

    // ---- 9) Slovesne tridy ---------------------------------------------

    public static LessonTopic SlovesneTridy()
    {
        return new LessonTopic(
            "Slovesn\u00E9 t\u0159\u00EDdy",
            "P\u011Bt slovesn\u00FDch t\u0159\u00EDd a jejich vzory",
            "Tip: slovesn\u00E9 t\u0159\u00EDdy se ur\u010Duj\u00ED podle tvaru 3. osoby jednotn\u00E9ho \u010D\u00EDsla p\u0159\u00EDtomn\u00E9ho \u010Dasu (on \u010Dte - \u010Dtou).",
            new[]
            {
                "Co jsou slovesn\u00E9 t\u0159\u00EDdy",
                "1. t\u0159\u00EDda",
                "2. t\u0159\u00EDda",
                "3. t\u0159\u00EDda",
                "4. t\u0159\u00EDda",
                "5. t\u0159\u00EDda",
            },
            new[]
            {
                "Slovesa se d\u011Bl\u00ED do p\u011Bti t\u0159\u00EDd podle zakon\u010Den\u00ED 3. osoby jednotn\u00E9ho \u010D\u00EDsla. Ka\u017Ed\u00E1 t\u0159\u00EDda m\u00E1 vzory.",
                "1. t\u0159\u00EDda kon\u010D\u00ED na -e (nese): vzory nese, bere, \u010Dte, ma\u017Ee, pe\u010De, t\u0159e.",
                "2. t\u0159\u00EDda kon\u010D\u00ED na -ne (tiskne): tiskne, mine, \u010Dne, za\u010Dne, hne.",
                "3. t\u0159\u00EDda kon\u010D\u00ED na -je (kryje): kryje, kupuje, myje, \u0161ije.",
                "4. t\u0159\u00EDda kon\u010D\u00ED na -\u00ED (pros\u00ED): pros\u00ED, trp\u00ED, s\u00E1z\u00ED, voz\u00ED, d\u011Bl\u00E1 (star\u011B -\u00E1).",
                "5. t\u0159\u00EDda kon\u010D\u00ED na -\u00E1 (d\u011Bl\u00E1): vol\u00E1, m\u00E1, chv\u00E1l\u00ED, d\u011Bl\u00E1.",
            },
            SlovesneTridyBank(),
            TopicColors.Top(2), TopicColors.Bottom(2));
    }

    public static QuizQuestion[] SlovesneTridyBank()
    {
        return new QuizQuestion[]
        {
            Q("Kolik slovesn\u00FDch t\u0159\u00EDd m\u00E1 \u010De\u0161tina?",
                new[] { "P\u011Bt", "T\u0159i", "Sedm" },
                "\u010Ce\u0161tina m\u00E1 p\u011Bt slovesn\u00FDch t\u0159\u00EDd."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Enese\u201C?",
                new[] { "1. t\u0159\u00EDda", "2. t\u0159\u00EDda", "3. t\u0159\u00EDda" },
                "Nese kon\u010D\u00ED na -e a je vzorem 1. t\u0159\u00EDdy."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Etiskne\u201C?",
                new[] { "2. t\u0159\u00EDda", "1. t\u0159\u00EDda", "4. t\u0159\u00EDda" },
                "Tiskne kon\u010D\u00ED na -ne a je vzorem 2. t\u0159\u00EDdy."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Ekryje\u201C?",
                new[] { "3. t\u0159\u00EDda", "2. t\u0159\u00EDda", "5. t\u0159\u00EDda" },
                "Kryje kon\u010D\u00ED na -je a je vzorem 3. t\u0159\u00EDdy."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Epros\u00ED\u201C?",
                new[] { "4. t\u0159\u00EDda", "1. t\u0159\u00EDda", "3. t\u0159\u00EDda" },
                "Pros\u00ED kon\u010D\u00ED na -\u00ED a je vzorem 4. t\u0159\u00EDdy."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Ed\u011Bl\u00E1\u201C?",
                new[] { "5. t\u0159\u00EDda", "4. t\u0159\u00EDda", "2. t\u0159\u00EDda" },
                "D\u011Bl\u00E1 kon\u010D\u00ED na -\u00E1 a je vzorem 5. t\u0159\u00EDdy."),
            Q("Podle \u010Deho se ur\u010D\u00ED slovesn\u00E1 t\u0159\u00EDda?",
                new[] { "Podle 3. osoby jednotn\u00E9ho \u010D\u00EDsla p\u0159\u00EDtomn\u00E9ho \u010Dasu", "Podle minul\u00E9ho \u010Dasu", "Podle infinitivu" },
                "Rozhoduje tvar 3. osoby j. \u010D. p\u0159\u00EDt. \u010D. (on nese, on tiskne, on kryje)."),
            Q("Kter\u00FD vzor pat\u0159\u00ED do 1. t\u0159\u00EDdy?",
                new[] { "\u010Dte", "tiskne", "kryje" },
                "\u010Cte kon\u010D\u00ED na -e, pat\u0159\u00ED do 1. t\u0159\u00EDdy."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Ekupuje\u201C?",
                new[] { "3. t\u0159\u00EDda", "2. t\u0159\u00EDda", "4. t\u0159\u00EDda" },
                "Kupuje kon\u010D\u00ED na -je a pat\u0159\u00ED do 3. t\u0159\u00EDdy."),
            Q("Do kter\u00E9 t\u0159\u00EDdy pat\u0159\u00ED sloveso \u201Evoz\u00ED\u201C?",
                new[] { "4. t\u0159\u00EDda", "5. t\u0159\u00EDda", "1. t\u0159\u00EDda" },
                "Voz\u00ED kon\u010D\u00ED na -\u00ED a pat\u0159\u00ED do 4. t\u0159\u00EDdy."),
        };
    }

    // ---- 10) Vetne cleny -----------------------------------------------

    public static LessonTopic VetneCleny()
    {
        return new LessonTopic(
            "V\u011Btn\u00E9 \u010Dleny",
            "Ot\u00E1zky v\u011Btn\u00FDch \u010Dlen\u016F a rozv\u00EDjej\u00EDc\u00ED \u010Dleny",
            "Tip: u ka\u017Ed\u00E9ho \u010Dlenu v\u011Bty si \u0159ekni ot\u00E1zku: podm\u011Bt Kdo/Co, p\u0159\u00EDsudek Co d\u011Bl\u00E1, p\u0159edm\u011Bt p\u00E1dov\u00E1 ot\u00E1zka, ur\u010Den\u00ED Jak/Kde/Kdy.",
            new[]
            {
                "Podm\u011Bt",
                "P\u0159\u00EDsudek",
                "P\u0159edm\u011Bt",
                "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED",
                "P\u0159\u00EDvlastek",
                "Dopln\u011Bk",
            },
            new[]
            {
                "Podm\u011Bt odpov\u00EDd\u00E1 na Kdo? Co? (Karel \u010Dte).",
                "P\u0159\u00EDsudek \u0159\u00EDk\u00E1, co podm\u011Bt d\u011Bl\u00E1 (Karel \u010Dte).",
                "P\u0159edm\u011Bt odpov\u00EDd\u00E1 na p\u00E1dov\u00E9 ot\u00E1zky (p\u00ED\u0161e dopis - Co?), (dlu\u017E\u00ED bratrovi - Komu?).",
                "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED \u0159\u00EDk\u00E1 okolnosti: Jak? (ti\u0161e), Kde? (na zahrad\u011B), Kdy? (r\u00E1no).",
                "P\u0159\u00EDvlastek rozv\u00EDj\u00ED podstatn\u00E9 jm\u00E9no (kr\u00E1sn\u00E1 zahrada) a odpov\u00EDd\u00E1 Jak\u00FD? Kter\u00FD? \u010C\u00ED?",
                "Dopln\u011Bk dopl\u0148uje sloveso i podstatn\u00E9 jm\u00E9no (jmenovali ho \u0159editelem).",
            },
            VetneClenyBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] VetneClenyBank()
    {
        return new QuizQuestion[]
        {
            Q("Na jakou ot\u00E1zku odpov\u00EDd\u00E1 p\u0159\u00EDvlastek?",
                new[] { "Jak\u00FD? Kter\u00FD? \u010C\u00ED?", "Kdo? Co?", "Jak? Kde?" },
                "P\u0159\u00EDvlastek rozv\u00EDj\u00ED podstatn\u00E9 jm\u00E9no a odpov\u00EDd\u00E1 Jak\u00FD? Kter\u00FD? \u010C\u00ED?"),
            Q("Co je p\u0159edm\u011Bt ve v\u011Bt\u011B \u201EP\u00ED\u0161u dopis\u201C?",
                new[] { "dopis", "P\u00ED\u0161u", "nen\u00ED tam" },
                "Dopis odpov\u00EDd\u00E1 na Co? - je to p\u0159edm\u011Bt."),
            Q("Co je p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED m\u00EDsta ve v\u011Bt\u011B \u201ENa zahrad\u011B si hraj\u00ED d\u011Bti\u201C?",
                new[] { "na zahrad\u011B", "d\u011Bti", "hraj\u00ED" },
                "Na zahrad\u011B odpov\u00EDd\u00E1 na Kde? - je to p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED m\u00EDsta."),
            Q("Co je p\u0159\u00EDvlastek ve v\u011Bt\u011B \u201Ekr\u00E1sn\u00E1 zahrada\u201C?",
                new[] { "kr\u00E1sn\u00E1", "zahrada", "oboj\u00ED" },
                "Kr\u00E1sn\u00E1 rozv\u00EDj\u00ED podstatn\u00E9 jm\u00E9no zahrada - je to p\u0159\u00EDvlastek."),
            Q("Na jakou ot\u00E1zku odpov\u00EDd\u00E1 dopln\u011Bk?",
                new[] { "Kdo? Co? (po slovese)", "Jak\u00FD?", "Kdy?" },
                "Dopln\u011Bk se pt\u00E1 Kdo? Co? podobn\u011B jako p\u0159edm\u011Bt, ale dopl\u0148uje sloveso i jm\u00E9no."),
            Q("Co je podm\u011Bt ve v\u011Bt\u011B \u201EKarel \u010Dte knihu\u201C?",
                new[] { "Karel", "\u010Dte", "knihu" },
                "Na Kdo? odpov\u00EDd\u00E1 Karel - je to podm\u011Bt."),
            Q("Co je p\u0159\u00EDsudek ve v\u011Bt\u011B \u201EM\u011Bsto je velk\u00E9\u201C?",
                new[] { "je velk\u00E9", "M\u011Bsto", "nen\u00ED tam" },
                "Je velk\u00E9 \u0159\u00EDk\u00E1, jak\u00E9 m\u011Bsto je - je to p\u0159\u00EDsudek."),
            Q("Ve v\u011Bt\u011B \u201Edlu\u017E\u00ED bratrovi pen\u00EDze\u201C je \u201Ebratrovi\u201C:",
                new[] { "P\u0159edm\u011Bt v 3. p\u00E1d\u011B", "Podm\u011Bt", "P\u0159\u00EDsudek" },
                "Br\u00E1trovi odpov\u00EDd\u00E1 na Komu? - je to p\u0159edm\u011Bt."),
            Q("Co je \u201Ejmenovali ho \u0159editelem\u201C?",
                new[] { "V\u011Bta s dopln\u011Bkem", "V\u011Bta bez dopln\u011Bku", "V\u00FD\u010Det" },
                "\u0158editelem dopl\u0148uje sloveso i osobn\u00ED jm\u00E9no - je to dopln\u011Bk."),
            Q("Ve v\u011Bt\u011B \u201ETi\u0161e mluvil\u201C je \u201Eti\u0161e\u201C:",
                new[] { "P\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED zp\u016Fsobu", "P\u0159edm\u011Bt", "P\u0159\u00EDvlastek" },
                "Ti\u0161e odpov\u00EDd\u00E1 na Jak? - je to p\u0159\u00EDslove\u010Dn\u00E9 ur\u010Den\u00ED zp\u016Fsobu."),
        };
    }

    // ---- 11) Pravopisna cviceni ----------------------------------------

    public static LessonTopic PravopisnaCviceni()
    {
        return new LessonTopic(
            "Pravopisn\u00E1 cvi\u010Den\u00ED",
            "Procvi\u010Dov\u00E1n\u00ED i/y, \u011B a d\u011Bl\u011Bn\u00ED slov v \u010De\u0161tin\u011B",
            "Tip: p\u0159ed dopln\u011Bn\u00EDm se pod\u00EDvej, jestli jde o ko\u0159en slova (vyjmenovan\u00E1), nebo o koncovku.",
            new[]
            {
                "Vyjmenovan\u00E1 slova",
                "Koncovky podstatn\u00FDch jmen",
                "Shoda podm\u011Btu",
                "P\u0159edpony s-, z-",
                "Skupiny b\u011B, p\u011B, v\u011B, m\u011B",
                "D\u011Bl\u011Bn\u00ED slov",
            },
            new[]
            {
                "Po b, f, l, m, p, s, v, z se y p\u00ED\u0161e u vyjmenovan\u00FDch slov: byt, b\u00FDt, fyzika, lysina, my\u0161lenka, py\u0161n\u00FD, syn, v\u00FDr, zvyk.",
                "V koncovk\u00E1ch se i/y \u0159\u00EDd\u00ED vzorem: \u017Eeny (y), mu\u017Ei (i). Podle vzoru se vol\u00ED spr\u00E1vn\u00E1 koncovka.",
                "Podm\u011Bt a p\u0159\u00EDsudek se shoduj\u00ED v rod\u011B a \u010D\u00EDsle: \u017Eeny \u0161ly, mu\u017Ei \u0161li, m\u011Bsta byla.",
                "S- znamen\u00E1 dohromady nebo sm\u011Br dol\u016F (sb\u011Bh, sestoupit). Z- je zm\u011Bna stavu (zb\u011B\u017Eet, ztratit).",
                "Skupiny b\u011B, p\u011B, v\u011B, m\u011B se p\u00ED\u0161\u00ED s \u011B: b\u011Bhat, p\u011Bt, v\u011Bt\u0161ina, m\u011Bsto.",
                "Slovo se na konci \u0159\u00E1dku d\u011Bl\u00ED podle slabik (kn\u00ED\u017Eka), ne uvnit\u0159 slabiky.",
            },
            PravopisnaCviceniBank(),
            TopicColors.Top(4), TopicColors.Bottom(4));
    }

    public static QuizQuestion[] PravopisnaCviceniBank()
    {
        return new QuizQuestion[]
        {
            Q("Kter\u00FD tvar slova \u201Ev\u00EDtr\u201C je spr\u00E1vn\u011B?",
                new[] { "v\u00EDtr", "v\u00FDtr", "vytr" },
                "V\u00EDtr - po v se p\u00ED\u0161e i (nen\u00ED to vyjmenovan\u00E9 slovo), proto je spr\u00E1vn\u011B s \u00ED."),
            Q("Dopl\u0148: \u201Es_n\u201C",
                new[] { "syn", "sin", "s\u00FDn" },
                "Syn je vyjmenovan\u00E9 slovo po s, p\u00ED\u0161e se s y."),
            Q("Dopl\u0148: \u201E_ysina\u201C",
                new[] { "lysina", "lisina", "lyzin\u00E1" },
                "Lysina - vyjmenovan\u00E9 slovo po l (lys\u00FD, l\u00FDko)."),
            Q("Dopl\u0148: \u201Em\u011B_t\u201C",
                new[] { "m\u011Bl", "mel", "m\u011Bel" },
                "M\u011Bl - b\u011B/hl\u00E1ska, spr\u00E1vn\u011B s \u011B."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y (d\u011Bti)?",
                new[] { "D\u011Bti si h\u00E1zely m\u00ED\u010Dem.", "D\u011Bti si h\u00E1zeli m\u00ED\u010Dem.", "D\u011Bti si h\u00E1zelo m\u00ED\u010Dem." },
                "D\u011Bti - \u017Eensk\u00FD rod mn.\u010D., p\u0159\u00EDsudek -y (h\u00E1zely)."),
            Q("Kter\u00E1 v\u011Bta m\u00E1 spr\u00E1vn\u011B psan\u00E9 i/y (mu\u017Ei)?",
                new[] { "Mu\u017Ei \u0161li dom\u016F.", "Mu\u017Ei \u0161ly dom\u016F.", "Mu\u017Eov\u00E9 \u0161ly dom\u016F." },
                "Mu\u017Ei - \u017Eivotn\u00ED mu\u017Esk\u00FD rod mn.\u010D., p\u0159\u00EDsudek -i (\u0161li)."),
            Q("Dopl\u0148: \u201E_zvyk\u201C",
                new[] { "zvyk", "zv\u00EDk", "zvik" },
                "Zvyk - vyjmenovan\u00E9 slovo po z, s y."),
            Q("Kter\u00E9 slovo je spr\u00E1vn\u011B?",
                new[] { "kv\u011Btina", "kvetina", "kv\u011Btyna" },
                "Kv\u011Btina - v\u011Bt = \u011B (kv\u011Btina, v\u011Bt\u0161ina)."),
            Q("Kter\u00E9 slovo m\u00E1 spr\u00E1vn\u011B p\u0159edponu s-?",
                new[] { "sb\u011Bh", "zb\u011Bh", "sb\u011Bh\u016F" },
                "Sb\u011Bh znamen\u00E1 sebrat dohromady - p\u0159edpona s-."),
        };
    }

    // ---- 12) Podstatna jmena -------------------------------------------

    public static LessonTopic PodstatnaJmena()
    {
        return new LessonTopic(
            "Podstatn\u00E1 jm\u00E9na",
            "Druhy podstatn\u00FDch jmen, sklo\u0148ov\u00E1n\u00ED a vzory",
            "Tip: druhy - konkr\u00E9tn\u00ED (st\u016Fl) vs abstraktn\u00ED (l\u00E1ska), vlastn\u00ED (Praha) vs obecn\u00E1 (m\u011Bsto), pomno\u017En\u00E1 (dve\u0159e).",
            new[]
            {
                "Druhy podstatn\u00FDch jmen",
                "Konkr\u00E9tn\u00ED a abstraktn\u00ED",
                "Vlastn\u00ED a obecn\u00E1",
                "Pomno\u017En\u00E1 \u010D\u00EDsla",
                "Sklo\u0148ov\u00E1n\u00ED",
                "Vzory",
            },
            new[]
            {
                "Podstatn\u00E1 jm\u00E9na ozna\u010Duj\u00ED osoby, zv\u00ED\u0159ata, v\u011Bci, rostliny, m\u00EDsta, vlastnosti a d\u011Bje.",
                "Konkr\u00E9tn\u00ED jsou hmotn\u00E9 (st\u016Fl), abstraktn\u00ED jsou nehmotn\u00E9 (l\u00E1ska, \u0161t\u011Bst\u00ED).",
                "Vlastn\u00ED jm\u00E9na ozna\u010Duj\u00ED konkr\u00E9tn\u00ED osobu/m\u00EDsto (Praha, Jan). Obecn\u00E1 jsou n\u00E1zvy druh\u016F (m\u011Bsto, mu\u017E).",
                "Pomno\u017En\u00E1 \u010D\u00EDsla se vyskytuj\u00ED jen v mno\u017En\u00E9m: dve\u0159e, kalhoty, V\u00E1noce.",
                "Sklo\u0148ov\u00E1n\u00ED m\u011Bn\u00ED tvar podle p\u00E1du: st\u016Fl - stolu - stolu - st\u016Fl - stole - stolu - stolem.",
                "Vzory: p\u00E1n, mu\u017E, p\u0159edseda, soudce (mu\u017Esk\u00E9); \u017Eena, r\u016F\u017Ee, p\u00EDse\u0148, kost (\u017Eensk\u00E9); m\u011Bsto, mo\u0159e, ku\u0159e, staven\u00ED (st\u0159edn\u00ED).",
            },
            PodstatnaJmenaBank(),
            TopicColors.Top(5), TopicColors.Bottom(5));
    }

    public static QuizQuestion[] PodstatnaJmenaBank()
    {
        return new QuizQuestion[]
        {
            Q("Kter\u00E9 je pomno\u017En\u00E9 \u010D\u00EDslo?",
                new[] { "kalhoty", "kniha", "pes" },
                "Kalhoty existuj\u00ED jen v mno\u017En\u00E9m \u010D\u00EDsle - jsou pomno\u017En\u00E1."),
            Q("Je \u201El\u00E1ska\u201C podstatn\u00E9 jm\u00E9no abstraktn\u00ED?",
                new[] { "Ano", "Ne", "Je to p\u0159\u00EDdavn\u00E9 jm\u00E9no" },
                "L\u00E1ska je abstraktn\u00ED (nehmotn\u00E1 vlastnost/\u010Di pocit), ne konkr\u00E9tn\u00ED v\u011Bc."),
            Q("Kter\u00E9 je vlastn\u00ED jm\u00E9no?",
                new[] { "Praha", "m\u011Bsto", "voda" },
                "Praha je vlastn\u00ED jm\u00E9no. M\u011Bsto a voda jsou obecn\u00E1."),
            Q("Jak\u00FD je vzor pro \u201E\u017Eena\u201C?",
                new[] { "\u017Eena", "mu\u017E", "m\u011Bsto" },
                "Podstatn\u00E9 jm\u00E9no \u017Eena sklo\u0148ujeme podle vzoru \u017Eena."),
            Q("Kter\u00FD vzor je st\u0159edn\u00ED?",
                new[] { "m\u011Bsto", "kost", "p\u00E1n" },
                "M\u011Bsto je st\u0159edn\u00ED vzor (dal\u0161\u00ED: mo\u0159e, ku\u0159e, staven\u00ED)."),
            Q("Jak\u00FD je 4. p\u00E1d slova \u201Est\u016Fl\u201C?",
                new[] { "st\u016Fl", "stolu", "stolem" },
                "St\u016Fl - stolu - stolu - st\u016Fl (4. p.) - stole - stolu - stolem."),
            Q("Kter\u00E9 slovo je podstatn\u00E9 jm\u00E9no konkr\u00E9tn\u00ED?",
                new[] { "st\u016Fl", "\u0161t\u011Bst\u00ED", "l\u00E1ska" },
                "St\u016Fl je hmotn\u00E1 v\u011Bc, je konkr\u00E9tn\u00ED. \u0160t\u011Bst\u00ED a l\u00E1ska jsou abstraktn\u00ED."),
            Q("Kolik p\u00E1d\u016F m\u00E1 slovo \u201Epes\u201C, kdy\u017E ho sklo\u0148ujeme?",
                new[] { "Sedm", "P\u011Bt", "Deset" },
                "Ka\u017Ed\u00E9 podstatn\u00E9 jm\u00E9no m\u00E1 v \u010De\u0161tin\u011B sedm p\u00E1d\u016F."),
            Q("Kter\u00FD vzor je mu\u017Esk\u00FD \u017Eivotn\u00ED?",
                new[] { "p\u00E1n", "hrad", "\u017Eena" },
                "P\u00E1n je mu\u017Esk\u00FD \u017Eivotn\u00FD vzor (dal\u0161\u00ED: mu\u017E, p\u0159edseda, soudce)."),
            Q("Kter\u00E9 podstatn\u00E9 jm\u00E9no je obecn\u00E9?",
                new[] { "m\u011Bsto", "Praha", "Vltava" },
                "M\u011Bsto je obecn\u00E9 jm\u00E9no - n\u00E1zev druhu. Praha a Vltava jsou vlastn\u00ED jm\u00E9na."),
        };
    }
}
