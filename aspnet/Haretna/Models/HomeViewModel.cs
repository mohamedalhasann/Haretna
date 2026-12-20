namespace Haretna.Models
{
    public class HomeViewModel
    {
        public bool IsArabic { get; set; }

        public string Language
        {
            get { return IsArabic ? "ar" : "en"; }
        }

        public string Direction
        {
            get { return IsArabic ? "rtl" : "ltr"; }
        }

        public List<NeighborhoodPreview> Neighborhoods { get; set; } = new List<NeighborhoodPreview>
        {
            new NeighborhoodPreview
            {
                Slug = "lweibdeh", Name = "Al-Lweibdeh", ArabicName = "اللويبدة",
                X = 140, Y = 176, Open = 1
            },
            new NeighborhoodPreview
            {
                Slug = "jabal-amman", Name = "Jabal Amman", ArabicName = "جبل عمّان",
                X = 300, Y = 132, InProgress = 1, Events = 1
            },
            new NeighborhoodPreview
            {
                Slug = "abdoun", Name = "Abdoun", ArabicName = "عبدون",
                X = 470, Y = 168, Resolved = 1, Events = 1
            },
            new NeighborhoodPreview
            {
                Slug = "khalda", Name = "Khalda", ArabicName = "خلدا",
                X = 630, Y = 138, Open = 1, Events = 1
            }
        };

        public string Translate(string english, string arabic)
        {
            return IsArabic ? arabic : english;
        }
    }

    public class NeighborhoodPreview
    {
        public string Slug { get; set; } = "";
        public string Name { get; set; } = "";
        public string ArabicName { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public int Open { get; set; }
        public int InProgress { get; set; }
        public int Resolved { get; set; }
        public int Events { get; set; }

        public string Tone
        {
            get
            {
                if (Open > 0)
                {
                    return "open";
                }

                return InProgress > 0 ? "progress" : "resolved";
            }
        }
    }
}
