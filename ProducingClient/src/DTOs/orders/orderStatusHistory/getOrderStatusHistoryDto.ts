import { GetOrderStatusDto } from "../orderStatus/getOrderStatusDto";
import { BaseEntityDto } from './../../../models/baseDTO/baseEntityDto';

export interface GetOrderStatusHistoryDto extends BaseEntityDto {
    orderStatusHistoryId: number;
    orderId: number;
    orderStatusId: number;
    orderStatus: GetOrderStatusDto;

    comment?: string;
}