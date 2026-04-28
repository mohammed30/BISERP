import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FinanceService } from '../finance.service';

@Component({
  selector: 'app-coa',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './coa.html',
})
export class COA implements OnInit {
  private financeService = inject(FinanceService);
  
  accounts = signal<any[]>([]);
  isLoading = signal(false);

  ngOnInit() {
    this.load();
  }

  load() {
    this.isLoading.set(true);
    this.financeService.getAccounts().subscribe({
      next: (res: any) => {
        this.accounts.set(res.data || []);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }
}
