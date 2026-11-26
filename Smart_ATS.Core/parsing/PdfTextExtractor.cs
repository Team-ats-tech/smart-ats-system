//using System.Text;
//using RailReader.Core.PdfPig;


//namespace SmartATS.CvParsing;

///// <summary>
///// يستخرج النص من ملفات PDF باستخدام مكتبة PdfPig مفتوحة المصدر (القسم 3.3 من الـ SRS).
///// </summary>
//public sealed class PdfCvTextExtractor : ICvTextExtractor
//{
//    public CvFileType SupportedType => CvFileType.Pdf;

//    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // FR-CV-02: 5 ميجابايت

//    public string ExtractText(Stream fileStream)
//    {
//        if (fileStream is null) throw new ArgumentNullException(nameof(fileStream));

//        if (fileStream.CanSeek && fileStream.Length > MaxFileSizeBytes)
//        {
//            throw new CvParsingException(
//                CvParsingFailureReason.FileTooLarge,
//                "حجم الملف يتجاوز الحد المسموح به (5 ميجابايت).");
//        }

//        fileStream.Position = 0;

//        PdfDocument document;
//        try
//        {
//            document = PdfDocument.Open(fileStream);
//        }
//        catch (Exception ex)
//        {
//            // إصدارات PdfPig المختلفة قد ترمي أنواع استثناءات مختلفة لحالة الحماية بكلمة مرور،
//            // لذلك نعتمد على محتوى الرسالة كدليل إضافي بدل الاعتماد على نوع استثناء محدد.
//            bool looksEncrypted =
//                ex.Message.Contains("password", StringComparison.OrdinalIgnoreCase) ||
//                ex.Message.Contains("encrypt", StringComparison.OrdinalIgnoreCase);

//            throw new CvParsingException(
//                looksEncrypted ? CvParsingFailureReason.PasswordProtected : CvParsingFailureReason.CorruptedFile,
//                looksEncrypted
//                    ? "الملف محمي بكلمة مرور. يرجى رفع نسخة غير محمية من السيرة الذاتية."
//                    : "تعذّرت قراءة الملف؛ قد يكون تالفًا أو غير صالح.",
//                ex);
//        }

//        using (document)
//        {
//            var textBuilder = new StringBuilder();

//            foreach (Page page in document.GetPages())
//            {
//                textBuilder.AppendLine(page.Text);
//            }

//            string fullText = textBuilder.ToString().Trim();

//            if (string.IsNullOrWhiteSpace(fullText))
//            {
//                // على الأرجح سيرة ممسوحة ضوئيًا بلا طبقة نص؛ الـ OCR خارج نطاق الإصدار الأول (1.2).
//                throw new CvParsingException(
//                    CvParsingFailureReason.NoExtractableText,
//                    "لم يتم العثور على نص قابل للاستخراج في هذا الملف (قد يكون صورة ممسوحة ضوئيًا).");
//            }

//            return fullText;
//        }
//    }
//}
