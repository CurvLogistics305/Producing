import { GetUserDto } from "src/DTOs/user/getUserDto";

export interface GetOrderShareDto {
    id: number;

    orderId: number;

    userId: string;
    user?: GetUserDto | null;
}