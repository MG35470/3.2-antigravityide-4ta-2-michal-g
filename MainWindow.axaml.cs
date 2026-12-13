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
    }

    private void SaveNote_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleInput.Text ?? string.Empty;
        var body = BodyInput.Text ?? string.Empty;
        var path = NoteStore.Save(title, body, Environment.CurrentDirectory);
        NotesList.Items.Add(Path.GetFileName(path));
    }
}