using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Avalonia.Controls;

namespace Notatnik;

public partial class MainWindow : Window
{
    private readonly string filePath;

    public MainWindow()
    {
        InitializeComponent();

        filePath = Path.Combine(Environment.CurrentDirectory, "notatki.md");
        SaveButton.Click += SaveButton_Click;

        LoadExistingNotes();
    }

    private void LoadExistingNotes()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                StatusText.Text = "Brak zapisanych notatek.";
                return;
            }

            var content = File.ReadAllText(filePath, new UTF8Encoding(false));
            StatusText.Text = string.IsNullOrWhiteSpace(content)
                ? "Brak zapisanych notatek."
                : "Wczytano zapisane notatki.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się odczytać notatek: {ex.Message}";
        }
    }

    private void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var title = TitleTextBox.Text?.Trim();
        var content = ContentTextBox.Text?.TrimEnd();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
        {
            StatusText.Text = "Podaj tytuł i treść notatki.";
            return;
        }

        try
        {
            var entries = new List<string>();

            if (File.Exists(filePath))
            {
                var existing = File.ReadAllText(filePath, new UTF8Encoding(false)).Trim();
                if (!string.IsNullOrEmpty(existing))
                {
                    entries.Add(existing);
                }
            }

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var entry = $"## {timestamp} — {title}{Environment.NewLine}{content}";
            entries.Insert(0, entry);

            var combined = string.Join(Environment.NewLine + Environment.NewLine, entries);
            File.WriteAllText(filePath, combined + Environment.NewLine, new UTF8Encoding(false));

            StatusText.Text = "Zapisano";
            TitleTextBox.Text = string.Empty;
            ContentTextBox.Text = string.Empty;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }
}