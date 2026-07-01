import { DocumentStatus } from "@/types/document";

interface DocumentStatusBadgeProps {
  status: DocumentStatus;
}

export default function DocumentStatusBadge({
  status,
}: DocumentStatusBadgeProps) {
  const badgeClassName = getBadgeClassName(status);

  return (
    <span className={`rounded-full px-3 py-1 text-xs font-medium ${badgeClassName}`}>
      {status}
    </span>
  );
}

function getBadgeClassName(status: DocumentStatus): string {
  switch (status) {
    case "Completed":
    case "Summarized":
      return "bg-green-100 text-green-700";

    case "Processing":
      return "bg-blue-100 text-blue-700";

    case "Failed":
      return "bg-red-100 text-red-700";

    case "Uploaded":
    case "TextExtracted":
      return "bg-yellow-100 text-yellow-700";

    default:
      return "bg-gray-100 text-gray-700";
  }
}