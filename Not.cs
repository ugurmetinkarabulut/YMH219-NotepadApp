namespace NotepadApp;

internal sealed class Not
{
    public required Guid Kimlik { get; init; }
    public required string Baslik { get; init; }
    public required string Icerik { get; init; }
    public required DateTimeOffset OlusturulmaTarihi { get; init; }
    public required DateTimeOffset DuzenlenmeTarihi { get; init; }
}
