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
    public static void Save(Control control, string file)
    {
        using (var bmp = new Bitmap(Math.Max(1, control.Width), Math.Max(1, control.Height)))
        {
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var args = new System.Windows.Forms.PaintEventArgs(Graphics.FromImage(bmp), rect);
            typeof(AppScreen).GetMethod("OnPaintBackground",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(control, new object[] { args });
            typeof(AppScreen).GetMethod("OnPaint",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(control, new object[] { args });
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
}
