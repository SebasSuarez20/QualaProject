import { Component, HostListener, inject, OnDestroy, OnInit } from '@angular/core';
import { RouterOutlet, RouterLink, Router } from "@angular/router";
import { NgZorroTsModule } from '../../Shared/ng-zorro.ts/ng-zorro.ts.module';
import { AlertService } from '../../services/alert/alert.service';
import { IdleService } from '../../services/inactivitySystem/idle.service';
import { SharedInformationService } from '../../services/shared-information.service';
import { NzModalService } from 'ng-zorro-antd/modal';
import { EncryptionService } from '../../services/crypto/encryption.service';
import { userModel } from '../../model/userModel';
import { environment } from '../../../environments/environment';
import { SharedModuleModule } from '../../Shared/SharedModule/shared-module/shared-module.module';

@Component({
   selector: 'app-dashboard',
   standalone: true,
   imports: [RouterOutlet, 
      RouterLink,
      NgZorroTsModule,
      SharedModuleModule
   ],
   templateUrl: './sidebar.component.html',
   styleUrl: './sidebar.component.css'
})
export class DashboardComponent implements OnInit, OnDestroy {
   

   public fullName: string = "";
   public Rol:string = "";
   public avatarUrl:string | null = null;
   public apiUrl = environment.apiUrl;

   constructor(private route: Router,
       private toastService: AlertService,
       private idleTimeService: IdleService, 
       private sharedInformation: SharedInformationService<boolean>,
       private modal:NzModalService,
       private encryptService:EncryptionService
      ) { }

   ngOnInit(): void {
      this.validatorActivity();
      const { firstName, lastName,role,routePhoto } = JSON.parse(this.encryptService.decryptData(sessionStorage.getItem('us_data')!)) as userModel;

      this.fullName = firstName.concat(" ").concat(lastName);
      this.Rol = role;
      this.avatarUrl = `${this.apiUrl.replace("/api","")}files/${routePhoto}` || null;

      console.log(this.avatarUrl)
   }

   ngOnDestroy(): void {
      this.idleTimeService.rebootTime();
   }


   public validatorActivity(): void {
      this.idleTimeService.startTime(() => {
         this.modal.closeAll();
         this.sharedInformation.setDataObservable(true);
         this.exitLogged();
      })
   }

   public closeSession() {

      this.toastService.showConfirmation("¿Esta seguro de cerrar sesión?", '', 1500, 'Cerrar Sesión').subscribe({
         next: (res) => {
            if (res) {
               this.exitLogged();
            }
         }
      })


   }

   @HostListener('document:mousemove')
   @HostListener('document:keydown')
   @HostListener('document:click')
   @HostListener('document:scroll')
   private onUserActivity(): void {
      this.idleTimeService.resetTime();
   }

   public exitLogged() {
      sessionStorage.clear();
      this.route.navigateByUrl('/', { skipLocationChange: true }).then(() => {
         this.route.navigate(['/']);
      });
   }

}
