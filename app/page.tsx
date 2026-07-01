import Link from "next/link";
import UploadCard from "@/components/upload/UploadCard";

export default function UploadPage() {
  return (
    <main className="mx-auto max-w-3xl px-6 py-10">
      <div className="mb-6">
        <Link
          href="/documents"
          className="inline-flex rounded-lg border border-gray-600 px-4 py-2 text-sm font-medium text-gray-300 hover:bg-gray-800"
        >
          ← Back to documents
        </Link>
      </div>

      <UploadCard />
    </main>
  );
}