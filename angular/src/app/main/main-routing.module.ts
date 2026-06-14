import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { BatchListComponent } from './old/batch-list/batch-list.component';
import { BatchDetailComponent } from './old/batch-list/batch-detail.component';
import { StockImportComponent } from './stock-import/stock-import.component';
import { StockImportDetailComponent } from './stock-import/stock-import-detail.component';
import { InventoryDashboardComponent } from './old/inventory-dashboard/inventory-dashboard.component';
import { CardLookupWarehouseComponent } from './old/card-lookup-warehouse/card-lookup-warehouse.component';
import { DistributionOrderListComponent } from './old/distribution-order-list/distribution-order-list.component';
import { RecallOrderListComponent } from './old/recall-order-list/recall-order-list.component';
import { LifecycleMonitorComponent } from './old/lifecycle-monitor/lifecycle-monitor.component';
import { LifecycleStatisticsComponent } from './old/lifecycle-statistics/lifecycle-statistics.component';
import { InventoryReportComponent } from './old/inventory-report/inventory-report.component';
import { DistributionReportComponent } from './old/distribution-report/distribution-report.component';
import { OrganizationManagementComponent } from './old/organization-management/organization-management.component';
import { StaffManagementComponent } from './old/staff-management/staff-management.component';
import { DomainValueManagementComponent } from './old/domain-value-management/domain-value-management.component';

@NgModule({
  imports: [
    RouterModule.forChild([
      {
        path: '',
        children: [
          {
            path: 'dashboard',
            loadChildren: () => import('./old/dashboard/dashboard.module').then((m) => m.DashboardModule),
            data: { permission: 'Pages.Tenant.Dashboard' },
          },
          {
            path: 'batch-list',
            component: BatchListComponent,
          },
          {
            path: 'batch-detail',
            component: BatchDetailComponent,
          },
          {
            path: 'stock-import',
            component: StockImportComponent,
          },
          {
            path: 'stock-import-detail',
            component: StockImportDetailComponent,
          },
          {
            path: 'inventory-dashboard',
            component: InventoryDashboardComponent,
          },
          {
            path: 'card-lookup-warehouse',
            component: CardLookupWarehouseComponent,
          },
          {
            path: 'distribution-orders',
            component: DistributionOrderListComponent,
          },
          {
            path: 'recall-orders',
            component: RecallOrderListComponent,
          },
          {
            path: 'lifecycle-monitor',
            component: LifecycleMonitorComponent,
          },
          {
            path: 'lifecycle-statistics',
            component: LifecycleStatisticsComponent,
          },
          {
            path: 'inventory-report',
            component: InventoryReportComponent,
          },
          {
            path: 'distribution-report',
            component: DistributionReportComponent,
          },
          {
            path: 'organization-management',
            component: OrganizationManagementComponent,
          },
          {
            path: 'staff-management',
            component: StaffManagementComponent,
          },
          {
            path: 'domain-value-management',
            component: DomainValueManagementComponent,
          },
          { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
          { path: '**', redirectTo: 'dashboard' },
        ],
      },
    ]),
  ],
  exports: [RouterModule],
})
export class MainRoutingModule {}
