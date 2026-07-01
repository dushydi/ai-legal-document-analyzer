interface SummaryPanelProps {
  summary?: string | null;
}

export default function SummaryPanel({ summary }: SummaryPanelProps) {
  return (
    <section className="rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
      <h2 className="text-lg font-semibold text-white">
        AI Summary
      </h2>

      {summary ? (
        <p className="mt-3 whitespace-pre-line text-sm leading-6 text-gray-200">
          {summary}
        </p>
      ) : (
        <p className="mt-3 text-sm text-gray-400">
          No summary available yet.
        </p>
      )}
    </section>
  );
}