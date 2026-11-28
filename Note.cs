using System;

namespace YMH219_NotepadApp;

public class Note
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Category { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Note()
    {
        Id = Guid.NewGuid();
        Title = string.Empty;
        Content = string.Empty;
        Category = "Genel";
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
    }

    public Note(string title, string content, string category)
    {
        Id = Guid.NewGuid();
        Title = title;
        Content = content;
        Category = string.IsNullOrWhiteSpace(category) ? "Genel" : category;
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
    }

    public override string ToString()
    {
        return $"[{Category}] {Title} ({UpdatedAt:dd.MM.yyyy HH:mm})";
    }
}