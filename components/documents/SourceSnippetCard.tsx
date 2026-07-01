import { SourceChunk, SourceSnippetValue } from "@/types/document";

interface SourceSnippetCardProps {
  sourceSnippets?: SourceSnippetValue;
}

export default function SourceSnippetCard({
  sourceSnippets,
}: SourceSnippetCardProps) {
  const snippets = normalizeSnippets(sourceSnippets);

  if (snippets.length === 0) {
    return null;
  }

  return (
    <div className="mt-4 rounded-lg border border-gray-700 bg-gray-800 p-4">
      <h4 className="text-sm font-semibold text-white">
        Source snippet
      </h4>

      <div className="mt-3 space-y-3">
        {snippets.map((snippet, index) => (
          <blockquote
            key={`${snippet}-${index}`}
            className="border-l-4 border-gray-600 pl-4 text-sm leading-6 text-gray-300"
          >
            {snippet}
          </blockquote>
        ))}
      </div>
    </div>
  );
}

function normalizeSnippets(sourceSnippets?: SourceSnippetValue): string[] {
  if (!sourceSnippets) {
    return [];
  }

  if (Array.isArray(sourceSnippets)) {
    return sourceSnippets
      .map((sourceSnippet) => convertSnippetToText(sourceSnippet))
      .filter((snippet) => snippet.length > 0);
  }

  const singleSnippet = convertSnippetToText(sourceSnippets);

  if (!singleSnippet) {
    return [];
  }

  return [singleSnippet];
}

function convertSnippetToText(sourceSnippet: string | SourceChunk): string {
  if (typeof sourceSnippet === "string") {
    return sourceSnippet;
  }

  if (sourceSnippet.preview) {
    return formatChunkText(sourceSnippet.chunkIndex, sourceSnippet.preview);
  }

  if (sourceSnippet.content) {
    return formatChunkText(sourceSnippet.chunkIndex, sourceSnippet.content);
  }

  return "";
}

function formatChunkText(
  chunkIndex: number | undefined,
  text: string
): string {
  if (chunkIndex === undefined || chunkIndex === null) {
    return text;
  }

  return `Chunk ${chunkIndex}: ${text}`;
}