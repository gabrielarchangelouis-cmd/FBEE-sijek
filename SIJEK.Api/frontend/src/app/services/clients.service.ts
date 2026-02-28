import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from '../core/api.config';

export interface ClientDto {
  id: number;
  fullName: string;
  clientCode: string;
  phone: string;
  address: string;
  cinNif: string;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class ClientsService {
  constructor(private readonly http: HttpClient) {}

  getAll() {
    return this.http.get<ClientDto[]>(`${API_BASE_URL}/clients`);
  }

  downloadReportExcel() {
    return this.http.get(`${API_BASE_URL}/reports/clients?format=xlsx`, {
      responseType: 'blob'
    });
  }

  downloadClientPdf(clientId: number) {
    return this.http.get(`${API_BASE_URL}/clients/${clientId}/pdf`, {
      responseType: 'blob'
    });
  }
}
