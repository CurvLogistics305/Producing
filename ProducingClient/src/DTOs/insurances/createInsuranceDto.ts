export interface CreateInsuranceDto {
    insuranceType: string;
    amount: number;
    expirationDate: Date;
    provider: string;
    producer: string;
    notes: string;
    policyNo: number;
    state: string;
    refCoverage: boolean;
    deleted: boolean;
}