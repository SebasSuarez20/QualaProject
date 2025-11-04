import { CommonModule } from '@angular/common';
import { Component, ElementRef, inject, OnInit, ViewChild } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { NgZorroTsModule } from '../../../../Shared/ng-zorro.ts/ng-zorro.ts.module';
import { HttpRequestService } from '../../../../services/http-request.service';
import { HttpErrorResponse } from '@angular/common/http';
import { AlertService } from '../../../../services/alert/alert.service';
import { delay, tap } from 'rxjs';
import { NZ_MODAL_DATA, NzModalRef } from 'ng-zorro-antd/modal';
import { userModel } from '../../../../model/userModel';

@Component({
  selector: 'app-usermodal',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,NgZorroTsModule],
  templateUrl: './usermodal.component.html',
  styleUrl: './usermodal.component.css'
})
export class UsermodalComponent implements OnInit {

    public formUser!: FormGroup;
    private readonly modalRef = inject(NzModalRef<UsermodalComponent>);
    public previewUrl: string | ArrayBuffer | null | undefined= null;
    public avatarUrl : string | null = null;
    public readonly data = inject<userModel | null>(NZ_MODAL_DATA);
    public currentYer:string = ""; // validamos si es mayor de edad.
    @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
   
   constructor(private fb: FormBuilder,private service:HttpRequestService,private toastService:AlertService) {

     const today = new Date();
    const year = today.getFullYear() - 18; // Año límite
    const month = today.getMonth() + 1; // getMonth() devuelve 0-11
    const day = today.getDate();

    this.currentYer = `${year}-${month.toString().padStart(2, '0')}-${day.toString().padStart(2, '0')}`;

   }

  ngOnInit(): void {
    this.formUser = this.fb.group({
      id:[null],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      routePhoto: [''],
      user: ['', Validators.required],
      password: ['', 
        [
    Validators.required,
    Validators.minLength(8),
    Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&_.-])[A-Za-z\d@$!%*?&_.-]{8,}$/)
  ]
      ],
      birthDay: ['', Validators.required],
      role: ['', Validators.required],
      filePhoto:[null]
    });


    if(this.data!=null){

        this.formUser.get('user')?.clearValidators();
        this.formUser.get('password')?.clearValidators();

        this.formUser.get("id")?.setValue(this.data.id);
        this.formUser.get("firstName")?.setValue(this.data.firstName);
        this.formUser.get("lastName")?.setValue(this.data.lastName);
        console.log(this.data.routePhoto);
        this.formUser.get("routePhoto")?.setValue(this.data.routePhoto);
        this.formUser.get("birthDay")?.setValue(this.data.birthDay.split('T')[0]);
        this.formUser.get("role")?.setValue(this.data.role);
        this.avatarUrl = this.data.routePhoto;

        
    }

     
  }




   public onFileSelected(event: any): void {
    const file = event.target.files[0];
     if (file) {
       const reader = new FileReader();
       reader.onload = (e: any) => {
         this.avatarUrl = e.target.result;
         console.log(this.avatarUrl);
       };
       reader.readAsDataURL(file);
       this.formUser.patchValue({ filePhoto: file });
     }

  }

  public triggerEventFile(){
      this.fileInput.nativeElement.click();
  }


  public insertAndUpdate(formData:FormData,url:string = "User/insert-user"){

    this.service.HttpFormData<number>(url, formData).
        pipe(
          tap((res) => {
            if (res.data === 1) {
              this.toastService.showSucess(res.message, 1250).subscribe();
            }
          }),
          delay(1500)
        ).
        subscribe({
          next: (res) => {
            this.modalRef.close({ success: true });
          },
          error: (err: HttpErrorResponse) => {
            console.error("Error: ", err);
               this.toastService.showError("Error: no se creo correctamente el usuario.", 1250).subscribe();
          }
        });

  }

  public onsubmit(){
    if(this.formUser.valid){

      const formValue = this.formUser.value;
    const formData = new FormData();

    formData.append('FirstName', formValue.firstName);
    formData.append('LastName', formValue.lastName);

    // se valida si viene desde un insertar ya que por seguridad se valida solo para insert, 
    // en otro modulo se manejara la actualizacion de dichos campos.
      if (this.data == null) {
        formData.append('User', formValue.user);
        formData.append('Password', formValue.password);
      } else {
        formData.append("Id", formValue.id);

        if (this.data.routePhoto !== null) {
          formData.append('RoutePhoto', formValue.routePhoto);
        }
      }

    formData.append('BirthDay', formValue.birthDay);
    formData.append('Role', formValue.role);

    if (formValue.filePhoto instanceof File) {
      formData.append('File', formValue.filePhoto, formValue.filePhoto.name);
    }

    if(this.formUser.get('id')?.value!=null){
        this.insertAndUpdate(formData,'User/update-user');
        return;
    }

    this.insertAndUpdate(formData,'User/insert-user');

  
    } else {

      this.formUser.markAllAsTouched();
      const passwordControl = this.formUser.get("password");

      if (!passwordControl?.valid) {

         const errors = passwordControl?.errors;

         if(errors?.["required"]) this.toastService.showError("La contraseña es obligatoria.", 1200).subscribe();
         if(errors?.["minlength"]) this.toastService.showError("Debe tener al menos 8 caracteres.r", 1200).subscribe();
         if(errors?.["pattern"]) this.toastService.showError("Debe incluir mayúsculas, minúsculas, números y símbolos.", 1200).subscribe();

      } else {
        this.toastService.showError("Error: faltan campos por registrar", 20).subscribe();
      }

    }
  }
}
