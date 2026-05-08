import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CreateOrderComponent } from './create-order/create-order.component';
import { OrderViewComponent } from './order-view/order-view.component';
import { OrdersComponent } from './orders.component';
import { EditOrderComponent } from './edit-order/edit-order.component';

const routes: Routes = [
  { path: '', component: OrdersComponent },
  { path: 'create', component: CreateOrderComponent },
  { path: 'view/:id', component: OrderViewComponent },
  { path: 'edit/:id', component: EditOrderComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class OrdersRoutingModule {}
