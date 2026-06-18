import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';
import { InsightsService } from '../../core/services/insights.service';
import { InsightsResponse } from '../../core/models/insights.model';

@Component({
  selector: 'app-insights',
  standalone: true,
  imports: [CommonModule, ButtonModule, CardModule, TagModule],
  templateUrl: './insights.component.html',
  styleUrls: ['./insights.component.scss']
})
export class InsightsComponent {
  loading = signal(false);
  result  = signal<InsightsResponse | null>(null);

  constructor(private insightsService: InsightsService) {}

  analyze() {
    const now = new Date();
    this.loading.set(true);
    this.insightsService.analyze(now.getMonth() + 1, now.getFullYear()).subscribe({
      next: res => { this.result.set(res); this.loading.set(false); },
      error: ()  => this.loading.set(false)
    });
  }

  formatCurrency(value: number) {
    return new Intl.NumberFormat('en-PH', { style: 'currency', currency: 'PHP' }).format(value);
  }
}