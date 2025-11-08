using Spectre.Console;
using System.Collections.Generic;
using System.Text;
using System.Threading;


// Hanterar "credit"-animationen som skriver ut teamets namn
// och medlemmar med en "typewriter"-effekt.

public class CreditAnimator
{
    // --- Konfiguration ---
    private readonly string _teamName = "Team 7 — The Debuggers";
    private readonly List<string> _memberNames = new List<string>
    {
        "Klas Olsson",
        "Mohammed Yusur",
        "Sacad Elmi",
        "Sajad Azizi",
        "Yonis Bashir"
    };

    // Definerar de olika färgerna som används i animationen
    private readonly Color _teamColor = Color.Magenta1;
    private readonly Color _baseColor = Color.White;
    private readonly Color _highlightColor = Color.DarkCyan;

    // Definerar hastigheten på animationen
    private readonly int _charAnimationDelay = 75;
    private readonly int _namePauseDelay = 150;


    // Huvudmetod som kör "typewriter"-animationen för credits.
    public void Run()
    {
        AnsiConsole.Cursor.Hide();

        try
        {
            // Starta Live-vyn med en initial "tom" markup
            AnsiConsole.Live(BuildMarkup(-1, -1))
                .Start(ctx =>
                {
                    // Yttre loop: Går igenom varje namn i listan
                    for (int nameIndex = 0; nameIndex < _memberNames.Count; nameIndex++)
                    {
                        string currentName = _memberNames[nameIndex];

                        // Inre loop: Går igenom varje bokstav i namnet
                        for (int charIndex = 0; charIndex <= currentName.Length; charIndex++)
                        {
                            // Uppdatera skärmen med den nya "framen"
                            ctx.UpdateTarget(BuildMarkup(nameIndex, charIndex));

                            if (charIndex < currentName.Length)
                            {
                                Thread.Sleep(_charAnimationDelay);
                            }
                        }
                        Thread.Sleep(_namePauseDelay); // Paus mellan namnen
                    }
                });
        }
        catch (Exception ex)
        {
            // Fånga eventuella fel och skriv ut dem
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths);
        }
        finally
        {
            // CRITICAL: Se ALLTID till att återställa cursorn.
            Thread.Sleep(500); // Låt slutresultatet visas en kort stund
            AnsiConsole.Cursor.Show();
        }
    }


    // Bygger hela text-blocket (alla namn) för en specifik "frame" av animationen.

    private Markup BuildMarkup(int animatingNameIndex, int animatingCharIndex)
    {
        var markupBuilder = new StringBuilder();

        // Lägg till mellanrum från föregående animation
        markupBuilder.AppendLine();
        markupBuilder.AppendLine();

        // 1. Lägg till Team-namnet (visas alltid)
        markupBuilder.AppendLine($"[{_teamColor.ToMarkup()} bold]{Markup.Escape(_teamName)}[/]");
        markupBuilder.AppendLine(); // Tom rad

        // 2. Loopa och bygg upp medlemsnamnen
        for (int i = 0; i < _memberNames.Count; i++)
        {
            if (i < animatingNameIndex)
            {
                // Namn som är färdiganimerade: Ritas i helvit färg
                markupBuilder.AppendLine($"[{_baseColor.ToMarkup()}]{Markup.Escape(_memberNames[i])}[/]");
            }
            else if (i == animatingNameIndex)
            {
                // Namnet som just nu animeras (skrivs ut)
                markupBuilder.AppendLine(GetAnimatedNameMarkup(_memberNames[i], animatingCharIndex));
            }
            // 'else' (namn som ännu inte animerats) är tom,
            // vilket skapar "typewriter"-effekten där de är osynliga.
        }

        return new Markup(markupBuilder.ToString());
    }

    // Bygger markup för ett enskilt namn som "skrivs ut".
    // Den sista bokstaven får en highlight-färg.

    private string GetAnimatedNameMarkup(string name, int highlightedIndex)
    {
        var sb = new StringBuilder();

        // Loopa bara upp till den bokstav som ska "markeras"
        for (int i = 0; i < name.Length; i++)
        {
            if (i > highlightedIndex)
            {
                break; // Avbryt loopen, vi ska inte rita resten av namnet än
            }

            string character = Markup.Escape(name[i].ToString());

            if (i == highlightedIndex)
            {
                // Detta är den "nya" bokstaven (vår "cursor")
                sb.Append($"[{_highlightColor.ToMarkup()} bold]{character}[/]");
            }
            else
            {
                // Detta är bokstäver som redan skrivits ut
                sb.Append($"[{_baseColor.ToMarkup()}]{character}[/]");
            }
        }
        return sb.ToString();
    }
}