import { HttpErrorResponse, HttpStatusCode, HttpResponse } from '@angular/common/http';


export interface HttpResponseModel<T> {
    message: string,
    data: T | null,
    error: string,
    status : HttpErrorResponse["status"]
    statusCode: HttpStatusCode | undefined,
}