using Smart_ATS.Core.Parsing;
using System.Text.RegularExpressions;

namespace Smart_ATS.Core.Normalization
{


    public static class SkillNormalizer
    {
        private static readonly HashSet<string> SymbolHeavyNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "C#", "C++", ".NET", "F#", "Node.js", "Vue.js", "Next.js", "Nuxt.js", "Express.js"
        };

        public static HashSet<string> ExtractSkills(string text, IReadOnlyCollection<SkillDictionaryEntry> dictionary)
        {
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var entry in dictionary)
            {
                var namesToCheck = new List<string> { entry.CanonicalName };
                namesToCheck.AddRange(entry.Aliases);

                if (namesToCheck.Any(name => Matches(text, name)))
                    found.Add(entry.CanonicalName); //  store the canonical name, never the alias
            }

            return found;
        }

        private static bool Matches(string text, string skillName)
        {
            var pattern = SymbolHeavyNames.Contains(skillName)
                ? $@"(?<![A-Za-z0-9]){Regex.Escape(skillName)}(?![A-Za-z0-9])"
                : $@"\b{Regex.Escape(skillName)}\b";

            return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase);
        }
    }
}
