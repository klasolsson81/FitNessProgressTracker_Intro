using Spectre.Console;
using System;


public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            // 1. Sätt upp konsolmiljön
            AnsiConsole.Clear();
            ShowFullscreenWarning(); 

            // 2. Kör huvudanimationerna
            PixelTextAnimator textIntro = new PixelTextAnimator();
            textIntro.Run();

            CreditAnimator credits = new CreditAnimator();
            credits.Run();
        }
        catch (Exception ex)
        {
            // Fångar alla oväntade fel från animationerna
            AnsiConsole.MarkupLine("[bold red]Ett fel inträffade under intro-sekvensen:[/]");
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths);
        }
        finally
        {
            // Detta block körs ALLTID, oavsett om introt lyckades eller kraschade.
            AnsiConsole.MarkupLine("\n\n[dim italic]Tryck på valfri tangent för att starta appen...[/]");
            Console.ReadKey(true);
            AnsiConsole.Clear();

            AnsiConsole.MarkupLine("[bold yellow]Välkommen till Fitness Progress Tracker![/]");
        }
    }


    // Visar en blinkande varning som uppmanar användaren att maximera fönstret.

    private static void ShowFullscreenWarning()
    {
        var textStyle = new Style(Color.Yellow, decoration: Decoration.RapidBlink);

        AnsiConsole.Write(new Align(
            new Text("\n\n\n\n\nKÖR APPEN I FULLSKÄRMSLÄGE ELLER TRYCK ALT+ENTER!", textStyle),
            HorizontalAlignment.Center,
            VerticalAlignment.Bottom
        ));
        AnsiConsole.MarkupLine("\n\n[dim italic]Tryck på valfri tangent för att starta...[/]");
        Console.ReadKey(true);
        AnsiConsole.Clear();
    }
}