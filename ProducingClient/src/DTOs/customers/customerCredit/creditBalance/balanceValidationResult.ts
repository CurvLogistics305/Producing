export interface BalanceValidationResult {
    canAfford: boolean;
    currentBalance: number;
    requiredAmount: number;
    remainingBalance: number;
    message?: string;
}