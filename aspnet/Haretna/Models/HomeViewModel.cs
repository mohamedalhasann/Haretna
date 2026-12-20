namespace Haretna.Models;

public sealed class HomeViewModel(bool isArabic)
{
    public string Language => isArabic ? "ar" : "en";
    public string Direction => isArabic ? "rtl" : "ltr";
    public string Translate(string english, string arabic) => isArabic ? arabic : english;

    public IReadOnlyList<NeighborhoodPreview> Neighborhoods { get; } =
    [
        new("lweibdeh", "Al-Lweibdeh", "اللويبدة", 140, 176, Open: 1, InProgress: 0, Resolved: 0, Events: 0),
        new("jabal-amman", "Jabal Amman", "جبل عمّان", 300, 132, Open: 0, InProgress: 1, Resolved: 0, Events: 1),
        new("abdoun", "Abdoun", "عبدون", 470, 168, Open: 0, InProgress: 0, Resolved: 1, Events: 1),
        new("khalda", "Khalda", "خلدا", 630, 138, Open: 1, InProgress: 0, Resolved: 0, Events: 1)
    ];
}

public sealed record NeighborhoodPreview(
    string Slug, string Name, string ArabicName, int X, int Y, int Open, int InProgress, int Resolved, int Events)
{
    public string Tone => Open > 0 ? "open" : InProgress > 0 ? "progress" : "resolved";
}
