interface TextPreviewPanelProps {
  extractedText?: string | null;
}

export default function TextPreviewPanel({
  extractedText,
}: TextPreviewPanelProps) {
  const previewText = getPreviewText(extractedText);

  return (
    <section className="rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
      <h2 className="text-lg font-semibold text-white">
        Extracted Text Preview
      </h2>

      {previewText ? (
        <pre className="mt-3 max-h-80 overflow-auto whitespace-pre-wrap rounded-lg bg-gray-800 p-4 text-sm leading-6 text-gray-200">
          {previewText}
        </pre>
      ) : (
        <p className="mt-3 text-sm text-gray-400">
          No extracted text available.
        </p>
      )}
    </section>
  );
}

function getPreviewText(extractedText?: string | null): string {
  if (!extractedText) {
    return "";
  }

  const maximumLength = 3000;

  if (extractedText.length <= maximumLength) {
    return extractedText;
  }

  return `${extractedText.slice(0, maximumLength)}...`;
}