import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InventoryService } from '../inventory.service';

@Component({
  selector: 'app-warehouses',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './warehouses.html',
})
export class Warehouses implements OnInit {
  private inventoryService = inject(InventoryService);
  
  warehouses = signal<any[]>([]);
  isLoading = signal(false);

  ngOnInit() {
    this.load();
  }

  load() {
    this.isLoading.set(true);
    this.inventoryService.getWarehouses().subscribe({
      next: (res: any) => {
        this.warehouses.set(res.data || []);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }
}
