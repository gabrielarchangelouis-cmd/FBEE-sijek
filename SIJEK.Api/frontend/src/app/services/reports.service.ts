import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { API_BASE_URL } from '../core/api.config';

@Injectable({ providedIn: 'root' })
export class ReportsService {
  constructor(private readonly http: HttpClient) {}

  downloadWorkbookComplete(from?: string, to?: string) {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);

    return this.http.get(`${API_BASE_URL}/reports/opef/workbook-konple`, {
      params,
      observe: 'response',
      responseType: 'blob'
    });
  }

  static downloadResponseToFile(response: HttpResponse<Blob>, fallbackName: string) {
    const blob = response.body;
    if (!blob) return;

    const contentDisposition = response.headers.get('content-disposition') ?? '';
    const fileNameMatch = /filename=\"?([^\";]+)\"?/i.exec(contentDisposition);
    const fileName = fileNameMatch?.[1] ?? fallbackName;

    const objectUrl = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = objectUrl;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(objectUrl);
  }
}

