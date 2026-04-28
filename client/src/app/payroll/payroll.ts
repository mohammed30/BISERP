import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-payroll',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="module-container">
      <div class="module-header">
        <h1>الرواتب</h1>
        <button class="btn btn-primary">إصدار مسير الرواتب</button>
      </div>
      <div class="data-card">
        <h3>الشهر الحالي: أبريل 2026</h3>
        <p>بانتظار الاعتماد...</p>
      </div>
    </div>
  `,
  styles: [`
    .module-container { padding: 2rem; color: var(--text-main); }
    .module-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .data-card { background: var(--surface); padding: 2rem; border-radius: 1rem; border: 1px solid var(--border); min-height: 200px; }
  `]
})
export class Payroll {}
