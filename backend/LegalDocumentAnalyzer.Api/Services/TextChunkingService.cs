namespace LegalDocumentAnalyzer.Api.Services
{
    public class TextChunkingService : ITextChunkingService
    {
        public List<string> ChunkText(string text, int chunkSize = 1000, int overlap = 200)
        {
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
            {
                return chunks;
            }

            if (chunkSize <= 0)
            {
                throw new ArgumentException("Chunk size must be greater than zero.", nameof(chunkSize));
            }

            if (overlap < 0)
            {
                throw new ArgumentException("Overlap cannot be negative.", nameof(overlap));
            }

            if (overlap >= chunkSize)
            {
                throw new ArgumentException("Overlap must be smaller than chunk size.", nameof(overlap));
            }

            var cleanedText = text.Trim();
            var start = 0;

            while (start < cleanedText.Length)
            {
                var length = Math.Min(chunkSize, cleanedText.Length - start);
                var chunk = cleanedText.Substring(start, length).Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                {
                    chunks.Add(chunk);
                }

                if (start + length >= cleanedText.Length)
                {
                    break;
                }

                start += chunkSize - overlap;
            }

            return chunks;
        }
    }
}