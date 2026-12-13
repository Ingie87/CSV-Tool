using System;
using System.IO;

namespace CSVTool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dateiname = "stundenplan.csv";

            // Check if the file exists
            if(!File.Exists(dateiname))
            {
                Console.WriteLine("Datei nicht gefunden.");
                return;
            }

            // Read all lines from the CSV file
            string[] zeilen = File.ReadAllLines(dateiname);

            // Get the number of columns from the first line
            if (zeilen.Length == 0)
            {
                Console.WriteLine("Die CSV-Datei ist leer.");
                return;
            }
            int anzahlSpalten = zeilen[0].Split(',').Length;

            // Store the width of each column
            int[] breiten = new int[anzahlSpalten];

            // Calculate the width of each column
            foreach (string zeile in zeilen)
            {
                // Split the line into columns by comma into columns
                string[] spalten = zeile.Split(',');

                // Check if the number of columns exceeds the expected number
                if (spalten.Length > anzahlSpalten)
                {
                    Console.WriteLine("Fehler: Zu viele Spalten.");
                    return;
                }
 
                for (int i = 0; i < spalten.Length; i++)
                {
                    if (spalten[i].Length > breiten[i])
                    {
                        breiten[i] = spalten[i].Length;
                    }
                }
            }

            // Display the CSV content in a formatted way
            foreach (string zeile in zeilen)
            {
                string[] spalten = zeile.Split(',');

                for (int i = 0; i < spalten.Length; i++)
                {
                    Console.Write(spalten[i].PadRight(breiten[i] + 2));
                }

                Console.WriteLine();
            }
        }
    }
}
