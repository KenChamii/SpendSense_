export interface SavingsGoal {
  id: number;
  name: string;
  targetAmount: number;
  savedAmount: number;
  deadline: string | null;
  isCompleted: boolean;
  progressPercent: number;
}

export interface SavingsGoalRequest {
  name: string;
  targetAmount: number;
  deadline?: string;
}