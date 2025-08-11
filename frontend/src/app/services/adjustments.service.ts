package services;

import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export interface Adjustment {
  id: number;
  name: string;
  value: number;
}

@Injectable({
  providedIn: 'root'
})
export class AdjustmentsService {
  private readonly apiUrl = '/api/adjustments/sortie';

  constructor(private http: HttpClient) {}

  getSortieAdjustments(): Observable<Adjustment[]> {
    return this.http.get<Adjustment[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    return throwError(() => {
      if (error.error instanceof ErrorEvent) {
        return new Error(`Client-side error: ${error.error.message}`);
      } else {
        return new Error(`Server-side error: ${error.status} - ${error.message}`);
      }
    });
  }
}