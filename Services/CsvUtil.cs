using System.IO;
using System.Text;

namespace Assignment4Modified.Services;

// Reads and writes CSV text.
public static class CsvUtil
{
    private static readonly Encoding Utf8 = new UTF8Encoding(false);

    // Every data row as a list of fields. Skips the header row and blank lines.
    // Returns an empty list if the file doesn't exist.
    public static List<string[]> ReadRows(string path)
    {
        var rows = new List<string[]>();
        if (!File.Exists(path))
            return rows;

        bool isHeader = true;
        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            if (isHeader)
            {
                isHeader = false;
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
                continue;

            rows.Add(ParseLine(line));
        }

        return rows;
    }


    public static void WriteRows(string path, string[] header, IEnumerable<IEnumerable<string>> rows)
    {
        var lines = new List<string> { string.Join(",", header.Select(Escape)) };
        lines.AddRange(rows.Select(r => string.Join(",", r.Select(Escape))));

        string temp = path + ".tmp";
        try
        {
            File.WriteAllLines(temp, lines, Utf8);
            File.Move(temp, path, overwrite: true);
        }
        catch
        {
            try { File.Delete(temp); } catch { /* best effort */ }
            throw;
        }
    }

    // Splits one line into fields. Handles quoted fields, so "Chips, Salted" and "12"" Pizza" read correctly.
    // Inside quotes, "" means a literal quote.
    public static string[] ParseLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString());
        return fields.ToArray();
    }

    // Prepares a value for writing: quotes it if it contains a comma or quote, doubles inner quotes,
    // and replaces line breaks with spaces so each record stays on one line.
    public static string Escape(string? value)
    {
        value ??= "";
        value = value.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');

        if (value.Contains(',') || value.Contains('"'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";

        return value;
    }
}
