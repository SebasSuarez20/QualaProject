import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { NgZorroTsModule } from '../../Shared/ng-zorro.ts/ng-zorro.ts.module';
import { userModel } from '../../model/userModel';
import { NzModalService } from 'ng-zorro-antd/modal';
import { HttpRequestService } from '../../services/http-request.service';
import { AlertService } from '../../services/alert/alert.service';
import { UsermodalComponent } from '../../components/form-modal/usermodal/usermodal/usermodal.component';
import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { delay, tap } from 'rxjs';


@Component({
  selector: 'app-user',
  templateUrl: './user.component.html',
  styleUrl: './user.component.css'
})
export class UserComponent implements OnInit {


   public dataUser:userModel[] =[];
     public displayData:userModel[] =[];
     public pageIndex = 1;
     public pageSize = 5;

    constructor(private fb: FormBuilder, private modal: NzModalService,private service:HttpRequestService,private toastService:AlertService) { }


  ngOnInit(): void {
    this.loadingInformation();
  }
  
  public loadingInformation(): void {
    this.dataUser = [];
    this.service.getHttp<userModel[]>("User/information-user").subscribe({
      next: (res) => {

        if (res.statusCode === HttpStatusCode.Ok) {
          this.dataUser = res.data ?? [];
          this.refreshDisplayData();
        }

      },
      error: (err: HttpErrorResponse) => {
        console.error("Error en la petición.", err);
        this.toastService.showError("error al obtener la información de usuarios,vuelve a intentarlo.", 2500);
      }
    })
  }

   public onPageChange(page: number): void {
    this.pageIndex = page;
    this.refreshDisplayData();
  }

   public refreshDisplayData(): void {
    const startIndex = (this.pageIndex - 1) * this.pageSize;
    const endIndex = this.pageIndex * this.pageSize;
    this.displayData = this.dataUser.slice(startIndex, endIndex);
  }

   public openModal(element:userModel | null,text:string): void {
  
      const modalRef = this.modal.create<UsermodalComponent>({
        nzTitle: text,
        nzContent: UsermodalComponent,
        nzData:element ?? null,
        nzFooter: null,
        nzWidth: 500
      });
  
      modalRef.afterClose.subscribe((result) => {
          if(result?.success){
              this.loadingInformation();
          }
      });
    }


    public deleteElement(id:number){
      
        this.toastService.showConfirmation("¿Deseas eliminar la sucursal?", "", 500).subscribe(
          {
            next: (res) => {
              if (res) {
            
                this.service.deleteHttp<number>(`User/delete-user?id=${id}`).
                  pipe(
                    tap(() => this.dataUser = []),
                    tap(() => this.displayData = [])
                  ).
                  subscribe({
                   next:(res)=>{
                      if(res.data === 1){
                         this.toastService.showSucess(res.message,2000).pipe(
                            delay(1000)
                         ).subscribe(()=>{
                           this.loadingInformation();
                         });
                      }
                   },
                   error:(err:HttpErrorResponse)=>{
                      console.error("Error al eliminar la sucursal.",err);
                      this.toastService.showError(err.error.includes('logueado') ? err.error : 'Error: al eliminar la sucursal.',2000).subscribe();
                   }
                })
    
                return;
              }
            },
            error: (err: HttpErrorResponse) => {
              console.error("error al eliminar la sucursal. ", err);
              this.toastService.showError("Error al eliminiar la sucursal.", 2500);
            }
          }
        )
      }
}
