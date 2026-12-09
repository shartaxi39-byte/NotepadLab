namespace NotepadLab;

partial class Form1
{
    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        editor = new TextBox();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        SuspendLayout();

        fileMenu = new ToolStripMenuItem();
        newItem = new ToolStripMenuItem();
        openItem = new ToolStripMenuItem();
        saveItem = new ToolStripMenuItem();
        saveAsItem = new ToolStripMenuItem();
        exitItem = new ToolStripMenuItem();
        fileMenu.Text = "Файл";
        fileMenu.DropDownItems.AddRange(new ToolStripItem[] { newItem, openItem, saveItem, saveAsItem, exitItem });
        newItem.Text = "Шинэ";
        newItem.ShortcutKeys = Keys.Control | Keys.N;
        newItem.Click += NewDocument;
        openItem.Text = "Нээх…";
        openItem.ShortcutKeys = Keys.Control | Keys.O;
        openItem.Click += OpenDocument;
        saveItem.Text = "Хадгалах";
        saveItem.ShortcutKeys = Keys.Control | Keys.S;
        saveItem.Click += SaveCurrent;
        saveAsItem.Text = "Нэр өөрчлөн хадгалах…";
        saveAsItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
        saveAsItem.Click += SaveAs;
        exitItem.Text = "Гарах";
        exitItem.Click += Exit;
        editMenu = new ToolStripMenuItem();
        undoItem = new ToolStripMenuItem();
        cutItem = new ToolStripMenuItem();
        copyItem = new ToolStripMenuItem();
        pasteItem = new ToolStripMenuItem();
        selectItem = new ToolStripMenuItem();
        editMenu.Text = "Засвар";
        editMenu.DropDownItems.AddRange(new ToolStripItem[] { undoItem, cutItem, copyItem, pasteItem, selectItem });
        undoItem.Text = "Буцаах";
        undoItem.ShortcutKeys = Keys.Control | Keys.Z;
        undoItem.Click += Undo;
        cutItem.Text = "Таслах";
        cutItem.ShortcutKeys = Keys.Control | Keys.X;
        cutItem.Click += Cut;
        copyItem.Text = "Хуулах";
        copyItem.ShortcutKeys = Keys.Control | Keys.C;
        copyItem.Click += Copy;
        pasteItem.Text = "Буулгах";
        pasteItem.ShortcutKeys = Keys.Control | Keys.V;
        pasteItem.Click += Paste;
        selectItem.Text = "Бүгдийг сонгох";
        selectItem.ShortcutKeys = Keys.Control | Keys.A;
        selectItem.Click += SelectAll;
        viewMenu = new ToolStripMenuItem();
        wrapItem = new ToolStripMenuItem();
        viewMenu.Text = "Харагдац";
        viewMenu.DropDownItems.AddRange(new ToolStripItem[] { wrapItem });
        wrapItem.Text = "Мөр шилжүүлэх";
        wrapItem.Click += ChangeWrap;
        wrapItem.Checked = true;
        wrapItem.CheckOnClick = true;
        menuStrip.BackColor = Color.FromArgb(232, 240, 250);
        menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, viewMenu });

        editor.Dock = DockStyle.Fill;
        editor.Multiline = true;
        editor.AcceptsTab = true;
        editor.WordWrap = true;
        editor.ScrollBars = ScrollBars.Vertical;
        editor.Font = new Font("Consolas", 12F);
        editor.BackColor = Color.White;
        editor.ForeColor = Color.FromArgb(24, 34, 53);
        editor.BorderStyle = BorderStyle.None;
        editor.AccessibleName = "Тэмдэглэл бичих талбар";
        editor.TextChanged += DocumentChanged;

        statusStrip.BackColor = Color.FromArgb(232, 240, 250);
        statusStrip.Items.Add(statusLabel);
        statusLabel.Text = "Тэмдэгт 0";

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(880, 560);
        MinimumSize = new Size(460, 300);
        Controls.Add(editor);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Шинэ баримт — Тэмдэглэлийн дэвтэр";
        FormClosing += ConfirmClose;
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuStrip = null!;
    private TextBox editor = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;
    private ToolStripMenuItem fileMenu = null!;
    private ToolStripMenuItem newItem = null!;
    private ToolStripMenuItem openItem = null!;
    private ToolStripMenuItem saveItem = null!;
    private ToolStripMenuItem saveAsItem = null!;
    private ToolStripMenuItem exitItem = null!;
    private ToolStripMenuItem editMenu = null!;
    private ToolStripMenuItem undoItem = null!;
    private ToolStripMenuItem cutItem = null!;
    private ToolStripMenuItem copyItem = null!;
    private ToolStripMenuItem pasteItem = null!;
    private ToolStripMenuItem selectItem = null!;
    private ToolStripMenuItem viewMenu = null!;
    private ToolStripMenuItem wrapItem = null!;
}

