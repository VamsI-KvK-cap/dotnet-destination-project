import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AdjustmentService {
  private readonly baseUrl = '/api/adjustments';

  constructor(private http: HttpClient) {}

  validateInputs(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/validate`, data).pipe(
      catchError(this.handleError)
    );
  }

  fetchAdjustmentTypes(): Observable<any> {
    return this.http.get(`${this.baseUrl}/types`).pipe(
      catchError(this.handleError)
    );
  }

  submitCashAdjustmentRequest(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/submit`, data).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: any): Observable<never> {
    return throwError(() => new Error(error.message || 'Server Error'));
  }
}