export interface GetDeductionDto {
    deductionId: number;
    description: string;
    amount: number;
    date: Date;
    issueDate: Date;
}