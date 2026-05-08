import { GetCustomerGroupDto } from "../customers/customerGroup/getCustomerGroupDto";
import { GetUserGroupDto } from "./userGroup/getUserGroupDto";

export interface GetGroupDto {
    groupId: number;
    name: string;
    description: string;
    deleted: boolean;
    // userGroups: GetUserGroupDto[];
    // customerGroups: GetCustomerGroupDto[];
}