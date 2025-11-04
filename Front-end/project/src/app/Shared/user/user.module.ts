import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { NgZorroTsModule } from '../ng-zorro.ts/ng-zorro.ts.module';
import { UserComponent } from '../../pages/user/user.component';
import { RouterModule, Routes } from '@angular/router';
import { RoleDirective } from '../../directive/role.directive';
import { SharedModuleModule } from '../SharedModule/shared-module/shared-module.module';

const routes: Routes = [
  { path: '', component: UserComponent } 
];

@NgModule({
  declarations: [UserComponent],
  imports: [
    CommonModule,
    SharedModuleModule,
    RouterModule.forChild(routes)
  ],
  exports:[
    NgZorroTsModule,
    ReactiveFormsModule,
    CommonModule
  ],
})
export class UserModule { }
