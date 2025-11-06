namespace EduBot.Domain.Interfaces;

public interface IPdfParser
{
    Task<Dictionary<int, string>> ExtractTextPerPageAsync(string pdfPath);
}
