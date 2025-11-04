import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgZorroTsModule } from '../ng-zorro.ts/ng-zorro.ts.module';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from '../../pages/login/login.component';
import { RoleDirective } from '../../directive/role.directive';
import { SharedModuleModule } from '../SharedModule/shared-module/shared-module.module';

const routes: Routes = [
  { path: '', component: LoginComponent } 
];

@NgModule({
  declarations: [LoginComponent],
  imports: [
    CommonModule,
    SharedModuleModule,
    RouterModule.forChild(routes)
  ]
})
export class LoginModule { }
