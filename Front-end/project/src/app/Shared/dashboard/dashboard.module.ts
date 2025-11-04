import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardComponent } from '../../components/sidebar/sidebar.component';
import { RouterModule, Routes } from '@angular/router';
import { SharedModuleModule } from '../SharedModule/shared-module/shared-module.module';
import { DashboardinitialComponent } from '../../pages/dashboardinitial/dashboardinitial.component';


const routes: Routes = [
  { path: '', component: DashboardinitialComponent } 
];


@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    SharedModuleModule,
     RouterModule.forChild(routes)
  ]
})
export class DashboardModule { }
