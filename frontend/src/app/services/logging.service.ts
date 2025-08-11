import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class LoggingService {
  private readonly baseUrl = '/api/logging';

  constructor(private http: HttpClient) {}

  logEvent(eventName: string, userId: string): Observable<any> {
    const payload = { eventName, userId };
    return this.http.post<any>(this.baseUrl, payload).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error))
    );
  }

  logUserAction(actionType: string, userId: string, details: string): Observable<any> {
    const payload = { actionType, userId, details };
    return this.http.post<any>(`${this.baseUrl}/logUserAction`, payload).pipe(
      catchError((error: HttpErrorResponse) => this.handleError(error))
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    return throwError(() => new Error(error.error?.message || 'An error occurred while logging data.'));
  }
}