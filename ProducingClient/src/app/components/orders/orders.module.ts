import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { OrdersRoutingModule } from './orders-routing.module';
import { CustomerDropdownComponent } from './shared/customer-dropdown/customer-dropdown.component';
import { CarrierDropdownComponent } from './shared/carrier-dropdown/carrier-dropdown.component';

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    OrdersRoutingModule,
    CustomerDropdownComponent,
    CarrierDropdownComponent,
  ],
})
export class OrdersModule { }
