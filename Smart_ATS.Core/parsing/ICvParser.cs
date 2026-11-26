namespace SmartATS.CvParsing;

/// <summary>
/// واجهة مستقلة لاستخراج النص الكامل من ملف سيرة ذاتية (FR-PARSE-01).
/// كل تطبيق (PDF أو DOCX) لا يعتمد على قاعدة البيانات أو الواجهة،
/// بما يتوافق مع مبدأ عزل محرك التحليل في القسم 2.1 و6.1 من الـ SRS،
/// ويسهّل اختباره بـ Unit Testing بمدخلات ثابتة (NFR-MNT-02).
/// </summary>
public interface ICvTextExtractor
{
    /// <summary>نوع الملف الذي يعالجه هذا المستخرِج.</summary>
    CvFileType SupportedType { get; }

    /// <summary>
    /// يستخرج النص الكامل من الملف.
    /// يرمي <see cref="CvParsingException"/> عند الفشل بدلًا من الانهيار (FR-CV-05).
    /// </summary>
    string ExtractText(Stream fileStream);
}
