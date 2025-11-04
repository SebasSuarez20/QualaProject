import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthLoggedService } from '../../services/auth-logged.service';
import { AlertService } from '../../services/alert/alert.service';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [],
  templateUrl: './not-found.component.html',
  styleUrl: './not-found.component.css'
})
export class NotFoundComponent {

  constructor(private router:Router,private serviceLogged:AuthLoggedService,private toastService:AlertService){
      
     if(this.serviceLogged.validatorTokenLogged()) {
      this.toastService.showError("Error 404: Ruta no encontrada.", 2000).subscribe();
      this.toastService.showError("Lo sentimos, la página que intentas acceder no está disponible.", 2000).subscribe();
      this.router.navigate(["index"]);
     }
     else this.router.navigate([""]);
  }
}
