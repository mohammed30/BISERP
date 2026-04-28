import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

interface JVEntry {
  accountId: string;
  accountName?: string;
  debit: number;
  credit: number;
  memo: string;
}

@Component({
  selector: 'app-jv',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './jv.html',
  styleUrl: './jv.css'
})
export class JournalVoucher implements OnInit {
  private http = inject(HttpClient);
  
  voucherDate = signal(new Date().toISOString().substring(0, 10));
  description = signal('');
  entries = signal<JVEntry[]>([
    { accountId: '', debit: 0, credit: 0, memo: '' },
    { accountId: '', debit: 0, credit: 0, memo: '' }
  ]);
  
  accounts = signal<any[]>([]);

  ngOnInit() {
    this.loadAccounts();
  }

  loadAccounts() {
    this.http.get<any>('https://localhost:7165/api/finance/accounts').subscribe(res => {
      if (res.succeeded) {
        this.accounts.set(res.data);
      }
    });
  }

  addEntry() {
    this.entries.update(prev => [...prev, { accountId: '', debit: 0, credit: 0, memo: '' }]);
  }

  removeEntry(index: number) {
    if (this.entries().length > 2) {
      this.entries.update(prev => prev.filter((_, i) => i !== index));
    }
  }

  get totalDebit() {
    return this.entries().reduce((sum, e) => sum + (Number(e.debit) || 0), 0);
  }

  get totalCredit() {
    return this.entries().reduce((sum, e) => sum + (Number(e.credit) || 0), 0);
  }

  get isBalanced() {
    return this.totalDebit === this.totalCredit && this.totalDebit > 0;
  }

  save() {
    if (!this.isBalanced) {
      alert('القيد غير متوازن!');
      return;
    }

    const body = {
      voucherDate: this.voucherDate(),
      description: this.description(),
      entries: this.entries().map(e => ({
        accountId: e.accountId,
        debit: e.debit,
        credit: e.credit,
        memo: e.memo
      }))
    };

    this.http.post('https://localhost:7165/api/finance/jv', body).subscribe((res: any) => {
      if (res.succeeded) {
        alert('تم حفظ القيد بنجاح: ' + res.data);
        this.reset();
      } else {
        alert('خطأ: ' + res.errors.join(', '));
      }
    });
  }

  reset() {
    this.voucherDate.set(new Date().toISOString().substring(0, 10));
    this.description.set('');
    this.entries.set([
      { accountId: '', debit: 0, credit: 0, memo: '' },
      { accountId: '', debit: 0, credit: 0, memo: '' }
    ]);
  }
}
