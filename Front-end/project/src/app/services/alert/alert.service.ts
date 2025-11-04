import { Injectable } from '@angular/core';
import { IAlert } from '../../interface/alert/IAlert';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { debounceTime, delay, Observable } from 'rxjs';


@Injectable({
  providedIn: 'root'
})
export class AlertService implements IAlert {

  constructor(
    private message: NzMessageService,
    private modal: NzModalService
  ) { }



  public showSucess(text: string, timer: number): Observable<void> {
    return new Observable<void>((sub) => {
      this.message.success(text, { nzDuration: timer });
      delay(timer);
      sub.next();
      sub.complete();
    })
  }

  public showError(text: string, timer: number): Observable<void> {
    return new Observable<void>((sub) => {
      this.message.error(text, { nzDuration: timer });
      sub.next();
      sub.complete();
    })
  }

  public showWarning(text: string, timer: number): Observable<void> {
    return new Observable<void>((sub) => {
      this.message.warning(text, { nzDuration: timer });
      sub.next();
      sub.complete();
    })
  }

  public showConfirmation(title: string, text: string, timer: number,textButtonConfirm:string = "Confirmar"): Observable<boolean> {
    return new Observable<boolean>((sub) => {
      this.modal.confirm({
        nzTitle: title,
        nzContent: text,
        nzOkText: textButtonConfirm,
        nzCancelText: 'Cancelar',
        nzOnOk: () => {
          sub.next(true);
          sub.complete();
        }
        ,
        nzOnCancel: () => {
          sub.next(false);
          sub.complete();
        },
      });
    })
  }

  public showInfo(text: string, timer: number): Observable<void> {
    return new Observable<void>((sub) => {
      this.message.info(text, { nzDuration: timer });
      sub.next();
      sub.complete();
    })
  }
}
