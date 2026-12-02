using System;
using System.Collections.Generic;

/// <summary>
/// Registr postupnych prikladu pro vsechny okruhy. Obrazovka uceni krok za krokem
/// si banku prikladu bere odtud podle nazvu okruhu. Kdyz okruh banku nema,
/// pripravi se jednoduchy obecny priklad z jeho pravidel.
/// </summary>
public static class StepContent
{
    private static Dictionary<string, StepBank> _banks;

    /// <summary>Vrati banku prikladu pro okruh (nikdy null).</summary>
    public static StepBank For(LessonTopic topic)
    {
        EnsureLoaded();
        StepBank bank;
        if (topic != null && _banks.TryGetValue(topic.Title, out bank))
        {
            return bank;
        }
        return Fallback(topic);
    }

    /// <summary>Ma okruh vlastni postupne priklady?</summary>
    public static bool HasBank(LessonTopic topic)
    {
        EnsureLoaded();
        StepBank bank;
        return topic != null && _banks.TryGetValue(topic.Title, out bank);
    }

    /// <summary>Pripravi banky prikladu (jen jednou).</summary>
    private static void EnsureLoaded()
    {
        if (_banks != null) return;
        _banks = new Dictionary<string, StepBank>();
        Add(CzechStepContent.Build(_banks));
        Add(ChemistryStepContent.Build(_banks));
        Add(MathStepContent.Build(_banks));
        Add(PhysicsStepContent.Build(_banks));
        Add(HistoryStepContent.Build(_banks));
        Add(GeographyStepContent.Build(_banks));
    }

    private static void Add(Dictionary<string, StepBank> source)
    {
        // Nejdriv si udelame kopii paru, protoze do _banks prubezne piseme -
        // prochazet kolekci, kterou menime, by spadlo.
        var pairs = new List<KeyValuePair<string, StepBank>>();
        foreach (KeyValuePair<string, StepBank> pair in source)
        {
            pairs.Add(pair);
        }
        foreach (KeyValuePair<string, StepBank> pair in pairs)
        {
            _banks[pair.Key] = pair.Value;
        }
    }

    /// <summary>
    /// Zalozni banka z pravidel okruhu - kazdy bod pravidla je jeden krok.
    /// Takze i okruh bez prikladu ma uceni krok za krokem se sipkami.
    /// </summary>
    private static StepBank Fallback(LessonTopic topic)
    {
        if (topic == null)
        {
            return new StepBank("Krok za krokem", new StepExample[0]);
        }
        int count = topic.RuleTitles.Length;
        string[] titles = new string[count];
        string[] texts = new string[count];
        for (int i = 0; i < count; i++)
        {
            titles[i] = topic.RuleTitles[i];
            texts[i] = topic.Rules[i];
        }
        StepExample[] examples = new StepExample[1];
        examples[0] = new StepExample(topic.Title, "T\u00E9ma: " + topic.Title,
            "Projdi v\u0161echny body - a\u0165 ti nic neute\u010De.", titles, texts);
        return new StepBank("Cel\u00FD postup", examples);
    }
}
