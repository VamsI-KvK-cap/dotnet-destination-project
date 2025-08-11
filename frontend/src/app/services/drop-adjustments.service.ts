import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { DropAdjustment } from '../models/drop-adjustment.model';

@Injectable({
  providedIn: 'root'
})
export class DropAdjustmentsService {
  private readonly apiUrl = `${environment.apiBaseUrl}/drop-adjustments`;

  constructor(private http: HttpClient) {}

  getDropAdjustments(): Observable<DropAdjustment[]> {
    return this.http.get<DropAdjustment[]>(this.apiUrl);
  }
}