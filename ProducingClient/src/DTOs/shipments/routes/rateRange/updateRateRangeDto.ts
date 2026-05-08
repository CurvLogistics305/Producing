export interface UpdateRateRangeDto {
    min: number;
    max: number;
    rateRangeTypeIds: number[]; // Related RateRangeType IDs
}
