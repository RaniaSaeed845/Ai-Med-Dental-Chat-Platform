using EduBot.Domain.Interfaces;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Reflection.PortableExecutable;

namespace EduBot.Infrastructure.Services;

public class PdfParserService : IPdfParser
{
    public async Task<Dictionary<int, string>> ExtractTextPerPageAsync(string path)
    {
        var pages = new Dictionary<int, string>();

        using var reader = new PdfReader(path);
        using var doc = new PdfDocument(reader);

        for (int i = 1; i <= doc.GetNumberOfPages(); i++)
        {
            var text = PdfTextExtractor.GetTextFromPage(doc.GetPage(i));
            pages[i] = text;
        }

        return pages;
    }

}
