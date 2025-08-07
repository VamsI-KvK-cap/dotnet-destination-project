import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AdjustmentTypesService {
  private readonly apiUrl = '/api/adjustment-types';

  constructor(private http: HttpClient) {}

  getAdjustmentTypes(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }
}