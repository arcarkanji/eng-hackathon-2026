export interface Citation {
  fileName: string;
  sharePointUrl?: string | null;
  chunkId: string;
  pageNumber?: number | null;
}

export interface AskRequest {
  question: string;
}

export interface AskResponse {
  answer: string;
  detectedLanguage: string;
  country: string;
  citations: Citation[];
}

export interface TranslateAnswerRequest {
  text: string;
  targetLanguage: string;
}

export interface TranslateAnswerResponse {
  translatedText: string;
  targetLanguage: string;
}

export interface ChatMessage {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  detectedLanguage?: string;
  country?: string;
  citations?: Citation[];
  isError?: boolean;
  translatedContent?: string;
  translatedLanguage?: string;
}
