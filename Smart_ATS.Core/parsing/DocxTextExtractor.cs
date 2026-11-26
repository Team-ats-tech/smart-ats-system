//using System.Text;
//using DocumentFormat.OpenXml.Packaging;
//using DocumentFormat.OpenXml.Wordprocessing;

//namespace SmartATS.CvParsing;

///// <summary>
///// يستخرج النص من ملفات DOCX باستخدام Open XML SDK (القسم 3.3 من الـ SRS).
///// </summary>
//public sealed class DocxCvTextExtractor : ICvTextExtractor
//{
//    public CvFileType SupportedType => CvFileType.Docx;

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

//        try
//        {
//            using var wordDoc = WordprocessingDocument.Open(fileStream, isEditable: false);
//            var body = wordDoc.MainDocumentPart?.Document?.Body;

//            if (body is null)
//            {
//                throw new CvParsingException(
//                    CvParsingFailureReason.CorruptedFile,
//                    "تعذّرت قراءة محتوى المستند؛ الملف غير مكتمل أو تالف.");
//            }

//            var textBuilder = new StringBuilder();
//            foreach (Paragraph paragraph in body.Descendants<Paragraph>())
//            {
//                textBuilder.AppendLine(paragraph.InnerText);
//            }

//            string fullText = textBuilder.ToString().Trim();

//            if (string.IsNullOrWhiteSpace(fullText))
//            {
//                throw new CvParsingException(
//                    CvParsingFailureReason.NoExtractableText,
//                    "لم يتم العثور على نص داخل المستند.");
//            }

//            return fullText;
//        }
//        catch (CvParsingException)
//        {
//            throw;
//        }
//        catch (Exception ex)
//        {
//            throw new CvParsingException(
//                CvParsingFailureReason.CorruptedFile,
//                "تعذّرت قراءة الملف؛ قد يكون تالفًا أو بصيغة غير صحيحة.",
//                ex);
//        }
//    }
//}
