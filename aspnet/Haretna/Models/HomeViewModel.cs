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

        public string Translate(string english, string arabic)
        {
            return IsArabic ? arabic : english;
        }
    }
}
