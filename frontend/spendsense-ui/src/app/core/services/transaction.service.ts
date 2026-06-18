import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Transaction, TransactionRequest, Category } from '../models/transaction.model';
import { Observable, shareReplay } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class TransactionService {
  private url = `${environment.apiUrl}/transactions`;
  private transactions$: Observable<Transaction[]> | null = null;
  private categories$: Observable<Category[]> | null = null;

  constructor(private http: HttpClient) {}

  getAll() {
    if (!this.transactions$) {
      this.transactions$ = this.http.get<Transaction[]>(this.url).pipe(
        shareReplay({ bufferSize: 1, refCount: true })
      );
    }
    return this.transactions$;
  }

  create(payload: TransactionRequest) {
    this.transactions$ = null;
    return this.http.post<{ id: number }>(this.url, payload);
  }

  delete(id: number) {
    this.transactions$ = null;
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  getCategories() {
    if (!this.categories$) {
      this.categories$ = this.http.get<Category[]>(`${environment.apiUrl}/categories`).pipe(
        shareReplay({ bufferSize: 1, refCount: true })
      );
    }
    return this.categories$;
  }
}
