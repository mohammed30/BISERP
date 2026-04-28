import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7165/api/inventory';

  // Warehouses
  getWarehouses(): Observable<any> {
    return this.http.get(`${this.apiUrl}/warehouses`);
  }
  createWarehouse(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/warehouses`, data);
  }

  // Items
  getItems(): Observable<any> {
    return this.http.get(`${this.apiUrl}/items`);
  }
  createItem(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/items`, data);
  }

  // Categories
  getCategories(): Observable<any> {
    return this.http.get(`${this.apiUrl}/categories`);
  }

  // Units
  getUnits(): Observable<any> {
    return this.http.get(`${this.apiUrl}/units`);
  }

  recordTransaction(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/transactions`, data);
  }
}
