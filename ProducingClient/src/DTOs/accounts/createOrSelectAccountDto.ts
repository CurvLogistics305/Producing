import { CreateAccountDetailDto } from "./accountDetail/createAccountDetailDto";

export interface CreateOrSelectAccountDto {
    accountId?: number; // Present if selecting existing
    name?: string;
    type?: string;
    accountDetailId?: number;
    accountDetail?: CreateAccountDetailDto;
}
