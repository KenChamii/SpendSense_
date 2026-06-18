export interface InsightsResponse {
  summary: string;
  netStatus: string;
  observations: string[];
  suggestions: string[];
  positives: string[];
  budgetAlerts: BudgetAlert[];
}

export interface BudgetAlert {
  categoryName: string;
  budgetAmount: number;
  spentAmount: number;
  overBy: number;
  severity: 'warning' | 'danger';
}