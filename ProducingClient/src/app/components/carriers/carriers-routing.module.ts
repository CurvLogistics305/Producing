import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CarriersComponent } from './carriers.component';
import { CreateCarrierComponent } from './create-carrier/create-carrier.component';
import { CarrierDetailsComponent } from './carrier-details/carrier-details.component';
import { CarrierLayoutComponent } from './carrier-layout/carrier-layout.component';
import { EditCarrierComponent } from './edit-carrier/edit-carrier.component';

const routes: Routes = [
  { path: '', component: CarriersComponent },
  { path: 'create', component: CreateCarrierComponent },
  { path: 'edit/:carrierId', component: EditCarrierComponent },
  {
    path: 'view/:carrierId',
    component: CarrierLayoutComponent,
    children: [
      { path: 'details', component: CarrierDetailsComponent }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CarriersRoutingModule { }
