export interface CreateRateRangeDto {
    min: number;
    max: number;
    rateRangeTypeIds: number[]; // Related RateRangeType IDs
}
