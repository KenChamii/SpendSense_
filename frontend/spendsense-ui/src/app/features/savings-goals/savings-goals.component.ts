import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { DatePickerModule } from 'primeng/datepicker';
import { ProgressBarModule } from 'primeng/progressbar';
import { TagModule } from 'primeng/tag';
import { SavingsGoalService } from '../../core/services/savings-goal.service';
import { SavingsGoal } from '../../core/models/savings-goal.model';

@Component({
  selector: 'app-savings-goals',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CardModule, ButtonModule, DialogModule,
    InputTextModule, InputNumberModule, DatePickerModule, ProgressBarModule, TagModule],
  templateUrl: './savings-goals.component.html',
  styleUrls: ['./savings-goals.component.scss']
})
export class SavingsGoalsComponent implements OnInit {
  goals = signal<SavingsGoal[]>([]);
  showGoalDialog = signal(false);
  showFundsDialog = signal(false);
  activeGoalId: number | null = null;

  get goalDialogVisible() { return this.showGoalDialog(); }
  set goalDialogVisible(v: boolean) { this.showGoalDialog.set(v); }
  get fundsDialogVisible() { return this.showFundsDialog(); }
  set fundsDialogVisible(v: boolean) { this.showFundsDialog.set(v); }

  private fb = inject(FormBuilder);

  goalForm = this.fb.group({
    name: ['', Validators.required],
    targetAmount: [null as number | null, Validators.required],
    deadline: [null as Date | null]
  });

  fundsForm = this.fb.group({
    amount: [null as number | null, Validators.required]
  });

  constructor(private goalService: SavingsGoalService) {}

  ngOnInit() { this.load(); }

  load() {
    this.goalService.getAll().subscribe(data => this.goals.set(data));
  }

  submitGoal() {
    if (this.goalForm.invalid) return;
    const raw = this.goalForm.getRawValue();
    this.goalService.create({
      name: raw.name!,
      targetAmount: raw.targetAmount!,
      deadline: raw.deadline ? (raw.deadline as Date).toISOString().slice(0, 10) : undefined
    }).subscribe(() => {
      this.showGoalDialog.set(false);
      this.goalForm.reset();
      this.load();
    });
  }

  openAddFunds(goalId: number) {
    this.activeGoalId = goalId;
    this.fundsForm.reset();
    this.showFundsDialog.set(true);
  }

  submitFunds() {
    if (this.fundsForm.invalid || this.activeGoalId === null) return;
    this.goalService.addFunds(this.activeGoalId, this.fundsForm.getRawValue().amount!).subscribe(() => {
      this.showFundsDialog.set(false);
      this.load();
    });
  }

  formatCurrency(value: number) {
    return new Intl.NumberFormat('en-PH', { style: 'currency', currency: 'PHP' }).format(value);
  }
}