import { Directive, Input, TemplateRef, ViewContainerRef } from '@angular/core';
import { userModel } from '../model/userModel';
import { EncryptionService } from '../services/crypto/encryption.service';

@Directive({
  selector: '[appRoleDirective]',
  standalone: true
})
export class RoleDirective {

  private currentUserRole: string | null = null;

  constructor(
    private templateRef: TemplateRef<any>,
    private viewContainer: ViewContainerRef,
    private encryptService:EncryptionService
  ) { }

  @Input() set appRoleDirective(requiredRoles: string | string[]) {
    const userData = this.encryptService.decryptData(sessionStorage.getItem('us_data')!);

    if (!userData) {
      this.viewContainer.clear();
      return;
    }

    try {
      const user = JSON.parse(userData);
      const userRole = user.role || user.Role;

      const allowedRoles = Array.isArray(requiredRoles)
        ? requiredRoles
        : [requiredRoles];

      if (allowedRoles.includes(userRole)) {
        this.viewContainer.createEmbeddedView(this.templateRef);
      } else {
        this.viewContainer.clear();
      }
    } catch (error) {
      console.error('Error al leer el rol:', error);
      this.viewContainer.clear();
    }
  }
}
