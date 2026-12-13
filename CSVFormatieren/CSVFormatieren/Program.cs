using System;
using System.IO;
using CSVSharedLibrary;
using System.Collections.Generic;

namespace CSVFormatieren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CSV-Datei formatieren");

            // Ask for the CSV filename
            Console.WriteLine("Geben Sie den Namen der CSV-Datei ein:");
            string dateiname = Console.ReadLine()?.Trim().Trim('"');

            // Check whether the filename is valid
            if (string.IsNullOrWhiteSpace(dateiname))
            {
                Console.WriteLine("Ungültiger Dateiname!");
                return;
            }

            // Add .csv if necessary
            if (!dateiname.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                dateiname += ".csv";
            }

            // Check whether the file exists
            if (!File.Exists(dateiname))
            {
                Console.WriteLine("Die Datei wurde nicht gefunden!");
                return;
            }

            // Read the entire CSV file as text
            string csvInhalt = File.ReadAllText(dateiname);

            Console.WriteLine("Die CSV-Datei wurde erfolgreich geladen.");

            // Ask the user to select a separator
            Console.WriteLine("\nWählen Sie ein Trennzeichen:");
            Console.WriteLine("1 - Komma (,)");
            Console.WriteLine("2 - Semikolon (;)");
            Console.WriteLine("3 - Tabulator");
            Console.WriteLine("4 - Doppelpunkt (:)");
            Console.WriteLine("5 - Leerzeichen");

            string auswahl = Console.ReadLine();

            char trennzeichen;

            switch (auswahl)
            {
                case "1":
                    trennzeichen = ',';
                    break;
                case "2":
                    trennzeichen = ';';
                    break;
                case "3":
                    trennzeichen = '\t';
                    break;
                case "4":
                    trennzeichen = ':';
                    break;
                case "5":
                    trennzeichen = ' ';
                    break;
                default:
                    Console.WriteLine("Ungültige Auswahl!");
                    return;
            }

            // Ask how quotation marks should be used
            Console.WriteLine("\nWählen Sie die Feldbegrenzung:");
            Console.WriteLine("1 - Immer");
            Console.WriteLine("2 - Nur bei Bedarf");

            string begrenzung = Console.ReadLine();

            bool immerAnfuehrungszeichen;

            switch (begrenzung)
            {
                case "1":
                    immerAnfuehrungszeichen = true;
                    break;

                case "2":
                    immerAnfuehrungszeichen = false;
                    break;

                default:
                    Console.WriteLine("Ungültige Auswahl!");
                    return;
            }

            Console.WriteLine($"Gewähltes Trennzeichen: '{trennzeichen}'");
            Console.WriteLine($"Anführungszeichen immer verwenden: {immerAnfuehrungszeichen}");

            // Read all CSV records using the original separator
            List<string[]> zeilen = CSVHelper.ParseCSVInhalt(csvInhalt, ',');

            // Create a list for the formatted CSV lines
            List<string> neueZeilen = new List<string>();

            // Convert each CSV record
            foreach (string[] werte in zeilen)
            {
                // Format each value
                for (int i = 0; i < werte.Length; i++)
                {
                    werte[i] = CSVHelper.FormatCSV(
                        werte[i],
                        trennzeichen,
                        immerAnfuehrungszeichen);
                }

                // Join the formatted values
                neueZeilen.Add(string.Join(trennzeichen.ToString(), werte));
            }

            // Ask whether to overwrite the file or create a new one
            Console.WriteLine("\nWie möchten Sie die CSV-Datei speichern?");
            Console.WriteLine("1 - Originaldatei überschreiben");
            Console.WriteLine("2 - Neue Datei erstellen");

            string speicherAuswahl = Console.ReadLine() ?? "";

            string neuerDateiname;

            switch (speicherAuswahl)
            {
                case "1":
                    neuerDateiname = dateiname;
                    break;

                case "2":
                    Console.WriteLine("Geben Sie den Namen der neuen CSV-Datei ein:");
                    neuerDateiname = Console.ReadLine()?.Trim().Trim('"') ?? "";

                    if (string.IsNullOrWhiteSpace(neuerDateiname))
                    {
                        Console.WriteLine("Ungültiger Dateiname!");
                        return;
                    }

                    if (!neuerDateiname.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        neuerDateiname += ".csv";
                    }

                    break;

                default:
                    Console.WriteLine("Ungültige Auswahl!");
                    return;
            }

            // Check whether the destination file already exists
            if (File.Exists(neuerDateiname))
            {
                Console.WriteLine($"Die Datei '{neuerDateiname}' existiert bereits.");
                Console.WriteLine("Möchten Sie die Datei überschreiben? (j/n)");

                string antwort = Console.ReadLine() ?? "";

                if (antwort.ToLower() != "j")
                {
                    Console.WriteLine("Die Datei wurde nicht überschrieben.");
                    return;
                }
            }

            // Save the formatted CSV data
            try
            {
                File.WriteAllLines(neuerDateiname, neueZeilen);

                Console.WriteLine("Die CSV-Datei wurde erfolgreich gespeichert.");
            }
            catch (IOException)
            {
                Console.WriteLine("Fehler beim Speichern der CSV-Datei!");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Keine Berechtigung zum Speichern der Datei!");
            }
        }
    }
}
