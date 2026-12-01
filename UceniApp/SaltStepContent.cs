using System;

/// <summary>
/// Postupne priklady pro soli. Prevod ze stareho formatu SaltStudy do noveho
/// obecneho StepBank - dva smery: z vzorce na nazev a z nazvu na vzorec.
/// </summary>
public static class SaltStepContent
{
    public static StepBank Build()
    {
        return new StepBank(
            "Z vzorce na n\u00E1zev",
            FromFormula(),
            "Z n\u00E1zvu na vzorec",
            FromName());
    }

    private static StepExample[] FromFormula()
    {
        SaltExample[] old = SaltExamples.FromFormula();
        StepExample[] result = new StepExample[old.Length];
        for (int i = 0; i < old.Length; i++)
        {
            result[i] = new StepExample(old[i].Task, "Zad\u00E1n\u00ED: vzorec", old[i].Answer,
                old[i].StepTitles, old[i].StepTexts);
        }
        return result;
    }

    private static StepExample[] FromName()
    {
        SaltExample[] old = SaltExamples.FromName();
        StepExample[] result = new StepExample[old.Length];
        for (int i = 0; i < old.Length; i++)
        {
            result[i] = new StepExample(old[i].Task, "Zad\u00E1n\u00ED: n\u00E1zev", old[i].Answer,
                old[i].StepTitles, old[i].StepTexts);
        }
        return result;
    }
}
