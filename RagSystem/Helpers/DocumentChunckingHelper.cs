using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using UglyToad.PdfPig;

namespace RagSystem.Helpers;

public static class DocumentChunckingHelper
{
    public static List<(string id, string text)> ChunkPdf(
        IFormFile file,
        int chunkSize = 500)
    {
        var chunks = new List<(string id, string text)>();
        using var pdf = PdfDocument.Open(file.OpenReadStream());

        var fullText = string.Join(" ", pdf.GetPages().Select(p => p.Text));
        var words = fullText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var currentChunk = new List<string>();
        int chunkIndex = 0;

        foreach (var word in words)
        {
            currentChunk.Add(word);
            if (string.Join(" ", currentChunk).Length >= chunkSize)
            {
                chunks.Add(($"chunk-{chunkIndex++}", string.Join(" ", currentChunk)));
                currentChunk.Clear();
            }
        }

        if (currentChunk.Count > 0)
            chunks.Add(($"chunk-{chunkIndex}", string.Join(" ", currentChunk)));

        return chunks;
    }

    public static List<(string id, string text)> ChunkDocx(
        IFormFile file,
        int chunkSize = 500)
    {
        var chunks = new List<(string id, string text)>();

        using var stream = file.OpenReadStream();
        using var doc = WordprocessingDocument.Open(stream, false);

        var fullText = string.Join(" ",
            doc.MainDocumentPart!.Document.Body!
               .Descendants<Text>()
               .Select(t => t.Text));

        var words = fullText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var currentChunk = new List<string>();
        int chunkIndex = 0;

        foreach (var word in words)
        {
            currentChunk.Add(word);
            if (string.Join(" ", currentChunk).Length >= chunkSize)
            {
                chunks.Add(($"chunk-{chunkIndex++}", string.Join(" ", currentChunk)));
                currentChunk.Clear();
            }
        }

        if (currentChunk.Count > 0)
            chunks.Add(($"chunk-{chunkIndex}", string.Join(" ", currentChunk)));

        return chunks;
    }

    public static List<(string id, string text)> ChunkText(string text, int chunkSize = 500)
    {
        var chunks = new List<(string id, string text)>();

        if (string.IsNullOrWhiteSpace(text))
            return chunks;

        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var currentChunk = new List<string>();
        int chunkIndex = 0;

        foreach (var word in words)
        {
            currentChunk.Add(word);
            if (string.Join(" ", currentChunk).Length >= chunkSize)
            {
                chunks.Add(($"chunk-{chunkIndex++}", string.Join(" ", currentChunk)));
                currentChunk.Clear();
            }
        }

        if (currentChunk.Count > 0)
            chunks.Add(($"chunk-{chunkIndex}", string.Join(" ", currentChunk)));

        return chunks;
    }
}
