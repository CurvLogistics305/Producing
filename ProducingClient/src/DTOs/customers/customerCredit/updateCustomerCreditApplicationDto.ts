import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { CreateCustomerCreditApplicationDto } from "./createCustomerCreditApplicationDto";

export interface UpdateCustomerCreditApplicationDto
    extends CreateCustomerCreditApplicationDto, BaseEntityDto {
    customerCreditApplicationId: number;
    customerCreditStatusId?: number;
}