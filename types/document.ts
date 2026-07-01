export type DocumentStatus =
  | "Uploaded"
  | "Processing"
  | "TextExtracted"
  | "Summarized"
  | "Extracted"
  | "Completed"
  | "Failed";

export interface UploadDocumentResponse {
  id: string;
  originalFileName?: string;
  storedFileName?: string;
  contentType: string;
  fileType?: string;
  fileSizeBytes: number;
  status: DocumentStatus;
  extractedTextLength?: number;
}

export interface DocumentSummary {
  id: string;
  originalFileName: string;
  storedFileName?: string;
  contentType?: string;
  fileType?: string;
  fileSizeBytes?: number;
  status: DocumentStatus;
  createdAt?: string;
  updatedAt?: string;
  uploadedAt?: string;
}

export interface ExtractedEntities {
  documentType?: string | null;
  parties?: string[] | string | null;
  effectiveDate?: string | null;
  governingLaw?: string | null;
  terminationClause?: string | null;
  confidentialityClause?: string | null;
  paymentTerms?: string | null;
  rawJson?: unknown;
}

export interface DocumentDetails {
  id: string;
  originalFileName: string;
  storedFileName?: string;
  contentType?: string;
  fileType?: string;
  fileSizeBytes?: number;
  status: DocumentStatus;

  extractedText?: string | null;
  extractedTextLength?: number | null;
  chunkCount?: number | null;
  questionCount?: number | null;

  summary?: string | null;
  aiSummary?: string | null;

  // Backend currently returns extractedEntity as singular.
  extractedEntity?: ExtractedEntities | null;

  // Keep plural support in case backend is renamed later.
  extractedEntities?: ExtractedEntities | null;

  // Backup support if backend returns extracted fields directly on document.
  documentType?: string | null;
  parties?: string[] | string | null;
  effectiveDate?: string | null;
  governingLaw?: string | null;
  terminationClause?: string | null;
  confidentialityClause?: string | null;
  paymentTerms?: string | null;

  createdAt?: string;
  updatedAt?: string;
  uploadedAt?: string;
}

export interface SummarizeDocumentResponse {
  documentId?: string;
  summary?: string;
  aiSummary?: string;
  status?: DocumentStatus;
}

export interface ExtractDocumentResponse {
  documentId: string;
  documentType?: string | null;
  parties?: string[] | string | null;
  effectiveDate?: string | null;
  governingLaw?: string | null;
  terminationClause?: string | null;
  confidentialityClause?: string | null;
  paymentTerms?: string | null;
}

export interface AskDocumentQuestionRequest {
  question: string;
}

export interface SourceChunk {
  chunkIndex?: number;
  preview?: string;
  content?: string;
}

export type SourceSnippetValue =
  | string
  | SourceChunk
  | Array<string | SourceChunk>
  | null
  | undefined;

export interface AskDocumentQuestionResponse {
  documentId?: string;
  question: string;
  answer: string;
  sourceSnippet?: SourceSnippetValue;
  sourceSnippets?: SourceSnippetValue;
  sourceChunks?: SourceSnippetValue;
  usedChunkCount?: number;
}

export interface DocumentQuestionAnswer {
  id?: string;
  documentId?: string;
  question: string;
  answer: string;

  sourceSnippet?: SourceSnippetValue;
  sourceSnippets?: SourceSnippetValue;
  sourceChunks?: SourceSnippetValue;

  createdAt?: string;

  // Optional fields in case backend returns failed/rejected question records.
  status?: string;
  reason?: string;
}