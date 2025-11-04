import { HttpClient, HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Params } from '@angular/router';
import { catchError, Observable, throwError } from 'rxjs';
import { HttpResponseModel } from '../interface/IResponse';
import { environment } from '../../environments/environment';


@Injectable({
  providedIn: 'root'
})
export class HttpRequestService {

  private URL_API:string = environment.apiUrl;

  constructor(private httpClient: HttpClient) { }

  public getHttp<T>(url: string, params?: Params): Observable<HttpResponseModel<T>> {

    return this.httpClient.get<HttpResponseModel<T>>(`${this.URL_API}${url}`).pipe(

      catchError((err: HttpErrorResponse) => {
        return throwError(() => err);
      })
    )
  }

  

   public postHttp<T>(url: string, body: T): Observable<HttpResponseModel<T>> {

    return this.httpClient.post<HttpResponseModel<T>>(`${this.URL_API}${url}`,body,{
       responseType:'json'
    }).pipe(

      catchError((err: HttpErrorResponse) => {
        return throwError(() => err);
      })
    )
  }

    public HttpFormData<T>(url: string, body: FormData): Observable<HttpResponseModel<T>> {

    return this.httpClient.post<HttpResponseModel<T>>(`${this.URL_API}${url}`,body,{
       responseType:'json'
    }).pipe(

      catchError((err: HttpErrorResponse) => {
        return throwError(() => err);
      })
    )
  }

  public putHttp<T>(url: string, body: T): Observable<HttpResponseModel<T>> {

    return this.httpClient.put<HttpResponseModel<T>>(`${this.URL_API}${url}`, body).pipe(
      catchError((err: HttpErrorResponse) => {
        return throwError(() => err);
      })
    )
  }

  public deleteHttp<T>(url: string): Observable<HttpResponseModel<T>> {

    return this.httpClient.delete<HttpResponseModel<T>>(`${this.URL_API}${url}`).pipe(
      catchError((err: HttpErrorResponse) => {
        return throwError(() => err);
      })
    )
  }



}
