using System;

/// <summary>
/// Jeden priklad do uceni krok za krokem. Ma zadani, vysledek a kroky, ktere
/// ukazuji, jak se k vysledku dojde. Kazdy krok ma titulek a vysvetleni.
/// </summary>
public sealed class StepExample
{
    public string Task;        // co je zadano (napr. "2x + 3 = 11" nebo "CaCl2")
    public string TaskLabel;   // mala popisek nad zadanim (napr. "Zadani: rovnice")
    public string Answer;      // vysledek
    public string[] StepTitles;
    public string[] StepTexts;

    public StepExample(string task, string taskLabel, string answer, string[] stepTitles, string[] stepTexts)
    {
        Task = task;
        TaskLabel = taskLabel;
        Answer = answer;
        StepTitles = stepTitles;
        StepTexts = stepTexts;
    }
}

/// <summary>
/// Banka prikladu pro jeden okruh. Kazdy okruh ma skupinu prikladu; u nekterych
/// okruhu se da prepinat mezi dvema smery (napr. u soli z vzorce na nazev a zpet).
/// Okruhy bez druheho smeru maji jen jednu skupinu.
/// </summary>
public sealed class StepBank
{
    public string FirstLabel;      // popisek prvniho smeru (napr. "Z vzorce na nazev")
    public string SecondLabel;     // popisek druheho smeru - null, kdyz druhy smer neni
    public StepExample[] First;
    public StepExample[] Second;

    public StepBank(string firstLabel, StepExample[] first)
    {
        FirstLabel = firstLabel;
        SecondLabel = null;
        First = first;
        Second = null;
    }

    public StepBank(string firstLabel, StepExample[] first, string secondLabel, StepExample[] second)
    {
        FirstLabel = firstLabel;
        SecondLabel = secondLabel;
        First = first;
        Second = second;
    }

    /// <summary>Ma okruh dva smery (prepinac)?</summary>
    public bool HasDirections
    {
        get { return Second != null; }
    }
}

/// <summary>
/// Sestavi pomocny priklad: zkratka pro kratky zapis v obsahovych souborech.
/// </summary>
public static class StepHelp
{
    /// <summary>Jeden priklad s krokem - titulek a vysvetleni.</summary>
    public static StepExample Ex(string task, string label, string answer,
        string[] titles, string[] texts)
    {
        return new StepExample(task, label, answer, titles, texts);
    }
}
