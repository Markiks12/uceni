using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

/// <summary>
/// Pomocne metody jen pro vyvoj a overovani vzhledu - aplikace je nepouziva.
/// Ulozi obrazovku do PNG, aby se dalo zkontrolovat rozvrzeni i bez otevreneho
/// okna a bez prekryvajicich oken.
/// </summary>
public static class DevTools
{
    /// <summary>Nacti obrazovku z okna (prvni ovladaci prvek), kdyz je v nem jen jedna.</summary>
    public static Control ScreenOf(Form form)
    {
        if (form == null) return null;
        Control first = null;
        foreach (Control c in form.Controls)
        {
            if (c is AppScreen)
            {
                if (first != null) return null;
                first = c;
            }
        }
        return first;
    }

    public static void Save(Control control, string file)
    {
        // Form se kresli pres DrawToBitmap (vcetne deti, napr. panelu nastaveni).
        if (control is Form)
        {
            using (var bmp = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height)))
            {
                control.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                bmp.Save(file, ImageFormat.Png);
            }
            return;
        }

        // Cela obrazovka vcetne obsahu a pripadneho panelu nastaveni.
        using (var bmp = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height)))
        {
            var screen = control as AppScreen;
            if (screen != null)
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    AppScreen.PaintComplete(screen, g, new Rectangle(0, 0, bmp.Width, bmp.Height));
                }
            }
            else
            {
                control.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
            }
            bmp.Save(file, ImageFormat.Png);
        }
    }

    /// <summary>Volani privatni metody obrazovky (napr. OnTileClick 8 nebo CardBounds 0).</summary>
    public static object Call(object o, string method, int argument)
    {
        return o.GetType().GetMethod(method,
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public)
            .Invoke(o, new object[] { argument });
    }

    /// <summary>Volani privatni metody bez parametru.</summary>
    public static object Run(object o, string method)
    {
        return o.GetType().GetMethod(method,
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public)
            .Invoke(o, null);
    }

    /// <summary>Najde otevreny panel nastaveni v okne (nebo null).</summary>
    public static object FindSettings(Form form)
    {
        if (form == null) return null;
        for (int i = form.Controls.Count - 1; i >= 0; i--)
        {
            Control panel = form.Controls[i];
            if (panel.GetType().Name == "ThemeSettingsOverlay") return panel;
        }
        return null;
    }

    /// <summary>Prepnuti svetleho/tmaveho rezimu primo v otevrenem panelu.</summary>
    public static bool SetDarkInPanel(Form form, bool dark)
    {
        object panel = FindSettings(form);
        if (panel == null) return false;
        panel.GetType().GetMethod("SetDark",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
            .Invoke(panel, new object[] { dark });
        return true;
    }

    /// <summary>Zavreni otevreneho panelu nastaveni.</summary>
    public static bool ClosePanelOf(Form form)
    {
        object panel = FindSettings(form);
        if (panel == null) return false;
        panel.GetType().GetMethod("ClosePanel",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
            .Invoke(panel, null);
        return true;
    }

    /// <summary>
    /// Snimek obrazovky s otevrenym panelem nastaveni. Animace panelu se nejdriv
    /// dobehne, aby snimek zachytil hotovy panel, ne rozpracovany.
    /// </summary>
    public static bool SnapSettings(Form form, Control screen, string file)
    {
        object panel = FindSettings(form);
        if (panel == null) return false;
        var tick = panel.GetType().GetMethod("Tick",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        for (int i = 0; i < 14; i++)
        {
            tick.Invoke(panel, null);
        }
        Save(screen, file);
        return true;
    }
}
