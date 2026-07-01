import {
  DocumentDetails,
  DocumentSummary,
  ExtractDocumentResponse,
  SummarizeDocumentResponse,
} from "@/types/document";
import {
  AskDocumentQuestionResponse,
  DocumentQuestionAnswer,
} from "@/types/document";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL;

if (!API_BASE_URL) {
  throw new Error("NEXT_PUBLIC_API_BASE_URL is not configured.");
}

export async function uploadDocument<TResponse>(
  file: File
): Promise<TResponse | null> {
  const formData = new FormData();

  formData.append("file", file);

  const response = await fetch(`${API_BASE_URL}/api/documents/upload`, {
    method: "POST",
    body: formData,
  });

  if (!response.ok) {
    throw new Error(`Document upload failed with status ${response.status}.`);
  }

  return readResponseSafely<TResponse>(response);
}

export async function summarizeDocument(
  documentId: string
): Promise<SummarizeDocumentResponse | null> {
  const response = await fetch(
    `${API_BASE_URL}/api/documents/${documentId}/summarize`,
    {
      method: "POST",
      headers: {
        Accept: "application/json",
      },
    }
  );

  if (!response.ok) {
    throw new Error(
      `Document summarization failed with status ${response.status}.`
    );
  }

  return readResponseSafely<SummarizeDocumentResponse>(response);
}

export async function extractDocumentFields(
  documentId: string
): Promise<ExtractDocumentResponse | null> {
  const response = await fetch(
    `${API_BASE_URL}/api/documents/${documentId}/extract`,
    {
      method: "POST",
      headers: {
        Accept: "application/json",
      },
    }
  );

  if (!response.ok) {
    throw new Error(
      `Document field extraction failed with status ${response.status}.`
    );
  }

  return readResponseSafely<ExtractDocumentResponse>(response);
}

export async function getDocuments(): Promise<DocumentSummary[]> {
  const response = await fetch(`${API_BASE_URL}/api/documents`, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  });

  if (!response.ok) {
    throw new Error(`Failed to load documents. Status: ${response.status}`);
  }

  const result = await readResponseSafely<DocumentSummary[]>(response);

  return result ?? [];
}

export async function getDocumentById(
  documentId: string
): Promise<DocumentDetails> {
  const response = await fetch(`${API_BASE_URL}/api/documents/${documentId}`, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  });

  if (!response.ok) {
    const errorResponse = await response.text();

    throw new Error(
      `Failed to load document. Status: ${response.status}. Response: ${errorResponse}`
    );
  }

  const result = await readResponseSafely<DocumentDetails>(response);

  if (!result) {
    throw new Error("Document details API returned an empty response.");
  }

  return result;
}
export async function askDocumentQuestion(
  documentId: string,
  question: string
): Promise<AskDocumentQuestionResponse> {
  const response = await fetch(`${API_BASE_URL}/api/documents/${documentId}/ask`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify({
      question,
    }),
  });

  if (!response.ok) {
    const errorResponse = await response.text();

    throw new Error(
      `Failed to ask question. Status: ${response.status}. Response: ${errorResponse}`
    );
  }

  const result = await readResponseSafely<AskDocumentQuestionResponse>(response);

  if (!result) {
    throw new Error("Question API returned an empty response.");
  }

  return result;
}

export async function getDocumentQuestions(
  documentId: string
): Promise<DocumentQuestionAnswer[]> {
  const response = await fetch(
    `${API_BASE_URL}/api/documents/${documentId}/questions`,
    {
      method: "GET",
      headers: {
        Accept: "application/json",
      },
    }
  );

  if (!response.ok) {
    const errorResponse = await response.text();

    throw new Error(
      `Failed to load question history. Status: ${response.status}. Response: ${errorResponse}`
    );
  }

  const result = await readResponseSafely<DocumentQuestionAnswer[]>(response);

  return result ?? [];
}
async function readResponseSafely<TResponse>(
  response: Response
): Promise<TResponse | null> {
  const responseText = await response.text();

  if (!responseText) {
    return null;
  }

  return JSON.parse(responseText) as TResponse;
}
export async function deleteDocument(documentId: string): Promise<void> {
  const response = await fetch(`${API_BASE_URL}/api/documents/${documentId}`, {
    method: "DELETE",
    headers: {
      Accept: "application/json",
    },
  });

  if (!response.ok) {
    const errorResponse = await response.text();

    throw new Error(
      `Failed to delete document. Status: ${response.status}. Response: ${errorResponse}`
    );
  }
}