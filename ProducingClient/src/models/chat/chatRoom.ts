import { User } from '../global/user';

export interface ChatRoomUser {
  id?: string;
  chatRoomId?: string;
  userId: string;
  user?: User;
}

export interface ChatRoom {
  chatRoomId: string;
  roomName: string;
  isGroup: boolean;
  createdAt: Date;
  userIds?: string[];
  chatRoomUsers?: ChatRoomUser[];
}
