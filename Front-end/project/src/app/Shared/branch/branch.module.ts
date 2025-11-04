import { NgModule } from '@angular/core';
import { BranchComponent } from '../../pages/branch/branch.component';
import { RouterModule, Routes } from '@angular/router';
import { SharedModuleModule } from '../SharedModule/shared-module/shared-module.module';
import { CommonModule } from '@angular/common';

const routes: Routes = [
  { path: '', component: BranchComponent }
];

@NgModule({
  declarations: [BranchComponent],
  imports: [
    CommonModule,
    SharedModuleModule,
     RouterModule.forChild(routes)
  ]
})
export class BranchModule { }
