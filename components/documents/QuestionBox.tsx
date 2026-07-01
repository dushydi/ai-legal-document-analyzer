"use client";

import { useEffect, useState } from "react";
import {
  askDocumentQuestion,
  getDocumentQuestions,
} from "@/lib/api";
import {
  AskDocumentQuestionResponse,
  DocumentQuestionAnswer,
} from "@/types/document";
import SourceSnippetCard from "@/components/documents/SourceSnippetCard";

interface QuestionBoxProps {
  documentId: string;
}

export default function QuestionBox({ documentId }: QuestionBoxProps) {
  const [question, setQuestion] = useState("");
  const [latestAnswer, setLatestAnswer] =
    useState<AskDocumentQuestionResponse | null>(null);
  const [questionHistory, setQuestionHistory] = useState<DocumentQuestionAnswer[]>([]);
  const [isAsking, setIsAsking] = useState(false);
  const [isLoadingHistory, setIsLoadingHistory] = useState(true);
  const [errorMessage, setErrorMessage] = useState("");

  useEffect(() => {
    loadQuestionHistory();
  }, [documentId]);

  async function loadQuestionHistory() {
    try {
      setIsLoadingHistory(true);
      setErrorMessage("");

      const result = await getDocumentQuestions(documentId);

      setQuestionHistory(result);
    } catch (error) {
      console.error("Question history error:", error);
      setErrorMessage("Failed to load question history.");
    } finally {
      setIsLoadingHistory(false);
    }
  }

  async function handleAskQuestion() {
    const trimmedQuestion = question.trim();

    if (!trimmedQuestion) {
      setErrorMessage("Please enter a question first.");
      return;
    }

    try {
      setIsAsking(true);
      setErrorMessage("");
      setLatestAnswer(null);

      const result = await askDocumentQuestion(documentId, trimmedQuestion);

      setLatestAnswer(result);
      setQuestion("");

      await loadQuestionHistory();
    } catch (error) {
      console.error("Ask question error:", error);
      setErrorMessage("Failed to answer the question. Please try again.");
    } finally {
      setIsAsking(false);
    }
  }

  return (
    <section className="rounded-xl border border-gray-700 bg-gray-900 p-6 shadow-sm">
      <h2 className="text-lg font-semibold text-white">
        Ask this document
      </h2>

      <p className="mt-2 text-sm text-gray-300">
        Ask questions based only on the uploaded document content.
      </p>

      <div className="mt-5">
        <label className="mb-2 block text-sm font-medium text-gray-200">
          Your question
        </label>

        <textarea
          value={question}
          onChange={(event) => setQuestion(event.target.value)}
          placeholder="Example: What are the payment obligations?"
          rows={4}
          disabled={isAsking}
          className="w-full rounded-lg border border-gray-600 bg-gray-800 p-3 text-sm text-gray-100 placeholder-gray-400 disabled:cursor-not-allowed disabled:opacity-60"
        />
      </div>

      <button
        type="button"
        onClick={handleAskQuestion}
        disabled={isAsking}
        className="mt-4 rounded-lg bg-gray-700 px-4 py-2 text-sm font-medium text-white disabled:cursor-not-allowed disabled:opacity-60"
      >
        {isAsking ? "Asking..." : "Ask question"}
      </button>

      {errorMessage && (
        <p className="mt-4 text-sm text-red-400">
          {errorMessage}
        </p>
      )}

      {latestAnswer && (
        <div className="mt-6 rounded-lg border border-green-800 bg-green-900 bg-opacity-30 p-4">
          <p className="text-sm font-semibold text-green-300">
            Latest answer
          </p>

          <p className="mt-3 whitespace-pre-line text-sm leading-6 text-green-200">
            {latestAnswer.answer}
          </p>

          <SourceSnippetCard
            sourceSnippets={
              latestAnswer.sourceSnippets ||
              latestAnswer.sourceChunks ||
              latestAnswer.sourceSnippet
            }
          />
        </div>
      )}

      <div className="mt-8">
        <h3 className="text-sm font-semibold text-white">
          Question history
        </h3>

        {isLoadingHistory && (
          <p className="mt-3 text-sm text-gray-400">
            Loading question history...
          </p>
        )}

        {!isLoadingHistory && questionHistory.length === 0 && (
          <p className="mt-3 text-sm text-gray-400">
            No questions asked yet.
          </p>
        )}

        {!isLoadingHistory && questionHistory.length > 0 && (
          <div className="mt-4 space-y-4">
            {questionHistory.map((questionAnswer, index) => (
              <div
                key={questionAnswer.id || `${questionAnswer.question}-${index}`}
                className="rounded-lg border border-gray-700 bg-gray-800 p-4"
              >
                <p className="text-sm font-semibold text-white">
                  Q: {questionAnswer.question}
                </p>

                <p className="mt-3 whitespace-pre-line text-sm leading-6 text-gray-200">
                  A: {questionAnswer.answer}
                </p>

                <SourceSnippetCard
                  sourceSnippets={
                    questionAnswer.sourceSnippets ||
                    questionAnswer.sourceChunks ||
                    questionAnswer.sourceSnippet
                  }
                />

                {questionAnswer.createdAt && (
                  <p className="mt-3 text-xs text-gray-500">
                    Asked on {formatDate(questionAnswer.createdAt)}
                  </p>
                )}
              </div>
            ))}
          </div>
        )}
      </div>
    </section>
  );
}

function formatDate(dateValue: string): string {
  const date = new Date(dateValue);

  if (Number.isNaN(date.getTime())) {
    return dateValue;
  }

  return date.toLocaleString();
}