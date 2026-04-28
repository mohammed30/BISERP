import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-manufacturing',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="module-container">
      <div class="module-header">
        <h1>التصنيع (Manufacturing)</h1>
        <button class="btn btn-primary">أمر إنتاج جديد</button>
      </div>
      <div class="stats-row">
        <div class="stat-box">أوامر جارية: 4</div>
        <div class="stat-box">أوامر مكتملة (اليوم): 2</div>
      </div>
      <div class="data-card glass">
        <h3>قائمة المواد (BOM)</h3>
        <p>إدارة تركيبات المنتجات النهائية...</p>
      </div>
    </div>
  `,
  styles: [`
    .module-container { padding: 2rem; color: var(--text-main); }
    .module-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .stats-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; margin-bottom: 2rem; }
    .stat-box { background: var(--surface); padding: 1.5rem; border-radius: 1rem; border: 1px solid var(--border); font-weight: bold; }
    .data-card { padding: 2rem; border-radius: 1rem; min-height: 150px; background: var(--surface); border: 1px solid var(--border); }
  `]
})
export class Manufacturing {}
