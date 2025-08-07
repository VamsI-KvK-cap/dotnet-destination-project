package frontend.src.app.components;

import { Component } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

@Component({
  selector: 'app-cash-adjustment',
  template: `
    <h2 mat-dialog-title>{{ title }}</h2>
    <div mat-dialog-content>
      <form [formGroup]="cashAdjustmentForm">
        <div>
          <label>Adjustment Type:</label>
          <mat-radio-group formControlName="adjustmentType" (change)="onAdjustTypeClick($event)">
            <mat-radio-button *ngFor="let type of adjustmentTypes" [value]="type">{{ type }}</mat-radio-button>
          </mat-radio-group>
        </div>
        <div>
          <label>Affect:</label>
          <mat-radio-group formControlName="affectType" (change)="onAffectClick($event)">
            <mat-radio-button *ngFor="let affect of affectTypes" [value]="affect">{{ affect }}</mat-radio-button>
          </mat-radio-group>
        </div>
        <div>
          <label>Reason:</label>
          <mat-select formControlName="selectedReason">
            <mat-option *ngFor="let reason of reasons" [value]="reason">{{ reason }}</mat-option>
          </mat-select>
        </div>
      </form>
    </div>
    <div mat-dialog-actions>
      <button mat-button [disabled]="!cashAdjustmentForm.valid" (click)="onConfirm()">Confirm</button>
      <button mat-button (click)="onCancel()">Cancel</button>
    </div>
  `,
  styles: [`
    mat-dialog-content {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }
    mat-dialog-actions {
      display: flex;
      justify-content: flex-end;
      gap: 8px;
    }
  `]
})
export class CashAdjustmentComponent {
  title: string = 'Cash Adjustment';
  adjustmentTypes: string[] = ['Increase', 'Decrease'];
  affectTypes: string[] = ['Account', 'Cash'];
  reasons: string[] = ['Reason 1', 'Reason 2', 'Reason 3'];
  cashAdjustmentForm: FormGroup;

  constructor(
    private dialogRef: MatDialogRef<CashAdjustmentComponent>,
    private http: HttpClient,
    private fb: FormBuilder
  ) {
    this.cashAdjustmentForm = this.fb.group({
      adjustmentType: ['', Validators.required],
      affectType: ['', Validators.required],
      selectedReason: ['', Validators.required]
    });
  }

  onAdjustTypeClick(event: any): void {
    this.cashAdjustmentForm.patchValue({ adjustmentType: event.value });
  }

  onAffectClick(event: any): void {
    this.cashAdjustmentForm.patchValue({ affectType: event.value });
  }

  onConfirm(): void {
    if (this.cashAdjustmentForm.valid) {
      const formData = this.cashAdjustmentForm.value;
      this.http.post('/api/cash-adjustment', formData).subscribe({
        next: () => this.dialogRef.close(formData),
        error: () => alert('Error processing cash adjustment. Please try again.')
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close(null);
  }
}