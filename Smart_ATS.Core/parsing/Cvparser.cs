//using SmartATS.CvParsing;

//namespace Smart_ATS.Core.parsing
//{

//    /// <summary>
//    /// الخدمة المحورية لاستخراج نص السيرة الذاتية:
//    /// 1) تتحقق من النوع الحقيقي للملف عبر Magic Bytes (FR-CV-03)
//    /// 2) توجهه للمستخرِج المناسب (PDF أو DOCX)
//    /// 3) تُرجع نتيجة واضحة بدل رمي استثناء للمستدعي، دون انهيار عند الفشل (FR-CV-05)
//    ///
//    /// هذه الخدمة مستقلة عن قاعدة البيانات والواجهة (القسم 2.1، 6.1)، ما يجعلها
//    /// قابلة للاختبار بـ Unit Testing بمدخلات ثابتة ونتائج متوقعة (NFR-MNT-02).
//    /// </summary>
//    public sealed class CvParser
//    {
//        private readonly IReadOnlyDictionary<CvFileType, ICvTextExtractor> _extractors;

//        public CvParser(IEnumerable<ICvTextExtractor> extractors)
//        {
//            _extractors = extractors.ToDictionary(e => e.SupportedType);
//        }

//        /// <summary>
//        /// منشئ مبسّط بدون حقن اعتماديات (DI)، مفيد للاستخدام المباشر أو في الاختبارات السريعة.
//        /// في طبقة التطبيق (Application) يُفضَّل تسجيل <see cref="ICvTextExtractor"/> عبر DI بدلًا منه.
//        /// </summary>
//        public static CvParser CreateDefault() =>
//            new(new ICvTextExtractor[] { new PdfCvTextExtractor(), new DocxCvTextExtractor() });

//        /// <summary>
//        /// نقطة الدخول الرئيسية: تأخذ تدفق الملف كما رُفع من المرشح، وتُرجع نتيجة ناجحة أو فاشلة
//        /// مع رسالة صالحة للعرض مباشرة (FR-CV-05).
//        /// </summary>
//        public CvParsingResult Parse(Stream fileStream)
//        {
//            CvFileType fileType;
//            try
//            {
//                fileType = CvFileTypeDetector.Detect(fileStream);
//            }
//            catch (Exception)
//            {
//                return CvParsingResult.Fail(
//                    CvFileType.Unknown,
//                    CvParsingFailureReason.UnsupportedOrUnrecognizedFileType,
//                    "تعذّر التعرف على نوع الملف.");
//            }

//            if (fileType == CvFileType.Unknown || !_extractors.TryGetValue(fileType, out var extractor))
//            {
//                // يغطي حالة AC-06: ملف تنفيذي (أو أي صيغة أخرى) أعيدت تسميته بامتداد pdf/docx
//                // سيُرفض هنا لأن محتواه الفعلي لا يطابق أي توقيع مدعوم.
//                return CvParsingResult.Fail(
//                    fileType,
//                    CvParsingFailureReason.UnsupportedOrUnrecognizedFileType,
//                    "صيغة الملف غير مدعومة. يُسمح فقط برفع ملفات PDF أو DOCX (FR-CV-01).");
//            }

//            try
//            {
//                string text = extractor.ExtractText(fileStream);
//                return CvParsingResult.Ok(fileType, text);
//            }
//            catch (CvParsingException ex)
//            {
//                return CvParsingResult.Fail(fileType, ex.Reason, ex.Message);
//            }
//        }
//    }
//}