namespace Smart_ATS.Core.Parsing
{

    // Thrown for a corrupted file, a password-protected PDF, or a scanned image with no extractable text (FR-CV-05)
    public class CvParsingException : Exception
    {
        public CvParsingException(string message) : base(message) { }
        public CvParsingException(string message, Exception inner) : base(message, inner) { }
    }
}