import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { AdjustmentService } from '../../services/adjustment.service';

@Component({
  selector: 'app-adjustment-dialog',
  templateUrl: './adjustment-dialog.component.html',
  styleUrls: ['./adjustment-dialog.component.css']
})
export class AdjustmentDialogComponent implements OnInit, OnDestroy {
  adjustmentForm: FormGroup;
  transactionTypes: string[] = [];
  isTransactionTypeVisible: boolean = false;
  feedbackMessage: string = '';

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<AdjustmentDialogComponent>,
    private adjustmentService: AdjustmentService
  ) {}

  ngOnInit(): void {
    this.initializeForm();
    this.loadTransactionTypes();
  }

  ngOnDestroy(): void {
    this.dialogRef.close();
  }

  private initializeForm(): void {
    this.adjustmentForm = this.fb.group({
      cashDesk: ['', Validators.required],
      slotMachine: ['', Validators.required],
      transactionType: ['', Validators.required]
    });

    this.adjustmentForm.get('transactionType')?.valueChanges.subscribe(() => {
      this.updateTransactionTypeVisibility();
    });
  }

  private loadTransactionTypes(): void {
    this.adjustmentService.getTransactionTypes().subscribe((types: string[]) => {
      this.transactionTypes = types;
    });
  }

  private updateTransactionTypeVisibility(): void {
    const transactionType = this.adjustmentForm.get('transactionType')?.value;
    this.isTransactionTypeVisible = transactionType !== null && transactionType !== '';
  }

  onSubmit(): void {
    if (this.adjustmentForm.valid) {
      this.adjustmentService.validateAdjustment(this.adjustmentForm.value).subscribe((result: boolean) => {
        if (result) {
          this.dialogRef.close(this.adjustmentForm.value);
        } else {
          this.feedbackMessage = 'Validation failed. Please check your inputs.';
          this.adjustmentForm.setErrors({ invalid: true });
        }
      });
    } else {
      this.feedbackMessage = 'Form is invalid. Please fill out all required fields.';
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}