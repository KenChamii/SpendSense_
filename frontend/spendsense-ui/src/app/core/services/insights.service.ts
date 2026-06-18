import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { InsightsResponse } from '../models/insights.model';

@Injectable({ providedIn: 'root' })
export class InsightsService {
  private url = `${environment.apiUrl}/insights/analyze`;
  constructor(private http: HttpClient) {}

  analyze(month: number, year: number) {
    const params = new HttpParams().set('month', month).set('year', year);
    return this.http.get<InsightsResponse>(this.url, { params });
  }
}