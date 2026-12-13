using notatnik;

var useFiveNotes = args.Contains("--five", StringComparer.Ordinal);
var rootDirectory = args.FirstOrDefault(argument => argument != "--five")
    ?? Path.Combine(Path.GetTempPath(), $"notatnik-capture-{Guid.NewGuid():N}");
Directory.CreateDirectory(rootDirectory);

var notes = useFiveNotes
    ? new[]
    {
        ("Zakupy", "mleko\nchleb"),
        ("Pomysł na projekt", "minutnik z historią sesji"),
        ("Plan", "sprawdzić zapis\nzachować kolejność"),
        ("Żółty tramwaj — Łódź", "gęś, źdźbło i łąka"),
        ("Piąty wpis", "ten wpis nie może nadpisać poprzednich")
    }
    : new[]
    {
        ("Zakupy", "mleko\nchleb"),
        ("Pomysł na projekt", "minutnik z historią sesji")
    };

var paths = notes
    .Select(note => NoteStore.Save(note.Item1, note.Item2, rootDirectory))
    .ToArray();

foreach (var path in paths.Distinct(StringComparer.Ordinal))
{
    if (!File.Exists(path))
    {
        throw new FileNotFoundException("The save probe did not create its expected file.", path);
    }

    Console.WriteLine($"--- {Path.GetRelativePath(rootDirectory, path)} ---");
    Console.WriteLine(File.ReadAllText(path));
}
