import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzBreadCrumbModule } from 'ng-zorro-antd/breadcrumb';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzPopoverModule } from 'ng-zorro-antd/popover';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzMessageModule, NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';

@NgModule({
  imports: [
    CommonModule,
    NzMenuModule,
    NzIconModule,
    NzAvatarModule,
    NzButtonModule,
    NzCardModule,
    NzBreadCrumbModule,
    NzDropDownModule,
    NzSelectModule,
    NzPopoverModule,
    NzFormModule,
    NzMessageModule,
    NzModalModule,
    NzTableModule,
    NzGridModule,
    NzStatisticModule
  ],
  exports: [
    NzMenuModule,
    NzIconModule,
    NzAvatarModule,
    NzButtonModule,
    NzCardModule,
    NzBreadCrumbModule,
    NzDropDownModule,
    NzSelectModule,
    NzPopoverModule,
    NzFormModule,
    NzMessageModule,
    NzModalModule,
    NzTableModule,
     NzGridModule,
    NzStatisticModule
  ],
  providers: [
    NzMessageService, 
    NzModalService  
  ]
})
export class NgZorroTsModule { }
