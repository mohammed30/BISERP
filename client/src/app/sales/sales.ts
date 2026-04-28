import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-sales',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="module-container">
      <div class="module-header">
        <h1>المبيعات</h1>
        <button class="btn btn-primary">فاتورة بيع جديدة</button>
      </div>
      <div class="stats-row">
        <div class="stat-box">إجمالي المبيعات: 120,000 ر.س</div>
        <div class="stat-box">الفواتير المستحقة: 15</div>
      </div>
      <div class="data-card">
        <h3>آخر الفواتير</h3>
        <p>سيتم عرض قائمة الفواتير هنا...</p>
      </div>
    </div>
  `,
  styles: [`
    .module-container { padding: 2rem; color: var(--text-main); }
    .module-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .stats-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; margin-bottom: 2rem; }
    .stat-box { background: var(--surface); padding: 1.5rem; border-radius: 1rem; border: 1px solid var(--border); box-shadow: var(--shadow); font-weight: bold; }
    .data-card { background: var(--surface); padding: 2rem; border-radius: 1rem; border: 1px solid var(--border); min-height: 200px; }
  `]
})
export class Sales {}
