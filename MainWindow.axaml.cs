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

    private void SaveNote_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleInput.Text ?? string.Empty;
        var body = BodyInput.Text ?? string.Empty;
        NoteStore.Save(title, body, Environment.CurrentDirectory);
        ReloadNotes();
    }

    private void ReloadNotes()
    {
        NotesList.Items.Clear();
        foreach (var title in NoteStore.LoadTitles(Environment.CurrentDirectory))
        {
            NotesList.Items.Add(title);
        }
    }
}