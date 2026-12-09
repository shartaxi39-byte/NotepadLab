using System.Text;

namespace NotepadLab;

public partial class Form1 : Form
{
    private string? currentPath;
    private string savedText = string.Empty;
    private bool HasChanges => editor.Text != savedText;

    public Form1()
    {
        InitializeComponent();
        RefreshDocumentInfo();
    }

    private void NewDocument(object? sender, EventArgs e)
    {
        if (CanDiscardOrSave())
            LoadDocument(null, string.Empty);
    }

    private void OpenDocument(object? sender, EventArgs e)
    {
        using var picker = new OpenFileDialog { Filter = "Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*" };
        if (picker.ShowDialog(this) != DialogResult.OK || !CanDiscardOrSave())
            return;

        try
        {
            string content = File.ReadAllText(picker.FileName);
            LoadDocument(picker.FileName, content);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            ShowFileError("Файл нээхэд алдаа гарлаа.", error);
        }
    }

    private void LoadDocument(string? path, string content)
    {
        currentPath = path;
        editor.Text = content;
        savedText = editor.Text;
        editor.ClearUndo();
        editor.SelectionStart = 0;
        RefreshDocumentInfo();
    }

    private bool SaveDocument(bool choosePath = false)
    {
        string? destination = currentPath;
        if (choosePath || destination is null)
        {
            using var picker = new SaveFileDialog
            {
                Filter = "Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*",
                DefaultExt = "txt",
                FileName = Path.GetFileName(currentPath) ?? "Тэмдэглэл.txt"
            };
            if (picker.ShowDialog(this) != DialogResult.OK)
                return false;
            destination = picker.FileName;
        }

        try
        {
            File.WriteAllText(destination, editor.Text, Encoding.UTF8);
            currentPath = destination;
            savedText = editor.Text;
            RefreshDocumentInfo();
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            ShowFileError("Файл хадгалахад алдаа гарлаа.", error);
            return false;
        }
    }

    private bool CanDiscardOrSave()
    {
        if (!HasChanges)
            return true;

        var choice = MessageBox.Show(this, "Өөрчлөлтөө хадгалах уу?", "Тэмдэглэлийн дэвтэр",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        return choice == DialogResult.No || (choice == DialogResult.Yes && SaveDocument());
    }

    private void RefreshDocumentInfo()
    {
        string name = Path.GetFileName(currentPath) ?? "Шинэ баримт";
        Text = $"{name}{(HasChanges ? " *" : "")} — Тэмдэглэлийн дэвтэр";
        statusLabel.Text = $"Тэмдэгт {editor.TextLength}";
    }

    private void ShowFileError(string message, Exception error) =>
        MessageBox.Show(this, message + Environment.NewLine + error.Message, "Файлын алдаа",
            MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void DocumentChanged(object? sender, EventArgs e) => RefreshDocumentInfo();
    private void SaveCurrent(object? sender, EventArgs e) => SaveDocument();
    private void SaveAs(object? sender, EventArgs e) => SaveDocument(choosePath: true);
    private void Exit(object? sender, EventArgs e) => Close();
    private void ConfirmClose(object? sender, FormClosingEventArgs e) => e.Cancel = !CanDiscardOrSave();
    private void Undo(object? sender, EventArgs e) => editor.Undo();
    private void Cut(object? sender, EventArgs e) => editor.Cut();
    private void Copy(object? sender, EventArgs e) => editor.Copy();
    private void Paste(object? sender, EventArgs e) => editor.Paste();
    private void SelectAll(object? sender, EventArgs e) => editor.SelectAll();

    private void ChangeWrap(object? sender, EventArgs e)
    {
        editor.WordWrap = wrapItem.Checked;
        editor.ScrollBars = editor.WordWrap ? ScrollBars.Vertical : ScrollBars.Both;
    }
}

