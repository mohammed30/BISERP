import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-finance-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reports.html',
  styleUrl: './reports.css'
})
export class FinanceReports implements OnInit {
  private http = inject(HttpClient);
  
  activeReport = signal('trial-balance');
  reportData = signal<any[]>([]);
  isLoading = signal(false);
  today = new Date();

  ngOnInit() {
    this.loadReport();
  }

  setReport(type: string) {
    this.activeReport.set(type);
    this.loadReport();
  }

  loadReport() {
    this.isLoading.set(true);
    this.http.get<any>(`https://localhost:7165/api/finance/reports/${this.activeReport()}`).subscribe(res => {
      if (res.succeeded) {
        this.reportData.set(res.data);
      }
      this.isLoading.set(false);
    });
  }

  get totalDebit() {
    return this.reportData().reduce((sum, item) => sum + (item.debit || 0), 0);
  }

  get totalCredit() {
    return this.reportData().reduce((sum, item) => sum + (item.credit || 0), 0);
  }

  get netProfit() {
    return this.reportData().reduce((sum, item) => {
        // Income is negative in DB usually but let's assume balance logic
        if (item.type === 4) return sum - item.balance; // Income
        if (item.type === 5) return sum + item.balance; // Expense
        return sum;
    }, 0);
  }

  print() {
    window.print();
  }
}
