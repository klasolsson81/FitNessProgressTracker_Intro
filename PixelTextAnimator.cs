using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Threading;


// Hanterar den stora pixel-text-animationen ("FITNESS PROGRESS TRACKER").
// Använder Canvas för att rita ut pixel-kartor i slumpmässig ordning.
public class PixelTextAnimator
{
    // --- Pixel-kartor för texten ---
    // Varje 'X' representerar en pixel som ska ritas.


    private readonly string[] _pixelMapFitness = new string[]
    {
" XXXXXXXX XXXX XXXXXXXX XX    XX XXXXXXXX  XXXXXX   XXXXXX  ",
" XX        XX     XX    XXX   XX XX       XX    XX XX    XX ",
" XX        XX     XX    XXXX  XX XX       XX       XX       ",
" XXXXXX    XX     XX    XX XX XX XXXXXX    XXXXXX   XXXXXX  ",
" XX        XX     XX    XX  XXXX XX             XX       XX ",
" XX        XX     XX    XX   XXX XX       XX    XX XX    XX ",
" XX       XXXX    XX    XX    XX XXXXXXXX  XXXXXX   XXXXXX  "
    };

    private readonly string[] _pixelMapProgress = new string[]
    {
" XXXXXXXX  XXXXXXXX   XXXXXXX   XXXXXX   XXXXXXXX  XXXXXXXX  XXXXXX   XXXXXX  ",
" XX     XX XX     XX XX     XX XX    XX  XX     XX XX       XX    XX XX    XX ",
" XX     XX XX     XX XX     XX XX        XX     XX XX       XX       XX       ",
" XXXXXXXX  XXXXXXXX  XX     XX XX   XXXX XXXXXXXX  XXXXXX    XXXXXX   XXXXXX  ",
" XX        XX   XX   XX     XX XX    XX  XX   XX   XX             XX       XX ",
" XX        XX    XX  XX     XX XX    XX  XX    XX  XX       XX    XX XX    XX ",
" XX        XX     XX  XXXXXXX   XXXXXX   XX     XX XXXXXXXX  XXXXXX   XXXXXX  "
    };

    private readonly string[] _pixelMapTracker = new string[]
    {
" XXXXXXXX XXXXXXXX     XXX     XXXXXX  XX    XX XXXXXXXX XXXXXXXX  ",
"   XX     XX     XX   XX XX   XX    XX XX   XX  XX       XX     XX  ",
"   XX     XX     XX  XX   XX  XX       XX  XX   XX       XX     XX  ",
"   XX     XXXXXXXX  XX     XX XX       XXXXX    XXXXXX   XXXXXXXX   ",
"   XX     XX   XX   XXXXXXXXX XX       XX  XX   XX       XX   XX    ",
"   XX     XX    XX  XX     XX XX    XX XX   XX  XX       XX    XX   ",
"   XX     XX     XX XX     XX  XXXXXX  XX    XX XXXXXXXX XX     XX  "
    };

    private readonly Color BackgroundColor = Color.Black;
    private static readonly Random _rng = new Random();


    // Huvudmetod som kör hela pixel-text-animationen.

    public void Run()
    {

        AnsiConsole.Cursor.Hide();

        // Ställ in dimensioner för vår canvas
        int canvasWidth = 90;
        int canvasHeight = 45;

        var canvas = new Canvas(canvasWidth, canvasHeight);
        ClearCanvas(canvas, BackgroundColor); // Nollställ canvasen före start


        try
        {
            AnsiConsole.Live(canvas)
                .Start(ctx =>
                {
                    // Animera varje ord sekventiellt med olika färger
                    AnimateSingleWord(ctx, canvas, _pixelMapFitness, Color.GreenYellow, 2, 2);
                    Thread.Sleep(500);
                    AnimateSingleWord(ctx, canvas, _pixelMapProgress, Color.Cyan1, 2, 17);
                    Thread.Sleep(500);
                    AnimateSingleWord(ctx, canvas, _pixelMapTracker, Color.Orange1, 2, 32);
                });
        }
        catch (Exception ex)
        {
            // Om något går fel, skriv ut felet snyggt
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths);
        }
        finally
        {
            Thread.Sleep(750); // Låt slutresultatet visas en kort stund
            AnsiConsole.Cursor.Show();
        }
    }

    // Animerar en enskild pixel-karta ("ord") på canvasen.
    private void AnimateSingleWord(LiveDisplayContext ctx, Canvas canvas, string[] map, Color color, int offsetX, int offsetY)
    {
        // 1. Samla alla pixlar som ska ritas
        var allPixels = new List<(int x, int y)>();
        for (int y = 0; y < map.Length; y++)
        {
            int currentLineWidth = map[y].Length;
            for (int x = 0; x < currentLineWidth; x++)
            {
                // Säkerhetskoll (guard clause) för att undvika IndexOutOfRangeException
                if (map[y][x] == 'X')
                {
                    allPixels.Add((x + offsetX, y + offsetY));
                }
            }
        }

        // 2. Blanda ordningen för en "reveal"-effekt
        Shuffle(allPixels);

        // 3. Rita ut pixlarna i små batcher
        int batchSize = 10;
        for (int i = 0; i < allPixels.Count; i++)
        {
            var (x, y) = allPixels[i];

            // Säkerhetskoll för att undvika att rita utanför canvas
            if (x >= 0 && x < canvas.Width && y >= 0 && y < canvas.Height)
            {
                canvas.SetPixel(x, y, color);
            }

            // Uppdatera skärmen efter varje batch
            if (i % batchSize == 0)
            {
                ctx.UpdateTarget(canvas);
                Thread.Sleep(40); // Styr animationens hastighet
            }
        }
        ctx.UpdateTarget(canvas); // Rita sista batchen
    }

    // Rensar hela canvasen till en specifik färg.

    private void ClearCanvas(Canvas canvas, Color color)
    {
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                canvas.SetPixel(x, y, color);
            }
        }
    }


    // En standard Fisher-Yates-algoritm för att blanda en lista.

    private static void Shuffle<T>(IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = _rng.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }
}