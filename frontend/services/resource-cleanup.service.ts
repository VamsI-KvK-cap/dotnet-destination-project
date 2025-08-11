import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class ResourceCleanupService {
  private readonly apiUrl = '/api/resource-cleanup';

  constructor(private http: HttpClient) {}

  cleanupResources(payload: Record<string, any>): Observable<any> {
    return this.http.post<any>(this.apiUrl, payload).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    const errorMessage = error.error instanceof ErrorEvent
      ? `Client-side error: ${error.error.message}`
      : `Server-side error: ${error.status} - ${error.message}`;
    return throwError(() => new Error(errorMessage));
  }
}