"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { deleteDocument, getDocuments } from "@/lib/api";
import { DocumentSummary } from "@/types/document";
import DocumentStatusBadge from "@/components/documents/DocumentStatusBadge";

export default function DocumentList() {
  const [documents, setDocuments] = useState<DocumentSummary[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [deletingDocumentId, setDeletingDocumentId] = useState("");
  const [errorMessage, setErrorMessage] = useState("");

  useEffect(() => {
    loadDocuments();
  }, []);

  async function loadDocuments() {
    try {
      setIsLoading(true);
      setErrorMessage("");

      const result = await getDocuments();

      setDocuments(result);
    } catch {
      setErrorMessage("Failed to load documents. Please check the backend API.");
    } finally {
      setIsLoading(false);
    }
  }

  async function handleDelete(documentId: string, fileName: string) {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${fileName}"?`
    );

    if (!confirmed) {
      return;
    }

    try {
      setDeletingDocumentId(documentId);
      setErrorMessage("");

      await deleteDocument(documentId);

      // Remove deleted document from the current list without reloading the page.
      setDocuments((currentDocuments) =>
        currentDocuments.filter(
          (documentItem) => documentItem.id !== documentId
        )
      );
    } catch {
      setErrorMessage("Failed to delete document. Please try again.");
    } finally {
      setDeletingDocumentId("");
    }
  }

  if (isLoading) {
    return (
      <div className="rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
        <p className="text-sm text-gray-300">Loading documents...</p>
      </div>
    );
  }

  if (errorMessage && documents.length === 0) {
    return (
      <div className="rounded-xl border border-red-200 bg-red-50 p-6">
        <p className="text-sm text-red-700">{errorMessage}</p>

        <button
          type="button"
          onClick={loadDocuments}
          className="mt-4 rounded-lg bg-red-700 px-4 py-2 text-sm font-medium text-white"
        >
          Try again
        </button>
      </div>
    );
  }

  if (documents.length === 0) {
    return (
      <div className="rounded-xl border border-gray-700 bg-gray-900 p-6 text-center shadow-sm">
        <h2 className="text-lg font-semibold text-white">
          No documents found
        </h2>

        <p className="mt-2 text-sm text-gray-300">
          Upload your first legal document to see it here.
        </p>

        <Link
          href="/upload"
          className="mt-5 inline-block rounded-lg bg-gray-900 px-4 py-2 text-sm font-medium text-white"
        >
          Upload document
        </Link>
      </div>
    );
  }

  return (
    <div className="overflow-hidden rounded-xl border border-gray-700 bg-gray-900 shadow-sm">
      <div className="border-b border-gray-700 px-6 py-4">
        <h2 className="text-lg font-semibold text-white">
          Uploaded documents
        </h2>

        <p className="mt-1 text-sm text-gray-300">
          View uploaded legal documents and their processing status.
        </p>

        {errorMessage && (
          <p className="mt-3 text-sm text-red-600">
            {errorMessage}
          </p>
        )}
      </div>

      <div className="divide-y divide-gray-700">
        {documents.map((documentItem) => {
          const isDeleting = deletingDocumentId === documentItem.id;

          return (
            <div
              key={documentItem.id}
              className="flex items-center justify-between gap-4 px-6 py-4"
            >
              <div>
                <h3 className="font-medium text-white">
                  {documentItem.originalFileName}
                </h3>

                <p className="mt-1 text-sm text-gray-400">
                  {formatFileSize(documentItem.fileSizeBytes)}
                </p>
              </div>

              <div className="flex items-center gap-3">
                <DocumentStatusBadge status={documentItem.status} />

                <Link
                  href={`/documents/${documentItem.id}`}
                  className="rounded-lg border border-gray-600 px-3 py-2 text-sm font-medium text-gray-300 hover:bg-gray-800"
                >
                  View
                </Link>

                <button
                  type="button"
                  onClick={() =>
                    handleDelete(
                      documentItem.id,
                      documentItem.originalFileName
                    )
                  }
                  disabled={isDeleting}
                  className="rounded-lg border border-red-600 px-3 py-2 text-sm font-medium text-red-400 hover:bg-red-900 disabled:cursor-not-allowed disabled:opacity-60"
                >
                  {isDeleting ? "Deleting..." : "Delete"}
                </button>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}

function formatFileSize(fileSizeBytes?: number): string {
  if (!fileSizeBytes) {
    return "Size unavailable";
  }

  const fileSizeInKb = fileSizeBytes / 1024;

  if (fileSizeInKb < 1024) {
    return `${fileSizeInKb.toFixed(1)} KB`;
  }

  const fileSizeInMb = fileSizeInKb / 1024;

  return `${fileSizeInMb.toFixed(1)} MB`;
}