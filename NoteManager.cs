using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp;

public class NoteManager
{
    private readonly string storageFilePath;
    private List<Note> notes;

    public IReadOnlyList<Note> Notes => notes.AsReadOnly();

    public NoteManager()
    {
        storageFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notes.json");
        notes = new List<Note>();
        LoadNotes(out _);
    }

    public void AddNote(Note note)
    {
        if (note == null)
            throw new ArgumentNullException(nameof(note));

        note.UpdatedAt = DateTime.Now;
        notes.Insert(0, note);
        SaveNotes(out _);
    }

    public bool UpdateNote(Guid id, string newTitle, string newContent, string newCategory)
    {
        var existing = notes.FirstOrDefault(n => n.Id == id);
        if (existing == null)
            return false;

        existing.Title = newTitle;
        existing.Content = newContent;
        existing.Category = string.IsNullOrWhiteSpace(newCategory) ? "Genel" : newCategory;
        existing.UpdatedAt = DateTime.Now;

        SaveNotes(out _);
        return true;
    }

    public bool DeleteNote(Guid id)
    {
        var existing = notes.FirstOrDefault(n => n.Id == id);
        if (existing == null)
            return false;

        notes.Remove(existing);
        SaveNotes(out _);
        return true;
    }

    public Note? GetNoteById(Guid id)
    {
        return notes.FirstOrDefault(n => n.Id == id);
    }

    public List<Note> SearchAndFilter(string keyword, string category)
    {
        var query = notes.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category) && category != "Tümü")
        {
            query = query.Where(n => n.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(n =>
                n.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                n.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderByDescending(n => n.UpdatedAt).ToList();
    }

    public bool SaveNotes(out string errorMessage)
    {
        errorMessage = string.Empty;
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string jsonString = JsonSerializer.Serialize(notes, options);
            File.WriteAllText(storageFilePath, jsonString, Encoding.UTF8);
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    public bool LoadNotes(out string errorMessage)
    {
        errorMessage = string.Empty;
        try
        {
            if (!File.Exists(storageFilePath))
            {
                notes = new List<Note>();
                return true;
            }

            string jsonString = File.ReadAllText(storageFilePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                notes = new List<Note>();
                return true;
            }

            var loaded = JsonSerializer.Deserialize<List<Note>>(jsonString);
            notes = loaded ?? new List<Note>();
            return true;
        }
        catch (Exception ex)
        {
            notes = new List<Note>();
            errorMessage = ex.Message;
            return false;
        }
    }

    public bool ExportNoteToTxt(Note note, string targetFilePath, out string errorMessage)
    {
        errorMessage = string.Empty;
        if (note == null)
        {
            errorMessage = "Dışa aktarılacak not bulunamadı.";
            return false;
        }

        try
        {
            using (var writer = new StreamWriter(targetFilePath, false, Encoding.UTF8))
            {
                writer.WriteLine("========================================");
                writer.WriteLine($"BAŞLIK: {note.Title}");
                writer.WriteLine($"KATEGORİ: {note.Category}");
                writer.WriteLine($"OLUŞTURULMA TARİHİ: {note.CreatedAt:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine($"SON GÜNCELLEME: {note.UpdatedAt:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine("========================================");
                writer.WriteLine();
                writer.WriteLine(note.Content);
            }
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }
}