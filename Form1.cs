using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_NotepadApp;

public partial class Form1 : Form
{
    private NoteManager noteManager = null!;
    private Note? selectedNote;

    private TextBox txtSearch = null!;
    private ComboBox cmbCategoryFilter = null!;
    private ListBox lstNotes = null!;
    private Button btnNewNote = null!;
    private Button btnDeleteNote = null!;

    private TextBox txtTitle = null!;
    private ComboBox cmbCategory = null!;
    private Label lblDates = null!;
    private RichTextBox txtContent = null!;
    private Button btnSave = null!;
    private Button btnExportTxt = null!;
    private Label lblWordCount = null!;
    private Label lblStatus = null!;

    public Form1()
    {
        InitializeComponent();
        noteManager = new NoteManager();
        BuildCustomUi();
        LoadCategoryFilters();
        RefreshNotesList();
    }

    private void BuildCustomUi()
    {
        this.Text = "YMH219 - Not Defteri Uygulaması (JSON Serileştirme)";
        this.Size = new Size(1000, 650);
        this.MinimumSize = new Size(850, 500);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.BackColor = Color.FromArgb(243, 244, 246);

        this.Controls.Clear();

        var topHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(20, 10, 20, 10)
        };

        var lblAppTitle = new Label
        {
            Text = "📝 YMH219 Not Defteri - Dosya İşlemleri & Serileştirme",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(15, 14)
        };
        topHeader.Controls.Add(lblAppTitle);

        var statusPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(15, 6, 15, 6)
        };

        lblStatus = new Label
        {
            Text = "Durum: Hazır | Veriler notes.json dosyasına otomatik kaydedilir.",
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        statusPanel.Controls.Add(lblStatus);

        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 330,
            SplitterWidth = 6,
            BackColor = Color.FromArgb(203, 213, 225)
        };

        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        var lblSearchTitle = new Label
        {
            Text = "Notlarım & Arama",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Top,
            Height = 26
        };

        txtSearch = new TextBox
        {
            Dock = DockStyle.Top,
            Height = 30,
            PlaceholderText = "🔍 Başlık veya içerikte ara...",
            Font = new Font("Segoe UI", 10f)
        };
        txtSearch.TextChanged += (s, e) => RefreshNotesList();

        var filterPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 38,
            Padding = new Padding(0, 6, 0, 4)
        };

        var lblCat = new Label
        {
            Text = "Kategori:",
            Width = 65,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        cmbCategoryFilter = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbCategoryFilter.SelectedIndexChanged += (s, e) => RefreshNotesList();

        filterPanel.Controls.Add(cmbCategoryFilter);
        filterPanel.Controls.Add(lblCat);

        var leftButtonsPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 45,
            Padding = new Padding(0, 8, 0, 0)
        };

        btnNewNote = new Button
        {
            Text = "➕ Yeni Not",
            Dock = DockStyle.Left,
            Width = 145,
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnNewNote.FlatAppearance.BorderSize = 0;
        btnNewNote.Click += BtnNewNote_Click;

        btnDeleteNote = new Button
        {
            Text = "🗑️ Sil",
            Dock = DockStyle.Right,
            Width = 145,
            BackColor = Color.FromArgb(239, 68, 68),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnDeleteNote.FlatAppearance.BorderSize = 0;
        btnDeleteNote.Click += BtnDeleteNote_Click;

        leftButtonsPanel.Controls.Add(btnNewNote);
        leftButtonsPanel.Controls.Add(btnDeleteNote);

        lstNotes = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f),
            IntegralHeight = false,
            BorderStyle = BorderStyle.FixedSingle,
            ItemHeight = 26
        };
        lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;

        leftPanel.Controls.Add(lstNotes);
        leftPanel.Controls.Add(leftButtonsPanel);
        leftPanel.Controls.Add(filterPanel);
        leftPanel.Controls.Add(txtSearch);
        leftPanel.Controls.Add(lblSearchTitle);

        splitContainer.Panel1.Controls.Add(leftPanel);

        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18)
        };

        var noteMetaPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 75
        };

        txtTitle = new TextBox
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            PlaceholderText = "Not Başlığını Buraya Yazın...",
            Height = 35
        };

        var subMetaPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 34,
            Padding = new Padding(0, 4, 0, 0)
        };

        var lblCatSelect = new Label
        {
            Text = "Kategori:",
            Width = 65,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        cmbCategory = new ComboBox
        {
            Dock = DockStyle.Left,
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbCategory.Items.AddRange(new object[] { "Genel", "Ders", "İş", "Kişisel", "Fikir" });
        cmbCategory.SelectedIndex = 0;

        lblDates = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5f),
            Text = "Oluşturulma: - | Son Düzenleme: -"
        };

        subMetaPanel.Controls.Add(lblDates);
        subMetaPanel.Controls.Add(cmbCategory);
        subMetaPanel.Controls.Add(lblCatSelect);

        noteMetaPanel.Controls.Add(txtTitle);
        noteMetaPanel.Controls.Add(subMetaPanel);

        var rightBottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            Padding = new Padding(0, 10, 0, 0)
        };

        btnSave = new Button
        {
            Text = "💾 Notu Kaydet",
            Dock = DockStyle.Left,
            Width = 160,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;

        btnExportTxt = new Button
        {
            Text = "📤 .TXT Olarak Dışa Aktar",
            Dock = DockStyle.Left,
            Width = 210,
            BackColor = Color.FromArgb(71, 85, 105),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(10, 0, 0, 0)
        };
        btnExportTxt.FlatAppearance.BorderSize = 0;
        btnExportTxt.Click += BtnExportTxt_Click;

        lblWordCount = new Label
        {
            Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 9f),
            Text = "Kelime: 0 | Karakter: 0"
        };

        var buttonSpacer = new Panel { Dock = DockStyle.Left, Width = 10 };

        rightBottomPanel.Controls.Add(lblWordCount);
        rightBottomPanel.Controls.Add(btnExportTxt);
        rightBottomPanel.Controls.Add(buttonSpacer);
        rightBottomPanel.Controls.Add(btnSave);

        txtContent = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(254, 254, 255)
        };
        txtContent.TextChanged += TxtContent_TextChanged;

        rightPanel.Controls.Add(txtContent);
        rightPanel.Controls.Add(rightBottomPanel);
        rightPanel.Controls.Add(noteMetaPanel);

        splitContainer.Panel2.Controls.Add(rightPanel);

        this.Controls.Add(splitContainer);
        this.Controls.Add(statusPanel);
        this.Controls.Add(topHeader);
    }

    private void LoadCategoryFilters()
    {
        cmbCategoryFilter.Items.Clear();
        cmbCategoryFilter.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "İş", "Kişisel", "Fikir" });
        cmbCategoryFilter.SelectedIndex = 0;
    }

    private void RefreshNotesList()
    {
        string keyword = txtSearch.Text.Trim();
        string category = cmbCategoryFilter.SelectedItem?.ToString() ?? "Tümü";

        var filtered = noteManager.SearchAndFilter(keyword, category);

        lstNotes.BeginUpdate();
        lstNotes.Items.Clear();

        foreach (var note in filtered)
        {
            lstNotes.Items.Add(note);
        }

        lstNotes.EndUpdate();

        lblStatus.Text = $"Toplam Not: {noteManager.Notes.Count} | Listelenen: {filtered.Count} | Veri Dosyası: notes.json";
    }

    private void LstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstNotes.SelectedItem is Note note)
        {
            selectedNote = note;
            txtTitle.Text = note.Title;
            txtContent.Text = note.Content;
            cmbCategory.SelectedItem = note.Category;
            lblDates.Text = $"Oluşturulma: {note.CreatedAt:dd.MM.yyyy HH:mm} | Son Düzenleme: {note.UpdatedAt:dd.MM.yyyy HH:mm}";
            UpdateWordCount();
        }
    }

    private void BtnNewNote_Click(object? sender, EventArgs e)
    {
        selectedNote = null;
        lstNotes.ClearSelected();
        txtTitle.Text = string.Empty;
        txtContent.Text = string.Empty;
        cmbCategory.SelectedIndex = 0;
        lblDates.Text = "Oluşturulma: Yeni Not | Son Düzenleme: -";
        txtTitle.Focus();
        UpdateWordCount();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        string content = txtContent.Text;
        string category = cmbCategory.SelectedItem?.ToString() ?? "Genel";

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Lütfen not için bir başlık giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return;
        }

        if (selectedNote == null)
        {
            var newNote = new Note(title, content, category);
            noteManager.AddNote(newNote);
            selectedNote = newNote;
            lblStatus.Text = $"Yeni not başarıyla kaydedildi! [{DateTime.Now:HH:mm:ss}]";
        }
        else
        {
            noteManager.UpdateNote(selectedNote.Id, title, content, category);
            lblStatus.Text = $"Not güncellendi ve kaydedildi! [{DateTime.Now:HH:mm:ss}]";
        }

        RefreshNotesList();

        for (int i = 0; i < lstNotes.Items.Count; i++)
        {
            if (lstNotes.Items[i] is Note n && n.Id == selectedNote.Id)
            {
                lstNotes.SelectedIndex = i;
                break;
            }
        }
    }

    private void BtnDeleteNote_Click(object? sender, EventArgs e)
    {
        if (selectedNote == null)
        {
            MessageBox.Show("Lütfen silmek istediğiniz notu listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var dialogResult = MessageBox.Show(
            $"'{selectedNote.Title}' başlıklı notu silmek istediğinize emin misiniz?",
            "Notu Sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (dialogResult == DialogResult.Yes)
        {
            noteManager.DeleteNote(selectedNote.Id);
            BtnNewNote_Click(sender, e);
            RefreshNotesList();
            lblStatus.Text = $"Not silindi. [{DateTime.Now:HH:mm:ss}]";
        }
    }

    private void BtnExportTxt_Click(object? sender, EventArgs e)
    {
        if (selectedNote == null)
        {
            MessageBox.Show("Lütfen dışa aktarmak istediğiniz notu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"{selectedNote.Title}.txt",
            Title = "Notu .TXT Olarak Dışa Aktar"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            if (noteManager.ExportNoteToTxt(selectedNote, sfd.FileName, out string error))
            {
                MessageBox.Show("Not başarıyla .txt dosyası olarak dışa aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Dışa aktarma hatası: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void TxtContent_TextChanged(object? sender, EventArgs e)
    {
        UpdateWordCount();
    }

    private void UpdateWordCount()
    {
        string text = txtContent.Text;
        int charCount = text.Length;
        int wordCount = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

        lblWordCount.Text = $"Kelime: {wordCount} | Karakter: {charCount}";
    }
}