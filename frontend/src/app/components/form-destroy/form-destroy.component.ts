package frontend.src.app.components.form-destroy;

import { Component } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-form-destroy',
  template: `
    <div>
      <button (click)="onDestroyForm()">Destroy Form</button>
      <p>{{ statusMessage }}</p>
    </div>
  `,
  styleUrls: ['./form-destroy.component.css']
})
export class FormDestroyComponent {
  statusMessage: string = 'Click the button to destroy the form.';

  constructor(private http: HttpClient) {}

  onDestroyForm(): void {
    this.http.post('/api/form/destroy', {}).subscribe({
      next: (response: any) => {
        if (response && response.success) {
          this.statusMessage = 'Form destruction successful.';
        } else {
          this.statusMessage = 'Form destruction failed: Invalid response from server.';
        }
      },
      error: (error: HttpErrorResponse) => {
        if (error.status === 0) {
          this.statusMessage = 'Form destruction failed: Network error.';
        } else {
          this.statusMessage = `Form destruction failed: ${error.message}`;
        }
      }
    });
  }
}