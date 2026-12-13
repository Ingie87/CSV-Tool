using System.Collections.Generic;

namespace CSVSharedLibrary
{
    public class CSVHelper
    {
        // Format a value for a CSV file
        public static string FormatCSV(string wert)
        {
            string ergebnis = wert.Replace("\"", "\"\"");
            return "\"" + ergebnis + "\"";
        }

        // Format a CSV value using the selected separator
        public static string FormatCSV(string wert, char trennzeichen, bool immer)
        {
            // Check whether quotation marks are necessary
            bool brauchtAnfuehrungszeichen =
                immer ||
                wert.Contains(trennzeichen.ToString()) ||
                wert.Contains("\"") ||
                wert.Contains("\n") ||
                wert.Contains("\r");

            if (brauchtAnfuehrungszeichen)
            {
                string ergebnis = wert.Replace("\"", "\"\"");
                return "\"" + ergebnis + "\"";
            }

            return wert;
        }

        // Split a CSV line into individual values
        public static string[] ParseCSV(string zeile, char trennzeichen)
        {
            List<string> werte = new List<string>();
            string wert = "";
            bool inAnfuehrungszeichen = false;

            for (int i = 0; i < zeile.Length; i++)
            {
                char zeichen = zeile[i];

                if (zeichen == '"')
                {
                    // Handle two quotation marks inside a value
                    if (inAnfuehrungszeichen &&
                        i + 1 < zeile.Length &&
                        zeile[i + 1] == '"')
                    {
                        wert += '"';
                        i++;
                    }
                    else
                    {
                        inAnfuehrungszeichen = !inAnfuehrungszeichen;
                    }
                }
                else if (zeichen == trennzeichen && !inAnfuehrungszeichen)
                {
                    werte.Add(wert);
                    wert = "";
                }
                else
                {
                    wert += zeichen;
                }
            }

            werte.Add(wert);

            return werte.ToArray();
        }

        // Read complete CSV records, including line breaks inside values
        public static List<string[]> ParseCSVInhalt(string inhalt, char trennzeichen)
        {
            List<string[]> zeilen = new List<string[]>();
            List<string> werte = new List<string>();

            string wert = "";
            bool inAnfuehrungszeichen = false;

            for (int i = 0; i < inhalt.Length; i++)
            {
                char zeichen = inhalt[i];

                if (zeichen == '"')
                {
                    // Handle quotation marks inside a value
                    if (inAnfuehrungszeichen &&
                        i + 1 < inhalt.Length &&
                        inhalt[i + 1] == '"')
                    {
                        wert += '"';
                        i++;
                    }
                    else
                    {
                        inAnfuehrungszeichen = !inAnfuehrungszeichen;
                    }
                }
                else if (zeichen == trennzeichen && !inAnfuehrungszeichen)
                {
                    // End of a cell
                    werte.Add(wert);
                    wert = "";
                }
                else if ((zeichen == '\r' || zeichen == '\n') &&
                         !inAnfuehrungszeichen)
                {
                    // End of a record
                    werte.Add(wert);
                    zeilen.Add(werte.ToArray());

                    werte = new List<string>();
                    wert = "";

                    // Skip the second character of a Windows line break
                    if (zeichen == '\r' &&
                        i + 1 < inhalt.Length &&
                        inhalt[i + 1] == '\n')
                    {
                        i++;
                    }
                }
                else
                {
                    wert += zeichen;
                }
            }

            // Add the final record if it has not ended with a line break
            if (wert.Length > 0 || werte.Count > 0)
            {
                werte.Add(wert);
                zeilen.Add(werte.ToArray());
            }

            return zeilen;
        }

        // Remove empty records at the end of a CSV file
        public static void EntferneLeereZeilen(List<string[]> zeilen)
        {
            while (zeilen.Count > 0)
            {
                string[] letzteZeile = zeilen[zeilen.Count - 1];

                // Check whether all values in the last row are empty
                bool istLeer = true;

                foreach (string wert in letzteZeile)
                {
                    if (!string.IsNullOrWhiteSpace(wert))
                    {
                        istLeer = false;
                        break;
                    }
                }

                if (istLeer)
                {
                    zeilen.RemoveAt(zeilen.Count - 1);
                }
                else
                {
                    break;
                }
            }
        }

    }
}
