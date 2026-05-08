import { User } from '../user';
import { Group } from '../groups/Group';
import { Permission } from '../groups/Permission';

export interface UserGroup {
  userId: string;
  user: User;

  groupId: number;
  group: Group;

  permissionId: number;
  permission: Permission;
}
