import { HttpClient, HttpEvent, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  constructor(private http: HttpClient) { }

  get<HttpResponseModel>(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<HttpResponseModel> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.get<HttpResponseModel>(url, options);
  }

  getText(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<string> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.get(url, { ...options, responseType: 'text' }) as Observable<string>;
  }

  getBlob(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<Blob> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.get(url, { ...options, responseType: 'blob' });
  }

  getById<HttpResponseModel>(path: string, id: number | string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<HttpResponseModel> {
    const url = `${environment.apiUrl}/api/${path}/${id}`;
    return this.http.get<HttpResponseModel>(url, options);
  }

  put<HttpResponseModel, RequestModel>(
    path: string,
    data: RequestModel,
    options?: { headers?: HttpHeaders, params?: HttpParams }
  ): Observable<HttpResponseModel> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.put<HttpResponseModel>(url, data, options);
  }

    //Dedicated for Spinner
    putWithProgress<T>(
    path: string,
    data: any,
    options?: { headers?: HttpHeaders; params?: HttpParams }
  ): Observable<HttpEvent<T>> {
    const url = `${environment.apiUrl}/api/${path}`;
  
    return this.http.put<T>(url, data, {
      ...options,
      reportProgress: true,
      observe: 'events'
    });
  }

  patch<HttpResponseModel, RequestModel>(
    path: string,
    data: RequestModel,
    options?: { headers?: HttpHeaders, params?: HttpParams }
  ): Observable<HttpResponseModel> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.patch<HttpResponseModel>(url, data, options);
  }

  post<HttpResponseModel, RequestModel>(
    path: string,
    data: RequestModel,
    options?: { headers?: HttpHeaders, params?: HttpParams }
  ): Observable<HttpResponseModel> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.post<HttpResponseModel>(url, data, options);
  }

  postBlob<RequestModel>(
    path: string,
    data: RequestModel,
    options?: { headers?: HttpHeaders, params?: HttpParams }
  ): Observable<Blob> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.post(url, data, {
      ...options,
      responseType: 'blob',
    });
  }

  postWithProgress<T>(
    path: string,
    data: any,
    options?: { headers?: HttpHeaders; params?: HttpParams }
  ): Observable<HttpEvent<T>> {
    const url = `${environment.apiUrl}/api/${path}`;

    return this.http.post<T>(url, data, {
      ...options,
      reportProgress: true,
      observe: 'events'
    });
  }

  delete<HttpResponseModel>(
    path: string,
    options?: { headers?: HttpHeaders, params?: HttpParams }
  ): Observable<HttpResponseModel> {
    const url = `${environment.apiUrl}/api/${path}`;
    return this.http.delete<HttpResponseModel>(url, options);
  }

  //Helper

  //V3
  convertToHttpParams(params: Record<string, any>): HttpParams {
    let httpParams = new HttpParams();

    Object.entries(params).forEach(([key, value]) => {
      if (value === null || value === undefined || value === '') return;

      // Support { startDate: { from, to } } style
      if (typeof value === 'object' && 'from' in value && 'to' in value) {
        const from = (value as any).from instanceof Date ? (value as any).from.toISOString() : (value as any).from;
        const to = (value as any).to instanceof Date ? (value as any).to.toISOString() : (value as any).to;
        if (from) httpParams = httpParams.set(`${key}From`, from);
        if (to) httpParams = httpParams.set(`${key}To`, to);
        return;
      }

      // Plain Date? send ISO
      if (value instanceof Date) {
        httpParams = httpParams.set(key, value.toISOString());
        return;
      }

      if (Array.isArray(value)) {
        value.forEach(v => (httpParams = httpParams.append(key, v.toString())));
        return;
      }

      httpParams = httpParams.set(key, value.toString());
    });

    return httpParams;
  }
}

// export class ApiService {
//   constructor(private http: HttpClient) { }

//   getById<HttpResponseModel>(path: string, id: number | string): Observable<HttpResponseModel> {
//     const url = `${environment.apiUrl}/api/${path}/${id}`;
//     return this.http.get<HttpResponseModel>(url);
//   }

//   get<HttpResponseModel>(path: string): Observable<HttpResponseModel> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.get<HttpResponseModel>(url);
//   }

//   // get<HttpResponseModel>(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<HttpResponseModel> {
//   //   const url = `${environment.apiUrl}/api/${path}`;
//   //   return this.http.get<HttpResponseModel>(url, options);
//   // }

//   getText(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<string> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.get(url, { ...options, responseType: 'text' }) as Observable<string>;
//   }

//   // get<HttpResponseModel>(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<HttpResponseModel> {
//   //   const url = `${environment.apiUrl}/api/${path}`;
//   //   return this.http.get<HttpResponseModel>(url, options);
//   // }

//   getBlob(path: string): Observable<Blob> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.get(url, { responseType: 'blob' });
//   }

//   // getByComplexId<HttpResponseModel>(path: string): Observable<HttpResponseModel> {
//   //   const url = `${environment.apiUrl}/api/${path}`;
//   //   return this.http.get<HttpResponseModel>(url);
//   // }

//   getByComplexId<HttpResponseModel>(path: string, options?: { headers?: HttpHeaders, params?: HttpParams }): Observable<HttpResponseModel> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.get<HttpResponseModel>(url, options);
//   }

//   put<HttpResponseModel, RequestModel>(path: string, data: RequestModel): Observable<HttpResponseModel> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.put<HttpResponseModel>(url, data);
//   }

//   post<HttpResponseModel, RequestModel>(path: string, data: RequestModel): Observable<HttpResponseModel> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.post<HttpResponseModel>(url, data);
//   }

//   delete<HttpResponseModel>(path: string): Observable<HttpResponseModel> {
//     const url = `${environment.apiUrl}/api/${path}`;
//     return this.http.delete<HttpResponseModel>(url);
//   }

//V1
// convertToHttpParams(params: Record<string, any>): HttpParams {
//   let httpParams = new HttpParams();
//   Object.entries(params).forEach(([key, value]) => {
//     if (value !== null && value !== undefined) {
//       httpParams = httpParams.set(key, value.toString());
//     }
//   });
//   return httpParams;
// }

//V2
//  convertToHttpParamsV2(params: Record<string, any>): HttpParams {
//    let httpParams = new HttpParams();
  
//    Object.entries(params).forEach(([key, value]) => {
//      if (value === null || value === undefined || value === '') return;
  
//      if (typeof value === 'object' && 'from' in value && 'to' in value) {
//        // Automatically flatten date-ranges (or any from-to filter)
//        if (value.from) httpParams = httpParams.set(`${key}From`, value.from);
//        if (value.to) httpParams = httpParams.set(`${key}To`, value.to);
//      } else {
//        httpParams = httpParams.set(key, value.toString());
//      }
//    });
  
//    return httpParams;
//  }
// }
