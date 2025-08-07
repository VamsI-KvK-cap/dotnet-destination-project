import { Component, Inject, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { CashAdjustmentService } from '../../services/cash-adjustment.service';

@Component({
  selector: 'app-cash-adjustment-dialog',
  templateUrl: './cash-adjustment-dialog.component.html',
  styleUrls: ['./cash-adjustment-dialog.component.css']
})
export class CashAdjustmentDialogComponent implements OnInit, OnDestroy {
  adjustmentForm: FormGroup;
  adjustmentTypes: string[] = [];
  affectationTypes: string[] = [];
  cashDesks: any[] = [];
  terminals: any[] = [];
  slots: any[] = [];
  isTouchScreen: boolean = false;
  dialogVisible: boolean = false;

  constructor(
    private fb: FormBuilder,
    private cashAdjustmentService: CashAdjustmentService,
    public dialogRef: MatDialogRef<CashAdjustmentDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    this.initializeForm();
    this.loadAdjustmentTypes();
    this.loadAffectationTypes();
    this.loadCashDesks();
    this.loadTerminals();
    this.loadSlots();
    this.dialogVisible = true;
    this.onShow();
  }

  ngOnDestroy(): void {
    this.dialogVisible = false;
    this.cleanupResources();
  }

  initializeForm(): void {
    this.adjustmentForm = this.fb.group({
      AdjustmentType: ['', Validators.required],
      AffectationType: ['', Validators.required],
      CashDeskId: ['', Validators.required],
      SlotId: [''],
      TerminalId: ['']
    });
  }

  loadAdjustmentTypes(): void {
    this.cashAdjustmentService.getAdjustmentTypes().subscribe((types: string[]) => {
      this.adjustmentTypes = types;
    });
  }

  loadAffectationTypes(): void {
    this.cashAdjustmentService.getAffectationTypes().subscribe((types: string[]) => {
      this.affectationTypes = types;
    });
  }

  loadCashDesks(): void {
    this.cashAdjustmentService.getCashDesks().subscribe((desks: any[]) => {
      this.cashDesks = desks;
    });
  }

  loadTerminals(): void {
    this.cashAdjustmentService.getTerminals().subscribe((terminals: any[]) => {
      this.terminals = terminals;
    });
  }

  loadSlots(): void {
    this.cashAdjustmentService.getSlots().subscribe((slots: any[]) => {
      this.slots = slots;
    });
  }

  onOkClick(): void {
    if (this.adjustmentForm.valid) {
      this.cashAdjustmentService.submitAdjustment(this.adjustmentForm.value).subscribe(
        () => {
          this.dialogRef.close(true);
        },
        (error) => {
          this.handleError(error);
        }
      );
    } else {
      this.handleValidationErrors();
    }
  }

  onCancelClick(): void {
    this.dialogRef.close(false);
  }

  AjustTypeClick(type: string): void {
    this.adjustmentForm.patchValue({ AdjustmentType: type });
  }

  RdgAffectClick(type: string): void {
    this.adjustmentForm.patchValue({ AffectationType: type });
    this.toggleFieldsBasedOnAffectationType(type);
  }

  toggleFieldsBasedOnAffectationType(type: string): void {
    if (type === 'Slot') {
      this.adjustmentForm.get('SlotId')?.setValidators(Validators.required);
      this.adjustmentForm.get('TerminalId')?.clearValidators();
    } else if (type === 'Terminal') {
      this.adjustmentForm.get('TerminalId')?.setValidators(Validators.required);
      this.adjustmentForm.get('SlotId')?.clearValidators();
    } else {
      this.adjustmentForm.get('SlotId')?.clearValidators();
      this.adjustmentForm.get('TerminalId')?.clearValidators();
    }
    this.adjustmentForm.get('SlotId')?.updateValueAndValidity();
    this.adjustmentForm.get('TerminalId')?.updateValueAndValidity();
  }

  onShow(): void {
    this.cashAdjustmentService.initializeDialog().subscribe(() => {
      this.dialogVisible = true;
    });
  }

  onCloseQuery(): void {
    if (!this.adjustmentForm.valid) {
      this.handleValidationErrors();
    }
  }

  cleanupResources(): void {
    this.cashAdjustmentService.cleanup().subscribe(() => {
      this.dialogVisible = false;
    });
  }

  handleValidationErrors(): void {
    Object.keys(this.adjustmentForm.controls).forEach((field) => {
      const control = this.adjustmentForm.get(field);
      if (control?.invalid) {
        control.markAsTouched();
      }
    });
  }

  handleError(error: any): void {
    console.error('Error occurred:', error);
  }
}