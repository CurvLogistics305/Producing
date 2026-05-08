import { GetCustomerDto } from "../../getCustomerDto";

export interface GetCustomerBalanceDto {
    customerId: number;
    customer?: GetCustomerDto;

    balance: number;
    hasCredit: boolean;
}