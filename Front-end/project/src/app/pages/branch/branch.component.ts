import { Component, OnInit } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { NzModalService } from 'ng-zorro-antd/modal';
import { BranchmodalComponent } from '../../components/form-modal/branchmodal/branchmodal.component';
import { HttpRequestService } from '../../services/http-request.service';
import { BranchModel } from '../../model/BranchModel';
import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { AlertService } from '../../services/alert/alert.service';
import { delay, tap } from 'rxjs';

@Component({
  selector: 'app-branch',
  templateUrl: './branch.component.html',
  styleUrl: './branch.component.css'
})
export class BranchComponent implements OnInit {

  public dataBranch:BranchModel[] =[];
  public displayData:BranchModel[] =[];
  public pageIndex = 1;
  public pageSize = 5;

   
  constructor(private fb: FormBuilder, private modal: NzModalService,private service:HttpRequestService,private toastService:AlertService) { }


  ngOnInit(): void {
    this.LoadingInformation();
  }

  openModal(element:BranchModel | null,text:string): void {

    const modalRef = this.modal.create<BranchmodalComponent>({
      nzTitle: text,
      nzContent: BranchmodalComponent,
      nzData:element ?? null,
      nzFooter: null,
      nzWidth: 500
    });

    modalRef.afterClose.subscribe((result) => {
        if(result?.success){
           this.LoadingInformation();
        }
    });
  }

  public sortByAge(): void {
    // this.listOfData = [...this.listOfData.sort((a, b) => a.age - b.age)];

  }

 
   public onPageChange(page: number): void {
    this.pageIndex = page;
    this.refreshDisplayData();
  }

  
 public refreshDisplayData(): void {
    const startIndex = (this.pageIndex - 1) * this.pageSize;
    const endIndex = this.pageIndex * this.pageSize;
    this.displayData = this.dataBranch.slice(startIndex, endIndex);
  }


  public LoadingInformation(): void {

    this.service.getHttp<BranchModel[]>("Branch/information-loading-Branch").subscribe({
      next: (res) => {

        console.log(res);
        

        if (res.statusCode === HttpStatusCode.Ok) {
             this.dataBranch = res.data ?? [];
             this.refreshDisplayData();
        }

      },
      error: (err) => {
        console.error("Error en la petición: ", err);
      }
    })
  }

  public deleteElement(id:number){
  
    this.toastService.showConfirmation("¿Deseas eliminar la sucursal?", "", 500).subscribe(
      {
        next: (res) => {
          if (res) {
        
             this.service.deleteHttp<number>(`Branch/delete-information-branch?id=${id}`).
            pipe(
               tap(()=> this.dataBranch = []),
               tap(()=>this.displayData = [])
            ).subscribe({
               next:(res)=>{
                  if(res.data === 1){
                     this.toastService.showSucess(res.message,2000).pipe(
                        delay(1000)
                     ).subscribe(()=>{
                       this.LoadingInformation();
                     });
                  }
               },
               error:(err:HttpErrorResponse)=>{
                  console.error("Error al eliminar la sucursal.",err);
                  this.toastService.showError(err?.error.includes('logueado') ? err.error : 'Error al eliminar la sucursal.',2500).subscribe();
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
