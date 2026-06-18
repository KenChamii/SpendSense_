import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { SelectModule } from 'primeng/select';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { DatePickerModule } from 'primeng/datepicker';
import { CheckboxModule } from 'primeng/checkbox';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ConfirmationService } from 'primeng/api';
import { TransactionService } from '../../core/services/transaction.service';
import { ExportService } from '../../core/services/export.service';
import { Transaction, Category } from '../../core/models/transaction.model';

@Component({
  selector: 'app-transactions',
  standalone: true,
  providers: [ConfirmationService],
  imports: [CommonModule, ReactiveFormsModule, TableModule, ButtonModule,
    SelectModule, InputTextModule, InputNumberModule, DatePickerModule, CheckboxModule, ConfirmDialogModule],
  templateUrl: './transactions.component.html',
  styleUrls: ['./transactions.component.scss']
})
export class TransactionsComponent implements OnInit {
  transactions = signal<Transaction[]>([]);
  categories = signal<Category[]>([]);
  showDialog = signal(false);
  typeOptions = ['expense', 'income'];

  get dialogVisible() { return this.showDialog(); }
  set dialogVisible(v: boolean) { this.showDialog.set(v); }

  private fb = inject(FormBuilder);

  form = this.fb.group({
    categoryId: [null as number | null, Validators.required],
    type: ['expense', Validators.required],
    amount: [null as number | null, Validators.required],
    description: [''],
    transactionDate: [new Date(), Validators.required],
    isRecurring: [false]
  });

  constructor(
    private transactionService: TransactionService,
    private exportService: ExportService,
    private confirmation: ConfirmationService
  ) {}

  ngOnInit() {
    this.load();
    this.transactionService.getCategories().subscribe(c => this.categories.set(c));
  }

  load() {
    this.transactionService.getAll().subscribe(data => this.transactions.set(data));
  }

  submit() {
    if (this.form.invalid) return;
    const raw = this.form.getRawValue();
    this.transactionService.create({
      categoryId: raw.categoryId!,
      type: raw.type as 'income' | 'expense',
      amount: raw.amount!,
      description: raw.description ?? undefined,
      transactionDate: (raw.transactionDate as Date).toISOString().slice(0, 10),
      isRecurring: raw.isRecurring!
    }).subscribe(() => {
      this.showDialog.set(false);
      this.form.reset({ type: 'expense', transactionDate: new Date(), isRecurring: false });
      this.load();
    });
  }

  confirmDelete(id: number) {
    this.confirmation.confirm({
      message: 'Delete this transaction?',
      accept: () => this.transactionService.delete(id).subscribe(() => this.load())
    });
  }

  exportCsv() {
    this.exportService.downloadCsv().subscribe(blob => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `transactions_${new Date().toISOString().slice(0, 10)}.csv`;
      a.click();
      URL.revokeObjectURL(url);
    });
  }

  formatCurrency(value: number) {
    return new Intl.NumberFormat('en-PH', { style: 'currency', currency: 'PHP' }).format(value);
  }
}