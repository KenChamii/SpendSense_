import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CardModule } from 'primeng/card';
import { ChartModule } from 'primeng/chart';
import { TransactionService } from '../../core/services/transaction.service';
import { Transaction } from '../../core/models/transaction.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, CardModule, ChartModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  transactions = signal<Transaction[]>([]);

  totalIncome = computed(() =>
    this.transactions().filter(t => t.type === 'income').reduce((sum, t) => sum + t.amount, 0));

  totalExpenses = computed(() =>
    this.transactions().filter(t => t.type === 'expense').reduce((sum, t) => sum + t.amount, 0));

  netBalance = computed(() => this.totalIncome() - this.totalExpenses());

  barChartData = computed(() => ({
    labels: ['This Month'],
    datasets: [
      { label: 'Income', backgroundColor: '#4CAF50', data: [this.totalIncome()] },
      { label: 'Expenses', backgroundColor: '#FF6384', data: [this.totalExpenses()] }
    ]
  }));

  categoryChartData = computed(() => {
    const byCategory = new Map<string, { total: number; color: string }>();
    for (const t of this.transactions().filter(x => x.type === 'expense')) {
      const existing = byCategory.get(t.categoryName) ?? { total: 0, color: t.categoryColor };
      existing.total += t.amount;
      byCategory.set(t.categoryName, existing);
    }
    return {
      labels: [...byCategory.keys()],
      datasets: [{
        data: [...byCategory.values()].map(v => v.total),
        backgroundColor: [...byCategory.values()].map(v => v.color)
      }]
    };
  });

  constructor(private transactionService: TransactionService) {}

  ngOnInit() {
    this.transactionService.getAll().subscribe(data => this.transactions.set(data));
  }

  formatCurrency(value: number) {
    return new Intl.NumberFormat('en-PH', { style: 'currency', currency: 'PHP' }).format(value);
  }
}