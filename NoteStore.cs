using System;
using System.IO;
using System.Linq;
using System.Text;

namespace notatnik;

public static class NoteStore
{
    public static string Save(string title, string body, string projectDirectory)
    {
        var path = Path.Combine(projectDirectory, "notatki.md");
        var existing = File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : string.Empty;
        var entry = $"## {DateTime.Now:yyyy-MM-dd HH:mm} — {title}{Environment.NewLine}{body}";
        var content = string.IsNullOrEmpty(existing)
            ? entry
            : $"{entry}{Environment.NewLine}{Environment.NewLine}{existing}";
        File.WriteAllText(path, content, new UTF8Encoding(false));
        return path;
    }

    public static string[] LoadTitles(string projectDirectory)
    {
        var path = Path.Combine(projectDirectory, "notatki.md");
        if (!File.Exists(path))
        {
            return Array.Empty<string>();
        }

        return File.ReadLines(path, Encoding.UTF8)
            .Where(line => line.StartsWith("## ", StringComparison.Ordinal))
            .Select(line => line[3..])
            .ToArray();
    }
}
