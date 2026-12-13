using System;
using System.IO;

namespace notatnik;

public static class NoteStore
{
    public static string Save(string title, string body, string projectDirectory)
    {
        var folder = Path.Combine(projectDirectory, "notatki");
        Directory.CreateDirectory(folder);

        var filename = $"notatka-{DateTime.Now:yyyyMMdd-HHmmssfff}.txt";
        var path = Path.Combine(folder, filename);
        File.WriteAllText(path, $"Tytuł: {title}{Environment.NewLine}{body}");
        return path;
    }
}
