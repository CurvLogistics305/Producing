import { CreateAccountDetailDto } from "./accountDetail/createAccountDetailDto";

export interface CreateAccountDto {
    name: string;
    type: string;
    accountDetailId?: number;
    accountDetail?: CreateAccountDetailDto | null;
}