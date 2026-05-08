import { OrderSummaryDto } from "./orderSummaryDto";

export interface OrderNavigationResponseDto {
    current: OrderSummaryDto;
    previousPO?: number | null;
    nextPO?: number | null;
    minPO: number;
    maxPO: number;
}