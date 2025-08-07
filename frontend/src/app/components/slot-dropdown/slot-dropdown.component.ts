package frontend.src.app.components.slot-dropdown;

import { Component, OnInit } from '@angular/core';
import { SlotService } from '../../services/slot.service';

@Component({
  selector: 'app-slot-dropdown',
  templateUrl: './slot-dropdown.component.html',
  styleUrls: ['./slot-dropdown.component.css']
})
export class SlotDropdownComponent implements OnInit {
  slots: { id: number; name: string }[] = [];
  selectedSlot: { id: number; name: string } | null = null;
  isLoading: boolean = false;
  hasError: boolean = false;

  constructor(private slotService: SlotService) {}

  ngOnInit(): void {
    this.fetchSlots();
  }

  fetchSlots(): void {
    this.isLoading = true;
    this.hasError = false;

    this.slotService.getSlots().subscribe({
      next: (data: { id: number; name: string }[]) => {
        this.slots = data;
        this.isLoading = false;
      },
      error: () => {
        this.hasError = true;
        this.isLoading = false;
      }
    });
  }

  onSlotChange(slot: { id: number; name: string }): void {
    this.selectedSlot = slot;
  }
}