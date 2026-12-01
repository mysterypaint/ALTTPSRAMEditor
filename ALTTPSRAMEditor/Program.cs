namespace ALTTPSRAMEditor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new MainForm(new TextCharacterData());
        Application.Run(form);
    }
}
