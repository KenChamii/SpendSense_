import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ExportService {
  constructor(private http: HttpClient) {}

  downloadCsv() {
    return this.http.get(`${environment.apiUrl}/export/transactions/csv`, { responseType: 'blob' });
  }
}