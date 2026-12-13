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

if (useFiveNotes)
{
    var file = File.ReadAllText(paths[^1], System.Text.Encoding.UTF8);
    var entries = file.Split(
        $"{Environment.NewLine}{Environment.NewLine}",
        StringSplitOptions.RemoveEmptyEntries);
    var actualTitles = NoteStore.LoadTitles(rootDirectory)
        .Select(header => header[(header.IndexOf(" — ", StringComparison.Ordinal) + 3)..])
        .ToArray();
    var expectedTitles = notes.Reverse().Select(note => note.Item1).ToArray();

    if (entries.Length != notes.Length || !actualTitles.SequenceEqual(expectedTitles))
    {
        throw new InvalidDataException("Five saves did not preserve all entries in newest-first order.");
    }

    if (!file.Contains("Żółty tramwaj — Łódź", StringComparison.Ordinal)
        || !file.Contains("gęś, źdźbło i łąka", StringComparison.Ordinal))
    {
        throw new InvalidDataException("Polish characters were not preserved in the saved file.");
    }

    var normalizedFile = file.Replace("\r\n", "\n", StringComparison.Ordinal);
    if (!normalizedFile.Contains("sprawdzić zapis\nzachować kolejność", StringComparison.Ordinal))
    {
        throw new InvalidDataException("A multiline note body was not preserved.");
    }
}

foreach (var path in paths.Distinct(StringComparer.Ordinal))
{
    if (!File.Exists(path))
    {
        throw new FileNotFoundException("The save probe did not create its expected file.", path);
    }

    Console.WriteLine($"--- {Path.GetRelativePath(rootDirectory, path)} ---");
    Console.WriteLine(File.ReadAllText(path));
}
