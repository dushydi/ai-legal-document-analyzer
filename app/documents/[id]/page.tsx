"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { getDocumentById } from "@/lib/api";
import { DocumentDetails, ExtractedEntities } from "@/types/document";
import DocumentStatusBadge from "@/components/documents/DocumentStatusBadge";
import SummaryPanel from "@/components/documents/SummaryPanel";
import ExtractedFieldsCard from "@/components/documents/ExtractedFieldsCard";
import TextPreviewPanel from "@/components/documents/TextPreviewPanel";
import QuestionBox from "@/components/documents/QuestionBox";
export default function DocumentDetailsPage() {
  const params = useParams<{ id: string }>();
  const documentId = params.id;

  const [document, setDocument] = useState<DocumentDetails | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState("");

  useEffect(() => {
    loadDocument();
  }, [documentId]);

  async function loadDocument() {
    try {
      setIsLoading(true);
      setErrorMessage("");

      const documentResult = await getDocumentById(documentId);

      setDocument(documentResult);
    } catch (error) {
      console.error("Document details loading error:", error);

      if (error instanceof Error) {
        setErrorMessage(error.message);
      } else {
        setErrorMessage("Failed to load document details.");
      }
    } finally {
      setIsLoading(false);
    }
  }

  if (isLoading) {
    return (
      <main className="mx-auto max-w-5xl px-6 py-10">
        <p className="text-sm text-gray-300">
          Loading document details...
        </p>
      </main>
    );
  }

  if (errorMessage || !document) {
    return (
      <main className="mx-auto max-w-5xl px-6 py-10">
        <div className="rounded-xl border border-red-700 bg-red-900 bg-opacity-30 p-6">
          <h1 className="text-lg font-semibold text-red-300">
            Failed to load document details
          </h1>

          <p className="mt-3 whitespace-pre-wrap text-sm text-red-200">
            {errorMessage || "Document not found."}
          </p>

          <Link
            href="/documents"
            className="mt-5 inline-block rounded-lg bg-red-700 px-4 py-2 text-sm font-medium text-white"
          >
            Back to documents
          </Link>
        </div>
      </main>
    );
  }

  const summary = document.aiSummary || document.summary;
  const extractedEntities = getExtractedEntities(document);

  return (
    <main className="mx-auto max-w-5xl px-6 py-10">
      <div className="mb-6">
        <Link
          href="/documents"
          className="text-sm font-medium text-gray-300 hover:text-gray-100"
        >
          ← Back to documents
        </Link>
      </div>

      <section className="mb-6 rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
        <div className="flex flex-col gap-4 md:flex-row md:items-start md:justify-between">
          <div>
            <h1 className="text-3xl font-bold tracking-tight text-white">
              {document.originalFileName}
            </h1>

            <p className="mt-2 text-sm text-gray-400">
              {document.contentType || "Unknown content type"}
            </p>
          </div>

          <DocumentStatusBadge status={document.status} />
        </div>
      </section>

      <div className="space-y-6">
  <SummaryPanel summary={summary} />

  <ExtractedFieldsCard extractedEntities={extractedEntities} />

  <QuestionBox documentId={document.id} />

  <TextPreviewPanel extractedText={document.extractedText} />
</div>
    </main>
  );
}

function getExtractedEntities(document: DocumentDetails): ExtractedEntities | null {
  // Backend currently returns extractedEntity, singular.
  if (document.extractedEntity) {
    return document.extractedEntity;
  }

  // Keep support for plural naming if we change backend later.
  if (document.extractedEntities) {
    return document.extractedEntities;
  }

  // Backup support if fields are returned directly on the document object.
  return {
    documentType: document.documentType,
    parties: document.parties,
    effectiveDate: document.effectiveDate,
    governingLaw: document.governingLaw,
    terminationClause: document.terminationClause,
    confidentialityClause: document.confidentialityClause,
    paymentTerms: document.paymentTerms,
  };
}