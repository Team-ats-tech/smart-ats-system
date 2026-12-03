using System.Text.RegularExpressions;

namespace Smart_ATS.Core.Parsing
{


    public static class ContactInfoExtractor
    {
        private static readonly Regex EmailPattern = new(@"[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+", RegexOptions.Compiled);
        private static readonly Regex PhonePattern = new(@"(\+?\d[\d\s\-\(\)]{7,}\d)", RegexOptions.Compiled);

        public static string? ExtractEmail(string text) => EmailPattern.Match(text) is { Success: true } m ? m.Value : null;

        public static string? ExtractPhone(string text) => PhonePattern.Match(text) is { Success: true } m ? m.Value.Trim() : null;
    }
}