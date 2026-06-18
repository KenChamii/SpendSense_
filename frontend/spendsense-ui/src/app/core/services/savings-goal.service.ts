import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { SavingsGoal, SavingsGoalRequest } from '../models/savings-goal.model';

@Injectable({ providedIn: 'root' })
export class SavingsGoalService {
  private url = `${environment.apiUrl}/savings-goals`;
  constructor(private http: HttpClient) {}

  getAll() { return this.http.get<SavingsGoal[]>(this.url); }
  create(payload: SavingsGoalRequest) { return this.http.post<{ id: number }>(this.url, payload); }
  addFunds(id: number, amount: number) { return this.http.patch<void>(`${this.url}/${id}/add-funds`, { amount }); }
  delete(id: number) { return this.http.delete<void>(`${this.url}/${id}`); }
}