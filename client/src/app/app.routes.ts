import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Dashboard } from './dashboard/dashboard';
import { Users } from './users/users';
import { Items } from './inventory/items/items';
import { Warehouses } from './inventory/warehouses/warehouses';
import { Stock } from './inventory/stock/stock';
import { COA } from './finance/coa/coa';
import { JournalVoucher } from './finance/jv/jv';
import { CostCenters } from './finance/cost-centers/cost-centers';
import { FinanceReports } from './finance/reports/reports';
import { DashboardHome } from './dashboard/home/home';
import { Sales } from './sales/sales';
import { Purchasing } from './purchasing/purchasing';
import { HR } from './hr/hr';
import { Payroll } from './payroll/payroll';
import { POS } from './pos/pos';
import { Manufacturing } from './manufacturing/manufacturing';

export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' },
    { path: 'login', component: Login },
    { 
        path: 'dashboard', 
        component: Dashboard,
        children: [
            { path: '', component: DashboardHome },
            { path: 'users', component: Users },
            { path: 'inventory', children: [
                { path: 'items', component: Items },
                { path: 'warehouses', component: Warehouses },
                { path: 'stock', component: Stock }
            ]},
            { path: 'finance', children: [
                { path: 'coa', component: COA },
                { path: 'jv', component: JournalVoucher },
                { path: 'cost-centers', component: CostCenters },
                { path: 'reports', component: FinanceReports }
            ]},
            { path: 'sales', component: Sales },
            { path: 'purchasing', component: Purchasing },
            { path: 'hr', component: HR },
            { path: 'payroll', component: Payroll },
            { path: 'pos', component: POS },
            { path: 'manufacturing', component: Manufacturing },
        ]
    },
];
