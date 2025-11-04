import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { NZ_MODAL_DATA, NzModalRef } from 'ng-zorro-antd/modal';

import { NgZorroTsModule } from '../../../Shared/ng-zorro.ts/ng-zorro.ts.module';
import { HttpRequestService } from '../../../services/http-request.service';
import { delay, forkJoin, tap } from 'rxjs';
import { MoneyModel } from '../../../model/MoneyModel';
import { HttpResponseModel } from '../../../interface/IResponse';
import { userModel } from '../../../model/userModel';
import { AlertService } from '../../../services/alert/alert.service';
import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { BranchModel } from '../../../model/BranchModel';
import { EncryptionService } from '../../../services/crypto/encryption.service';
import { UserModule } from '../../../Shared/user/user.module';
import { SharedModuleModule } from '../../../Shared/SharedModule/shared-module/shared-module.module';

@Component({
  selector: 'app-branchmodal',
  standalone: true,
  imports: [NgZorroTsModule, ReactiveFormsModule, FormsModule,SharedModuleModule],
  templateUrl: './branchmodal.component.html',
  styleUrl: './branchmodal.component.css'
})
export class BranchmodalComponent implements OnInit,OnDestroy {

  public formBranch!: FormGroup;
  private readonly modalRef = inject(NzModalRef<BranchmodalComponent>);
  readonly data = inject<BranchModel | null>(NZ_MODAL_DATA);

  public resultMoney: { name: string, code: string, id: number }[] = [];
  public resultUser: { name: string, code: string, id: number }[] = [];
  public rolCode:string = "";
  public currentYear:string = "";

  constructor(private fb: FormBuilder, private readonly service: HttpRequestService, private readonly toastService: AlertService,private decryptService:EncryptionService) {
    this.formBranch = this.fb.group({
      id:[null],
      descripcion: ['', Validators.required],
      direccion: ['', Validators.required],
      identificacion: ['', Validators.required],
      fechaCreacion: ['', Validators.required],
      monedaId: [-1, Validators.required],
      userId: [-1, Validators.required],
    });

const today = new Date();
    
    const date = new Date();
    this.currentYear = date.toISOString().split("T")[0];

    console.log(this.currentYear);

    this.rolCode = (JSON.parse(this.decryptService.decryptData(sessionStorage.getItem('us_data')!)) as userModel).role;

  }
 
  ngOnInit(): void {

    if (this.data != null) {
     

      this.service.getHttp<BranchModel[]>(`Branch/information-loading-for-id-Branch?id=${this.data.id}`).subscribe({
        next: (res) => {

          if (res.statusCode === HttpStatusCode.Ok) {

            console.log("Success informacion");

            const data: BranchModel | undefined = res.data?.at(0);
            console.log(data);
            this.formBranch.get("id")?.setValue(data?.id);
            this.formBranch.get("descripcion")?.setValue(data?.descripcion);
            this.formBranch.get("direccion")?.setValue(data?.direccion);
            this.formBranch.get("identificacion")?.setValue(String(data?.identificacion));
            this.formBranch.get("fechaCreacion")?.setValue(data?.fechaCreacion.split('T')[0]);
            this.formBranch.get("monedaId")?.setValue(this.rolCode === "Admin" ?  data?.idMoney : data?.nameMoney);
            this.formBranch.get("userId")?.setValue(this.rolCode === "Admin" ? data?.idUser : data?.nameUser);

           if(this.rolCode === "User"){
             this.formBranch.disable();
           }

          }

        }, error: (err: HttpErrorResponse) => {
          console.log("Error en la petición:")
          this.toastService.showError("Error: no se obtuvo la informcion correcto de la sucursal", 1500).subscribe();
        }
      })

    }

    this.loadInformation();
  }

   ngOnDestroy(): void {
     this.formBranch.setValue({
        id:null,
        descripcion:'',
        direccion:'',
        identificacion:'',
        fechaCreacion:-1,
        monedaId : -1,
        userId: -1

     })
  }


  public loadInformation() {

    const resultMoney$ = this.service.getHttp<MoneyModel[]>("Money/information-money");
    const resultUser$ = this.service.getHttp<userModel[]>("User/information-user");

    forkJoin({
      dataMoney: resultMoney$,
      dataUser: resultUser$
    }).
      subscribe(({ dataMoney, dataUser }) => {

        const infoMoney = dataMoney.data as unknown as MoneyModel[];
        const infoUser = dataUser.data as unknown as userModel[];

        console.log(infoUser);

        this.resultMoney = infoMoney!.map(s => { return { name: s.nombre, code: s.simbolo, id: s.id } });
        this.resultUser = infoUser!.map(s => { return { name: s.firstName.concat(" ").concat(s.lastName), code: "-1", id: s.id } });

        console.log(this.resultUser);


      })

  }

  public insertBranch():void{
    this.service.postHttp<number>("Branch/insert-information-branch", this.formBranch.value).
      pipe(
         tap((res)=> {
             if(res.data === 1){
                this.toastService.showSucess(res.message,3000).subscribe()
             }
         }),
         delay(1500)
      ).
      subscribe({
        next:(res)=>{
             this.modalRef.close({success:true});
        },
        error:(err: HttpErrorResponse)=>{
           console.error("error: ",err.error);
           this.toastService.showError(`Error: ${err.error.includes('fecha') ? err.error.split('.')[0] : "Error: no se creo correctamente la sucursal."}`, 3000).subscribe();
        }
      })
  }

   public updateBranch():void{
    this.service.putHttp<number>("Branch/update-information-branch", this.formBranch.value).
      pipe(
         tap((res)=> {
             if(res.data === 1){
                this.toastService.showSucess(res.message,3000).subscribe()
             }
         }),
         delay(1500)
      ).
      subscribe({
        next:(res)=>{
             this.modalRef.close({success:true});
        },
        error:(err: HttpErrorResponse)=>{
           console.error("error: ",err.error);
           this.toastService.showError(err.error.includes('FechaCreacion') ? 'La fecha de creación no puede ser menor que la fecha actual.' : "Error: no se creo correctamente la sucursal.", 3000).subscribe();
        }
      })
  }

   public onsubmit() {

    if (this.formBranch.valid) {

      const path = this.formBranch.get("id")?.value!=null ? "Branch/update-information-branch" : "Branch/insert-information-branch";

      if(path.includes('insert')){
          this.insertBranch();
          return;
      }

      this.updateBranch();
    } else {
      this.toastService.showError("Error: faltan campos por registrar", 20);
    }
  }

}
