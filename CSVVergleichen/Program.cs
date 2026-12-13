using System;
using System.IO;
using CSVSharedLibrary;
using System.Collections.Generic;

namespace CSVVergleichen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CSV-Dateien vergleichen");

            // Ask for the first CSV file
            Console.WriteLine("Geben Sie den Namen der ersten CSV-Datei ein:");
            string datei1 = Console.ReadLine()?.Trim().Trim('"') ?? "";

            // Check whether the first file exists
            if (!File.Exists(datei1))
            {
                Console.WriteLine("Die erste Datei wurde nicht gefunden!");
                return;
            }

            // Ask for the second CSV file
            Console.WriteLine("Geben Sie den Namen der zweiten CSV-Datei ein:");
            string datei2 = Console.ReadLine()?.Trim().Trim('"') ?? "";

            // Check whether the second file exists
            if (!File.Exists(datei2))
            {
                Console.WriteLine("Die zweite Datei wurde nicht gefunden!");
                return;
            }

            Console.WriteLine("Beide CSV-Dateien wurden gefunden.");

            // Read the contents of both CSV files
            string inhalt1 = File.ReadAllText(datei1);
            string inhalt2 = File.ReadAllText(datei2);

            // Convert CSV contents into rows and columns
            List<string[]> zeilen1 = CSVHelper.ParseCSVInhalt(inhalt1, ';');
            List<string[]> zeilen2 = CSVHelper.ParseCSVInhalt(inhalt2, ';');

            // Remove trailing empty rows
            CSVHelper.EntferneLeereZeilen(zeilen1);
            CSVHelper.EntferneLeereZeilen(zeilen2);

            Console.WriteLine("Beide CSV-Dateien wurden erfolgreich eingelesen.");

            // Find the maximum number of rows
            int maxZeilen = Math.Max(zeilen1.Count, zeilen2.Count);

            // Track whether differences were found
            bool unterschiedGefunden = false;

            // Compare all rows
            for (int i = 0; i < maxZeilen; i++)
            {
                // Get the current row from each file
                string[] werte1 = i < zeilen1.Count ? zeilen1[i] : new string[0];
                string[] werte2 = i < zeilen2.Count ? zeilen2[i] : new string[0];

                // Find the maximum number of columns
                int maxSpalten = Math.Max(werte1.Length, werte2.Length);

                // Compare all columns
                for (int j = 0; j < maxSpalten; j++)
                {
                    string wert1 = j < werte1.Length ? werte1[j] : null;
                    string wert2 = j < werte2.Length ? werte2[j] : null;

                    if (wert1 != wert2)
                    {
                        unterschiedGefunden = true;

                        Console.WriteLine($"Unterschied in Zeile {i + 1}, Spalte {j + 1}:");
                        Console.WriteLine($"Datei 1: {wert1 ?? "(fehlt)"}");
                        Console.WriteLine($"Datei 2: {wert2 ?? "(fehlt)"}");
                        Console.WriteLine();
                    }
                }
            }

            // Display a message if no differences were found
            if (!unterschiedGefunden)
            {
                Console.WriteLine("Die CSV-Dateien sind identisch.");
            }
            else
            {
                Console.WriteLine("Der Vergleich ist abgeschlossen.");
            }
        }
    }
}