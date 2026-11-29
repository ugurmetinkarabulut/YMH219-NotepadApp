namespace NotepadApp;

internal sealed partial class NotDefteriFormu
{
    private readonly ListBox notListesi = new()
    {
        AccessibleName = "Not listesi",
        DisplayMember = nameof(Not.Baslik),
        Dock = DockStyle.Fill,
        HorizontalScrollbar = true,
        IntegralHeight = false
    };

    private readonly TextBox baslikKutusu = new() { AccessibleName = "Başlık", Dock = DockStyle.Fill };

    private readonly TextBox icerikKutusu = new()
    {
        AccessibleName = "İçerik",
        Dock = DockStyle.Fill,
        Multiline = true,
        AcceptsReturn = true,
        ScrollBars = ScrollBars.Vertical
    };

    private readonly Label tarihEtiketi = new() { AutoSize = true };
    private readonly ToolStripStatusLabel durumEtiketi = new();
    private readonly Button kaydetDugmesi = new() { AutoSize = true, Text = "Kaydet" };
    private readonly Button aktarDugmesi = new() { AutoSize = true, Text = "Dışa Aktar…" };
    private readonly Button silDugmesi = new() { AutoSize = true, Text = "Sil" };
    private readonly ToolStripMenuItem kaydetMenusu = new("Kaydet") { ShortcutKeys = Keys.Control | Keys.S };
    private readonly ToolStripMenuItem aktarMenusu = new("Metin Olarak Dışa Aktar…") { ShortcutKeys = Keys.Control | Keys.E };

    private void ArayuzuOlustur()
    {
        SuspendLayout();
        Text = "Not Defteri";
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(860, 540);
        MinimumSize = new Size(670, 450);
        StartPosition = FormStartPosition.CenterScreen;

        ToolStripMenuItem yeniMenusu = new("Yeni Not") { ShortcutKeys = Keys.Control | Keys.N };
        ToolStripMenuItem yukleMenusu = new("Dosyadan Yükle");
        ToolStripMenuItem cikisMenusu = new("Çıkış");
        ToolStripMenuItem dosyaMenusu = new("Dosya");
        dosyaMenusu.DropDownItems.AddRange(
            [yeniMenusu, kaydetMenusu, yukleMenusu, aktarMenusu, new ToolStripSeparator(), cikisMenusu]);
        MenuStrip menu = new() { Dock = DockStyle.Top };
        menu.Items.Add(dosyaMenusu);
        MainMenuStrip = menu;

        Button yeniDugmesi = new() { AutoSize = true, Text = "Yeni Not" };
        TableLayoutPanel listePaneli = SutunOlustur(3);
        listePaneli.Margin = new Padding(0, 0, 14, 0);
        listePaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listePaneli.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listePaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listePaneli.Controls.Add(new Label { AutoSize = true, Text = "Notlar" }, 0, 0);
        listePaneli.Controls.Add(notListesi, 0, 1);
        listePaneli.Controls.Add(yeniDugmesi, 0, 2);

        FlowLayoutPanel islemler = new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = false,
            Margin = Padding.Empty
        };
        islemler.Controls.AddRange([kaydetDugmesi, aktarDugmesi, silDugmesi]);

        TableLayoutPanel editorPaneli = SutunOlustur(6);
        editorPaneli.Margin = Padding.Empty;
        editorPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editorPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editorPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editorPaneli.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editorPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editorPaneli.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editorPaneli.Controls.Add(new Label { AutoSize = true, Text = "&Başlık" }, 0, 0);
        editorPaneli.Controls.Add(baslikKutusu, 0, 1);
        editorPaneli.Controls.Add(new Label { AutoSize = true, Text = "&İçerik" }, 0, 2);
        editorPaneli.Controls.Add(icerikKutusu, 0, 3);
        editorPaneli.Controls.Add(tarihEtiketi, 0, 4);
        editorPaneli.Controls.Add(islemler, 0, 5);

        TableLayoutPanel yerlesim = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(14)
        };
        yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31));
        yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        yerlesim.Controls.Add(listePaneli, 0, 0);
        yerlesim.Controls.Add(editorPaneli, 1, 0);

        StatusStrip durumCubugu = new() { Dock = DockStyle.Bottom };
        durumCubugu.Items.Add(durumEtiketi);
        Controls.Add(yerlesim);
        Controls.Add(durumCubugu);
        Controls.Add(menu);

        yeniDugmesi.Click += (_, _) => YeniNot();
        yeniMenusu.Click += (_, _) => YeniNot();
        kaydetDugmesi.Click += (_, _) => NotKaydet();
        kaydetMenusu.Click += (_, _) => NotKaydet();
        aktarDugmesi.Click += (_, _) => MetinOlarakAktar();
        aktarMenusu.Click += (_, _) => MetinOlarakAktar();
        silDugmesi.Click += (_, _) => NotSil();
        yukleMenusu.Click += (_, _) => DosyadanYukle();
        cikisMenusu.Click += (_, _) => Close();
        ResumeLayout();
    }

    private static TableLayoutPanel SutunOlustur(int satirSayisi)
    {
        TableLayoutPanel panel = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = satirSayisi };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return panel;
    }
}
