import Link from "next/link";
import DocumentList from "@/components/documents/DocumentList";

export default function DocumentsPage() {
  return (
    <main className="mx-auto max-w-5xl px-6 py-10">
      <div className="mb-6 flex items-center justify-between gap-4">
        <div>
          <h1 className="text-3xl font-bold tracking-tight text-white">
            Documents
          </h1>

          <p className="mt-2 text-sm text-gray-300">
            Manage uploaded legal documents and review their analysis status.
          </p>
        </div>

        <Link
          href="/upload"
          className="rounded-lg bg-gray-900 px-4 py-2 text-sm font-medium text-white"
        >
          Upload document
        </Link>
      </div>

      <DocumentList />
    </main>
  );
}