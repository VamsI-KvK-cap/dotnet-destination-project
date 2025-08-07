package frontend.src.app.components.adjustmenttypes;

import { Component, OnInit } from '@angular/core';
import { AdjustmentTypesService } from '../../services/adjustment-types.service';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';

@Component({
  selector: 'app-adjustment-types',
  templateUrl: './adjustment-types.component.html',
  styleUrls: ['./adjustment-types.component.css']
})
export class AdjustmentTypesComponent implements OnInit {
  adjustmentTypes: any[] = [];
  selectedAdjustmentType: any;
  errorMessage: string = '';

  constructor(private adjustmentTypesService: AdjustmentTypesService) {}

  ngOnInit(): void {
    this.getAdjustmentTypes();
  }

  getAdjustmentTypes(): void {
    this.adjustmentTypesService.getAdjustmentTypes()
      .pipe(
        catchError(error => {
          this.errorMessage = 'Failed to load adjustment types.';
          return of([]);
        })
      )
      .subscribe((data: any[]) => {
        this.adjustmentTypes = data;
      });
  }

  onSelectionChange(type: any): void {
    this.selectedAdjustmentType = type;
  }
}