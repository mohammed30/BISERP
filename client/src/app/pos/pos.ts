import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-pos',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="pos-wrapper">
      <div class="pos-header">
        <h1>نقطة البيع (POS)</h1>
        <div class="session-info">رقم الجلسة: POS-20260425-X1</div>
      </div>
      <div class="pos-grid">
        <div class="products-section glass">
          <input type="text" placeholder="بحث عن صنف أو باركود..." class="search-box">
          <div class="products-list">
             <div class="product-item">أصناف مختارة...</div>
          </div>
        </div>
        <div class="cart-section glass">
          <h3>السلة</h3>
          <div class="cart-items">
            <p>السلة فارغة</p>
          </div>
          <div class="cart-totals">
            <div class="total-row"><span>الإجمالي:</span> 0.00 ر.س</div>
            <button class="btn btn-primary btn-block">دفع وإنهاء</button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .pos-wrapper { padding: 1.5rem; height: calc(100vh - 120px); display: flex; flex-direction: column; }
    .pos-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .pos-grid { display: grid; grid-template-columns: 2fr 1fr; gap: 1.5rem; flex: 1; }
    .products-section { padding: 1.5rem; display: flex; flex-direction: column; }
    .cart-section { padding: 1.5rem; display: flex; flex-direction: column; }
    .search-box { width: 100%; padding: 0.75rem; border-radius: 0.5rem; border: 1px solid var(--border); margin-bottom: 1.5rem; }
    .cart-totals { margin-top: auto; padding-top: 1.5rem; border-top: 1px solid var(--border); }
    .total-row { display: flex; justify-content: space-between; font-size: 1.5rem; font-weight: bold; margin-bottom: 1rem; }
    .btn-block { width: 100%; padding: 1rem; font-size: 1.1rem; }
  `]
})
export class POS {}
