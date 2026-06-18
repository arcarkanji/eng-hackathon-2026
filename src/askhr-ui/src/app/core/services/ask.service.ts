import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, timeout } from 'rxjs';
import { environment } from '../../../environments/environment';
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
      .post<AskResponse>(`${environment.apiBaseUrl}/ask`, request)
      .pipe(timeout(this.requestTimeoutMs));
  }

  translate(request: TranslateAnswerRequest): Observable<TranslateAnswerResponse> {
    return this.http
      .post<TranslateAnswerResponse>(`${environment.apiBaseUrl}/answers/translate`, request)
      .pipe(timeout(this.requestTimeoutMs));
  }
}
