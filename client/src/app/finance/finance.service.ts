import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FinanceService {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7165/api/finance';

  // Accounts
  getAccounts(): Observable<any> {
    return this.http.get(`${this.apiUrl}/accounts`);
  }
  createAccount(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/accounts`, data);
  }

  // Journal Vouchers
  createJV(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/jv`, data);
  }
  postJV(id: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/jv/${id}/post`, {});
  }
}
