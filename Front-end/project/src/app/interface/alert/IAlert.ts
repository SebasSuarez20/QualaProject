import { Observable } from "rxjs";

export interface IAlert{
    
  showSucess(text: string, timer: number): Observable<void>;
  showError(text: string, timer: number): Observable<void>;
  showWarning(text: string, timer: number): Observable<void>;
  showConfirmation(title:string, text: string, timer: number): Observable<boolean>;
  showInfo( text: string, timer: number): Observable<void>;
    
}