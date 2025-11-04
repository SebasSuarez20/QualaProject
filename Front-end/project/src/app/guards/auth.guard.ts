import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { AuthLoggedService } from '../services/auth-logged.service';
import { EncryptionService } from '../services/crypto/encryption.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard {
  constructor(private router: Router,private loggedService:AuthLoggedService,private encrypt:EncryptionService) {}

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    if(!this.loggedService.validatorTokenLogged()){ 
      this.router.navigate([""]);
      return false;
    }
    return true;
  }
  
}