import { UserGroup } from './UserGroup';
import { CustomerGroup } from '../../customer/CustomerGroup';

export interface Group {
  groupId: number;
  name: string;
  description: string;
  deleted: boolean;

  userGroups?: UserGroup[];
  customerGroups?: CustomerGroup[];
}
