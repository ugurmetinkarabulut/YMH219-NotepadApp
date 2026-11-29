using System.Security.Principal;

namespace NotepadApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using WindowsIdentity kullanici = WindowsIdentity.GetCurrent();
        string kilitAdi = $@"Global\YMH219-NotepadApp-{kullanici.User}";
        using Mutex uygulamaKilidi = new(true, kilitAdi, out bool ilkPencere);
        if (!ilkPencere)
        {
            MessageBox.Show("Not Defteri zaten açık.", "Not Defteri",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string veriYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-NotepadApp",
            "notlar.json");

        try
        {
            Application.Run(new NotDefteriFormu(new NotDeposu(veriYolu)));
        }
        finally
        {
            uygulamaKilidi.ReleaseMutex();
        }
    }
}
