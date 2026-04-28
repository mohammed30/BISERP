import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryService } from '../inventory.service';

@Component({
  selector: 'app-stock',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './stock.html',
})
export class Stock {
  private inventoryService = inject(InventoryService);
  
  items = signal<any[]>([]);
  warehouses = signal<any[]>([]);
  
  transaction = {
    itemId: '',
    warehouseId: '',
    quantity: 0,
    type: 3, // Adjustment
    referenceNumber: '',
    remarks: ''
  };

  ngOnInit() {
    this.inventoryService.getItems().subscribe(res => this.items.set(res.data || []));
    this.inventoryService.getWarehouses().subscribe(res => this.warehouses.set(res.data || []));
  }

  submit() {
    this.inventoryService.recordTransaction(this.transaction).subscribe({
      next: () => {
        alert('تم تسجيل الحركة بنجاح');
      }
    });
  }
}
