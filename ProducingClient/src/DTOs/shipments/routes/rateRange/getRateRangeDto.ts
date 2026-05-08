export interface GetRateRangeDto {
    rateRangeId: number;
    min: number;
    max: number;
    rateRangeTypeIds: number[]; // Injected RateRangeType DTO
}
