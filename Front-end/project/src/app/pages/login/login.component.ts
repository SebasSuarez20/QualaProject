import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { EncryptionService } from '../../services/crypto/encryption.service';
import { HttpRequestService } from '../../services/http-request.service';
import { NgZorroTsModule } from '../../Shared/ng-zorro.ts/ng-zorro.ts.module';
import { HttpStatusCode } from '@angular/common/http';
import { userModel } from '../../model/userModel';
import { AlertService } from '../../services/alert/alert.service';
import { catchError, debounceTime, delay, EMPTY, exhaustMap, of, Subject, tap } from 'rxjs';
import Swal from 'sweetalert2';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent implements OnInit {

  public formLogin!: FormGroup;
  public readonly year:string = new Date().toISOString().split('-')[0];
  private url = new Subject<string>();

  constructor(private router: Router, private encryption: EncryptionService,
     private fb: FormBuilder, private service: HttpRequestService,private toastService:AlertService) {

    this.formLogin = this.fb.group({
       User: ["", Validators.required],
       Password: ["", Validators.required],
    })
  }
  ngOnInit(): void {
     this.listSubject();
  }

  public submit(): void {

    if (this.formLogin.valid) {
      this.url?.next(`Login/authorize?data=${this.encryption.encryptData(this.formLogin.value)}`);
    } else {
      this.toastService.showError("Por favor, completa todos los campos obligatorios.", 2500).subscribe();
    }


  }

  public listSubject():void{
   // Nos ayuda a cuando la petición tenga una demora bastante larga para que no peticione y satura el back.
    this.url?.pipe(
       exhaustMap((url)=> this.service.getHttp<userModel>(url).pipe(
         catchError(
           err => {
             console.error("error en la petición: ",err);
             this.toastService.showError("Error: información no encontrada.",2500).subscribe();
             return EMPTY;  
           }
         )
       )
      )
    ).
     subscribe({
      next:(res)=>{
          if(res!.statusCode === HttpStatusCode.Ok){
            this.toastService.showSucess("Bienvenido al sistema,información correcta.", 1200).pipe(
              tap(() => sessionStorage.setItem("us_data", this.encryption.encryptData(JSON.stringify(res!.data)))),
              tap(()=> sessionStorage.setItem("token",res.data?.token ?? "")),
              delay(1200)
            ).subscribe(() => {
              Swal.close();
              this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
                this.router.navigate(['/index/dashboard']);
              });
            })
          }
      },
      error:(err)=>{
          console.error("error: ",err);
          this.toastService.showError("Error: información no encontrada.",2500).subscribe();
      }
     });

  }



}
