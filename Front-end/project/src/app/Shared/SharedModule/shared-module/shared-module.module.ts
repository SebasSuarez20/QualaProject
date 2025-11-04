import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RoleDirective } from '../../../directive/role.directive';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgZorroTsModule } from '../../ng-zorro.ts/ng-zorro.ts.module';
import { NumberFormatPipe } from '../../../pipes/pipes/number-format.pipe';



@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RoleDirective,
    FormsModule,
    ReactiveFormsModule,
    RoleDirective,
    NgZorroTsModule,
    NumberFormatPipe
  ],
  exports:[
    NgZorroTsModule,
    FormsModule,
    ReactiveFormsModule,
    RoleDirective
  ]
})
export class SharedModuleModule { }
