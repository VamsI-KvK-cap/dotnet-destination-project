import { Component, OnInit } from '@angular/core';
import { AdjustmentService } from '../../services/adjustment.service';
import { Adjustment } from '../../models/adjustment.model';

@Component({
  selector: 'app-adjustments',
  templateUrl: './adjustments.component.html',
  styleUrls: ['./adjustments.component.css']
})
export class AdjustmentsComponent implements OnInit {
  adjustments: Adjustment[] = [];
  errorMessage: string = '';

  constructor(private adjustmentService: AdjustmentService) {}

  ngOnInit(): void {
    this.fetchAdjustments();
  }

  fetchAdjustments(): void {
    this.adjustmentService.getAdjustments().subscribe({
      next: (data: Adjustment[]) => {
        this.adjustments = data;
      },
      error: (error) => {
        this.errorMessage = `Failed to load adjustments: ${error.message || 'Please try again later.'}`;
      }
    });
  }
}