import { Component, OnInit } from '@angular/core';
import { SharedModuleModule } from '../../Shared/SharedModule/shared-module/shared-module.module';
import { HttpRequestService } from '../../services/http-request.service';
import { dashboardinitial, dashboardMoneyInitial, dashInitialModel } from '../../model/DashboardInitialModel';
import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { NumberFormatPipe } from '../../pipes/pipes/number-format.pipe';
import { AlertService } from '../../services/alert/alert.service';

@Component({
  selector: 'app-dashboardinitial',
  standalone: true,
  imports: [SharedModuleModule,CommonModule,NumberFormatPipe],
  templateUrl: './dashboardinitial.component.html',
  styleUrl: './dashboardinitial.component.css'
})
export class DashboardinitialComponent implements OnInit {

  public countBranch: number = 0;
  public itemsMoney: dashboardMoneyInitial[] = [];
  public displayData:dashboardMoneyInitial[] =[];
  public trm: string = "0";
   public pageIndex = 1;
  public pageSize = 5;

  constructor(private service: HttpRequestService, private toastService: AlertService) { }


  ngOnInit(): void {
    this.GetAllInformation();
  }


  public GetAllInformation() {
     this.countBranch = 0;
     this.itemsMoney = [];
     this.trm = "0";
    this.service.getHttp<dashInitialModel>("DashboardInitial/get-dashboard-initial").subscribe({
      next: (res) => {
        this.countBranch = res?.data?.result[0][0].TotalBranch ?? 0;
        this.itemsMoney = res.data?.result[1] ?? [];
        this.trm = `${res.data?.TRM ?? "0"}`;
        this.refreshDisplayData();
      },
      error: (err: HttpErrorResponse) => {
        console.error("Error en la petición: ", err);
        this.toastService.showError("Error: no se pudo obtener la información.", 1500);
      }
    });
  }

  public onPageChange(page: number): void {
    this.pageIndex = page;
    this.refreshDisplayData();
  }

  public refreshDisplayData(): void {
    const startIndex = (this.pageIndex - 1) * this.pageSize;
    const endIndex = this.pageIndex * this.pageSize;
    this.displayData = this.itemsMoney.slice(startIndex, endIndex);
  }


  
  
}
