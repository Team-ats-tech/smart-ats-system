using Smart_ATS.Core.Models;

namespace Smart_ATS.Core.Parsing
{


    public interface ICvParser
    {

        // Extracts raw text from a PDF or DOCX file -> runs skill/experience/education extraction
        // against the given skills dictionary. Throws CvParsingException on failure — a corrupted
        // file, a password-protected PDF, scanned image with no text layer (FR-CV-05).

        ParsedCvDate Parse(Stream fileStream, string fileName, IReadOnlyCollection<SkillDictionaryEntry> dictionary);
    }
}