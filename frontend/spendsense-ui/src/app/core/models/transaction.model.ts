export interface Category {
  id: number;
  name: string;
  icon: string;
  color: string;
}

export interface Transaction {
  id: number;
  categoryId: number;
  categoryName: string;
  categoryIcon: string;
  categoryColor: string;
  amount: number;
  type: 'income' | 'expense';
  description: string | null;
  transactionDate: string;
  isRecurring: boolean;
}

export interface TransactionRequest {
  categoryId: number;
  amount: number;
  type: 'income' | 'expense';
  description?: string;
  transactionDate: string;
  isRecurring: boolean;
}