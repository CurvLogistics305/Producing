import { GetAccountDetailDto } from 'src/DTOs/accounts/accountDetail/getAccountDetailDto';

export interface GetAccountDto {
    accountId: number;
    name: string;
    type: string;
    
    accountDetailId?: number;
    accountDetail?: GetAccountDetailDto | null;
}