import { CreateCurrencyDto } from "../currency/createCurrencyDto";

export interface CreateValueDto {
    amount: number;
    currencyId?: number;

    currency?: CreateCurrencyDto;
}