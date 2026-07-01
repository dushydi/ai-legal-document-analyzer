"use client";

import Link from "next/link";
import { useState } from "react";
import {
  extractDocumentFields,
  summarizeDocument,
  uploadDocument,
} from "@/lib/api";
import { UploadDocumentResponse } from "@/types/document";

export default function UploadCard() {
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [uploadedDocumentId, setUploadedDocumentId] = useState("");
  const [isUploading, setIsUploading] = useState(false);
  const [isSummarizing, setIsSummarizing] = useState(false);
  const [isExtractingFields, setIsExtractingFields] = useState(false);
  const [message, setMessage] = useState("");

  function handleFileChange(event: React.ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0];

    if (!file) {
      return;
    }

    setSelectedFile(file);
    setUploadedDocumentId("");
    setMessage("");
  }

  async function handleUpload() {
    if (!selectedFile) {
      setMessage("Please select a PDF or DOCX file first.");
      return;
    }

    let currentDocumentId = "";

    try {
      setIsUploading(true);
      setIsSummarizing(false);
      setIsExtractingFields(false);
      setMessage("Uploading document...");

      const uploadResult =
        await uploadDocument<UploadDocumentResponse>(selectedFile);

      if (!uploadResult?.id) {
        setMessage("Upload successful, but document id was not returned.");
        setSelectedFile(null);
        return;
      }

      currentDocumentId = uploadResult.id;
      setUploadedDocumentId(uploadResult.id);

      setIsUploading(false);
      setIsSummarizing(true);
      setMessage("Text extracted successfully. Generating summary now...");

      await summarizeDocument(uploadResult.id);

      setIsSummarizing(false);
      setIsExtractingFields(true);
      setMessage("Summary generated. Extracting key fields now...");

      await extractDocumentFields(uploadResult.id);

      setMessage("Upload, summary, and field extraction completed successfully.");
      setSelectedFile(null);
    } catch (error) {
      console.error("Upload processing error:", error);

      if (currentDocumentId) {
        setUploadedDocumentId(currentDocumentId);
        setMessage(
          "Document was uploaded, but one of the AI processing steps failed. You can still view it from the documents page."
        );
      } else {
        setMessage("Upload failed. Please check the backend API.");
      }
    } finally {
      setIsUploading(false);
      setIsSummarizing(false);
      setIsExtractingFields(false);
    }
  }

  const isBusy = isUploading || isSummarizing || isExtractingFields;

  return (
    <div className="rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
      <h1 className="text-2xl font-semibold text-white">
        Upload legal document
      </h1>

      <p className="mt-2 text-sm text-gray-300">
        Upload a contract, agreement, or policy file for analysis.
      </p>

      <div className="mt-6">
        <label className="mb-2 block text-sm font-medium text-gray-200">
          Choose document
        </label>

        <input
          type="file"
          accept=".pdf,.docx"
          onChange={handleFileChange}
          disabled={isBusy}
          className="block w-full rounded-lg border border-gray-600 bg-gray-800 p-3 text-sm text-gray-300 disabled:cursor-not-allowed disabled:opacity-60"
        />
      </div>

      {selectedFile && (
        <p className="mt-3 text-sm text-gray-300">
          Selected file: {selectedFile.name}
        </p>
      )}

      <button
        type="button"
        onClick={handleUpload}
        disabled={isBusy}
        className="mt-5 w-full rounded-lg bg-gray-700 px-4 py-3 text-sm font-medium text-white disabled:cursor-not-allowed disabled:opacity-60"
      >
        {isUploading && "Uploading..."}
        {isSummarizing && "Generating summary..."}
        {isExtractingFields && "Extracting fields..."}
        {!isBusy && "Analyze document"}
      </button>

      {message && (
        <p className="mt-4 text-sm text-gray-300">
          {message}
        </p>
      )}

      {uploadedDocumentId && (
        <div className="mt-5 flex flex-wrap gap-3">
          <Link
            href="/documents"
            className="rounded-lg border border-gray-600 px-4 py-2 text-sm font-medium text-gray-300 hover:bg-gray-800"
          >
            Back to documents
          </Link>

          <Link
            href={`/documents/${uploadedDocumentId}`}
            className="rounded-lg bg-gray-700 px-4 py-2 text-sm font-medium text-white"
          >
            View document
          </Link>
        </div>
      )}
    </div>
  );
}