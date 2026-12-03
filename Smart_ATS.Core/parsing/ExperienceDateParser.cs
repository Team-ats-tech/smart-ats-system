
using System.Text.RegularExpressions;

namespace Smart_ATS.Core.Parsing { 

    public static class ExperienceDateParser
    {
        private static readonly string[] MonthNames =
        {
            "jan","feb","mar","apr","may","jun","jul","aug","sep","oct","nov","dec",
            "january","february","march","april","june","july","august","september","october","november","december"
        };

        // Matches: "2021 - 2024", "2021–2024", "Jan 2022 - Present", "January 2022 – Dec 2023"
        private static readonly Regex RangePattern = new(
            @"(?<start>(?:[A-Za-z]{3,9}\.?\s+)?\d{4})\s*[-–—]\s*(?<end>(?:[A-Za-z]{3,9}\.?\s+)?\d{4}|present|current|now)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static double CalculateTotalYears(string text, DateTime? today = null)
        {
            var now = today ?? DateTime.UtcNow;
            var ranges = new List<(DateTime Start, DateTime End)>();

            foreach (Match m in RangePattern.Matches(text))
            {
                var start = ParseDate(m.Groups["start"].Value);
                var endText = m.Groups["end"].Value;
                var end = IsPresent(endText) ? now.Date : ParseDate(endText);

                if (start.HasValue && end.HasValue && end.Value >= start.Value)
                    ranges.Add((start.Value, end.Value));
            }

            var merged = MergeOverlapping(ranges);
            var totalDays = merged.Sum(r => (r.End - r.Start).TotalDays);
            return Math.Round(totalDays / 365.25, 1);
        }

        private static bool IsPresent(string text)
        {
            var t = text.Trim();
            return t.Equals("present", StringComparison.OrdinalIgnoreCase) ||
                   t.Equals("current", StringComparison.OrdinalIgnoreCase) ||
                   t.Equals("now", StringComparison.OrdinalIgnoreCase);
        }

        
        
        private static DateTime? ParseDate(string text)
        {
            text = text.Trim().TrimEnd('.');

            if (Regex.IsMatch(text, @"^\d{4}$"))
                return new DateTime(int.Parse(text), 1, 1);

            var match = Regex.Match(text, @"^(?<month>[A-Za-z]+)\.?\s+(?<year>\d{4})$");
            if (match.Success)
            {
                var year = int.Parse(match.Groups["year"].Value);
                var monthText = match.Groups["month"].Value.ToLowerInvariant();
                var monthIndex = Array.FindIndex(MonthNames, m => m.StartsWith(monthText));
                if (monthIndex >= 0)
                    return new DateTime(year, (monthIndex % 12) + 1, 1);
            }

            return null;
        }

        private static List<(DateTime Start, DateTime End)> MergeOverlapping(List<(DateTime Start, DateTime End)> ranges)
        {
            if (ranges.Count == 0) return ranges;

            var sorted = ranges.OrderBy(r => r.Start).ToList();
            var merged = new List<(DateTime Start, DateTime End)> { sorted[0] };

            foreach (var current in sorted.Skip(1))
            {
                var last = merged[^1];
                if (current.Start <= last.End) // overlaps or touches -> merge into one span
                    merged[^1] = (last.Start, current.End > last.End ? current.End : last.End);
                else
                    merged.Add(current);
            }

            return merged;
        }
    }
}
