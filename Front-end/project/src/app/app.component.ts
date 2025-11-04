import { Component, inject, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import Swal from 'sweetalert2';
import { SharedInformationService } from './services/shared-information.service';
import { NgZorroTsModule } from './Shared/ng-zorro.ts/ng-zorro.ts.module';

@Component({
  selector: "app-root",
  standalone: true,
  imports: [CommonModule, RouterOutlet,NgZorroTsModule],
  styles: [
    `
      .errorField {
        border: 2px solid orange;
      }
    `,
  ],
  template: ` <router-outlet /> `,
})
export class AppComponent implements OnInit {



  constructor(private sharedInformation: SharedInformationService<boolean>) { }

  ngOnInit(): void {
    this.sharedInformation.getDataObservable().subscribe((res) => {
      if (res) {
        Swal.fire({
          title: 'Sesión inactiva',
          html: 'Por motivos de seguridad, tu sesión se cerró. <br><strong>Haz clic en el botón para cerrar este aviso.</strong>',
          icon: 'warning',
          toast: true,            
          position: 'bottom-end',   
          showConfirmButton: false,   
          showCloseButton: true,   
          allowOutsideClick: false,  
          allowEscapeKey: false, 
          allowEnterKey: false, 
        }).then(() => {
          this.sharedInformation.setDataObservable(null);
        });

      }
    });
  }
}