import { ExtractedEntities } from "@/types/document";

interface ExtractedFieldsCardProps {
  extractedEntities?: ExtractedEntities | null;
}

export default function ExtractedFieldsCard({
  extractedEntities,
}: ExtractedFieldsCardProps) {
  return (
    <section className="rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
      <h2 className="text-lg font-semibold text-white">
        Extracted Fields
      </h2>

      <div className="mt-4 grid gap-4 md:grid-cols-2">
        <FieldItem
          label="Document Type"
          value={extractedEntities?.documentType}
        />

        <FieldItem
          label="Parties"
          value={formatFieldValue(extractedEntities?.parties)}
        />

        <FieldItem
          label="Effective Date"
          value={extractedEntities?.effectiveDate}
        />

        <FieldItem
          label="Governing Law"
          value={extractedEntities?.governingLaw}
        />

        <FieldItem
          label="Termination Clause"
          value={extractedEntities?.terminationClause}
        />

        <FieldItem
          label="Confidentiality Clause"
          value={extractedEntities?.confidentialityClause}
        />

        <FieldItem
          label="Payment Terms"
          value={extractedEntities?.paymentTerms}
        />
      </div>
    </section>
  );
}

interface FieldItemProps {
  label: string;
  value?: string | null;
}

function FieldItem({ label, value }: FieldItemProps) {
  return (
    <div className="rounded-lg border border-gray-700 bg-gray-800 p-4">
      <p className="text-xs font-medium uppercase tracking-wide text-gray-400">
        {label}
      </p>

      <p className="mt-2 whitespace-pre-line text-sm text-gray-200">
        {value || "Not available"}
      </p>
    </div>
  );
}

function formatFieldValue(value?: string[] | string | null): string | null {
  if (!value) {
    return null;
  }

  if (Array.isArray(value)) {
    return value.join(", ");
  }

  return value;
}