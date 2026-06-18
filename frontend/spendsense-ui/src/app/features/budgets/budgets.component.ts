import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { SelectModule } from 'primeng/select';
import { InputNumberModule } from 'primeng/inputnumber';
import { ProgressBarModule } from 'primeng/progressbar';
import { BudgetService } from '../../core/services/budget.service';
import { TransactionService } from '../../core/services/transaction.service';
import { Budget } from '../../core/models/budget.model';
import { Category } from '../../core/models/transaction.model';

@Component({
  selector: 'app-budgets',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CardModule, ButtonModule, DialogModule,
    SelectModule, InputNumberModule, ProgressBarModule],
  templateUrl: './budgets.component.html',
  styleUrls: ['./budgets.component.scss']
})
export class BudgetsComponent implements OnInit {
  budgets = signal<Budget[]>([]);
  categories = signal<Category[]>([]);
  showDialog = signal(false);
  now = new Date();
  monthName = this.now.toLocaleString('default', { month: 'long', year: 'numeric' });

  get dialogVisible() { return this.showDialog(); }
  set dialogVisible(v: boolean) { this.showDialog.set(v); }

  private fb = inject(FormBuilder);

  form = this.fb.group({
    categoryId: [null as number | null, Validators.required],
    amount: [null as number | null, Validators.required]
  });

  constructor(
    private budgetService: BudgetService,
    private transactionService: TransactionService
  ) {}

  ngOnInit() {
    this.load();
    this.transactionService.getCategories().subscribe(c => this.categories.set(c));
  }

  load() {
    this.budgetService.getAll(this.now.getMonth() + 1, this.now.getFullYear())
      .subscribe(data => this.budgets.set(data));
  }

  percentOf(b: Budget) {
    return b.amount > 0 ? Math.min(100, (b.spent / b.amount) * 100) : 0;
  }

  submit() {
    if (this.form.invalid) return;
    const raw = this.form.getRawValue();
    this.budgetService.set({
      categoryId: raw.categoryId!,
      amount: raw.amount!,
      month: this.now.getMonth() + 1,
      year: this.now.getFullYear()
    }).subscribe(() => {
      this.showDialog.set(false);
      this.form.reset();
      this.load();
    });
  }

  formatCurrency(value: number) {
    return new Intl.NumberFormat('en-PH', { style: 'currency', currency: 'PHP' }).format(value);
  }
}