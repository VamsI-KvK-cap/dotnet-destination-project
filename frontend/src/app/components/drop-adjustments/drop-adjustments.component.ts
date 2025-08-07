import { Component, OnInit } from '@angular/core';
import { DropAdjustmentsService } from '../../services/drop-adjustments.service';
import { DropAdjustment } from '../../models/drop-adjustment.model';

@Component({
  selector: 'app-drop-adjustments',
  templateUrl: './drop-adjustments.component.html',
  styleUrls: ['./drop-adjustments.component.css']
})
export class DropAdjustmentsComponent implements OnInit {
  dropAdjustments: DropAdjustment[] = [];
  isLoading: boolean = false;
  errorMessage: string | null = null;

  constructor(private dropAdjustmentsService: DropAdjustmentsService) {}

  ngOnInit(): void {
    this.fetchDropAdjustments();
  }

  private fetchDropAdjustments(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.dropAdjustmentsService.getDropAdjustments().subscribe({
      next: (data: DropAdjustment[]) => {
        this.dropAdjustments = data;
        this.isLoading = false;
      },
      error: (error: any) => {
        this.errorMessage = 'Failed to load drop adjustments. Please try again later.';
        this.isLoading = false;
      }
    });
  }
}