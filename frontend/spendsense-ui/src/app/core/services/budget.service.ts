import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Budget, BudgetRequest } from '../models/budget.model';

@Injectable({ providedIn: 'root' })
export class BudgetService {
  private url = `${environment.apiUrl}/budgets`;
  constructor(private http: HttpClient) {}

  getAll(month: number, year: number) {
    return this.http.get<Budget[]>(this.url, { params: { month, year } });
  }
  set(payload: BudgetRequest) { return this.http.post<void>(this.url, payload); }
  delete(id: number) { return this.http.delete<void>(`${this.url}/${id}`); }
}