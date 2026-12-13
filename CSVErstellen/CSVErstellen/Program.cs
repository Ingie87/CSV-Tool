using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using CSVSharedLibrary;

namespace CSVErstellen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask for the number of columns
            Console.WriteLine("Geben Sie die Anzahl der Spalten ein:");

            // Check whether the number of columns is valid
            if (!int.TryParse(Console.ReadLine(), out int spaltenNum) || spaltenNum <= 0)
            {
                Console.WriteLine("Ungültige Anzahl an Spalten!");
                return;
            }

            // Create an array for the column names
            string[] spaltennamen = new string[spaltenNum];

            // Ask the user to enter the column names
            for (int i = 0; i < spaltenNum; i++)
            {
                Console.WriteLine($"Geben Sie den Namen für Spalte {i + 1} ein:");
                spaltennamen[i] = Console.ReadLine();
            }

            // Ask for the number of rows
            Console.WriteLine("Geben Sie die Anzahl der Zeilen ein:");

            // Check whether the number of rows is valid
            if (!int.TryParse(Console.ReadLine(), out int zeilenNum) || zeilenNum <= 0)
            {
                Console.WriteLine("Ungültige Anzahl an Zeilen!");
                return;
            }

            // Create an list for the CSV rows
            List<string[]> zeilen = new List<string[]>();

            // Ask the user to enter the values
            for (int i = 0; i < zeilenNum; i++)
            {
                string[] werte = new string[spaltenNum];

                for (int j = 0; j < spaltenNum; j++)
                {
                    Console.WriteLine($"Zeile {i + 1}, Spalte {j + 1}:");
                    werte[j] = Console.ReadLine() ?? "";
                }

                zeilen.Add(werte);
            }

            // Create an array to store the width of each column
            int[] spaltenBreiten = new int[spaltenNum];

            // Calculate the column widths
            for (int j = 0; j < spaltenNum; j++)
            {
                spaltenBreiten[j] = spaltennamen[j].Length;

                foreach (string[] zeile in zeilen)
                {
                    if (zeile[j].Length > spaltenBreiten[j])
                    {
                        spaltenBreiten[j] = zeile[j].Length;
                    }
                }
            }

            // Display the formatted table
            Console.WriteLine("\nCSV-Daten:");

            // Display the column names
            for (int j = 0; j < spaltenNum; j++)
            {
                Console.Write(spaltennamen[j].PadRight(spaltenBreiten[j] + 2));
            }
            Console.WriteLine();

            // Display all rows
            foreach (string[] zeile in zeilen)
            {
                for (int j = 0; j < spaltenNum; j++)
                {
                    Console.Write(zeile[j].PadRight(spaltenBreiten[j] + 2));
                }
                Console.WriteLine();
            }

            // Create a list for the CSV file
            List<string> csvZeilen = new List<string>();

            // Add the column names
            csvZeilen.Add(string.Join(",", spaltennamen.Select(CSVHelper.FormatCSV)));

            // Add all rows
            foreach (string[] zeile in zeilen)
            {
                csvZeilen.Add(string.Join(",", spaltennamen.Select(CSVHelper.FormatCSV)));
            }

            // Ask the user for the file name
            Console.WriteLine("Geben Sie den Namen der CSV-Datei ein:");
            string dateiname = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(dateiname))
            {
                Console.WriteLine("Ungültiger Dateiname. Das Programm wird beendet.");
                return;
            }

            // Add the .csv if necessary
            if (!dateiname.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                dateiname += ".csv";
            }

            // Check whether the file already exists
            if (File.Exists(dateiname))
            {
                Console.WriteLine($"Die Datei '{dateiname}' existiert bereits.");
                Console.WriteLine("Möchten Sie die Datei überschreiben? (j/n)");

                string antwort = Console.ReadLine();

                if (antwort.ToLower() != "j")
                {
                    Console.WriteLine("Datei wird nicht überschrieben.");
                    return;
                }
            }

            // Save the CSV file
            File.WriteAllLines(dateiname, csvZeilen);

            Console.WriteLine($"Die Datei '{dateiname}' wurde erfolgreich gespeichert.");
        }
    }
}
