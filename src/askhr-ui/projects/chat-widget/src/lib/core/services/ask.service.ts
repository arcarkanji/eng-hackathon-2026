import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { runtimeConfig } from '../app-config';
import {
  AskRequest,
  AskResponse,
  TranslateAnswerRequest,
  TranslateAnswerResponse
} from '../models/chat.models';

@Injectable({ providedIn: 'root' })
export class AskService {
  private readonly http = inject(HttpClient);
  private readonly requestTimeoutMs = 120_000;

  ask(request: AskRequest): Observable<AskResponse> {
    return this.http
      .post<AskResponse>(`${runtimeConfig.apiBaseUrl}/ask`, request)
      .pipe(timeout(this.requestTimeoutMs));
  }

  translate(request: TranslateAnswerRequest): Observable<TranslateAnswerResponse> {
    return this.http
      .post<TranslateAnswerResponse>(`${runtimeConfig.apiBaseUrl}/answers/translate`, request)
      .pipe(timeout(this.requestTimeoutMs));
  }
}
