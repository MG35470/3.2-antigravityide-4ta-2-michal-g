using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ReloadNotes();
    }

    private static string GetProjectDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "notatnik.csproj")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return Environment.CurrentDirectory;
    }

    private void SaveNote_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleInput.Text ?? string.Empty;
        var body = BodyInput.Text ?? string.Empty;
        try
        {
            NoteStore.Save(title, body, GetProjectDirectory());
            StatusText.Text = "Zapisano";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
            return;
        }

        ReloadNotes();
    }

    private void ReloadNotes()
    {
        NotesList.Items.Clear();
        foreach (var title in NoteStore.LoadTitles(GetProjectDirectory()))
        {
            NotesList.Items.Add(title);
        }
    }
}