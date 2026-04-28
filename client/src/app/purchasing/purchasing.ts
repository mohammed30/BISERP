import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-purchasing',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="module-container">
      <div class="module-header">
        <h1>المشتريات</h1>
        <button class="btn btn-primary">طلب شراء جديد</button>
      </div>
      <div class="data-card">
        <h3>قائمة الموردين والطلبات</h3>
        <p>جاري تحميل البيانات...</p>
      </div>
    </div>
  `,
  styles: [`
    .module-container { padding: 2rem; color: var(--text-main); }
    .module-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .data-card { background: var(--surface); padding: 2rem; border-radius: 1rem; border: 1px solid var(--border); min-height: 200px; }
  `]
})
export class Purchasing {}
