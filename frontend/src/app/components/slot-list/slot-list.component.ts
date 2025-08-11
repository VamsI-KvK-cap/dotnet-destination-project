import { Component, OnInit } from '@angular/core';
import { SlotService } from '../../services/slot.service';
import { Slot } from '../../models/slot';

@Component({
  selector: 'app-slot-list',
  templateUrl: './slot-list.component.html',
  styleUrls: ['./slot-list.component.css']
})
export class SlotListComponent implements OnInit {
  slots: Slot[] = [];
  errorMessage: string = '';
  isLoading: boolean = false;

  constructor(private slotService: SlotService) {}

  ngOnInit(): void {
    this.fetchSlots();
  }

  private fetchSlots(): void {
    this.isLoading = true;
    this.slotService.getSlots().subscribe({
      next: (data: Slot[]) => {
        this.slots = data;
        this.isLoading = false;
        if (this.slots.length === 0) {
          this.errorMessage = 'No data available';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Failed to load slot data';
        console.error('Error fetching slots:', error);
      }
    });
  }
}