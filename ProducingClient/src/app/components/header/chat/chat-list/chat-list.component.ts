import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ChatRoom } from 'src/models/chat/chatRoom';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { DirectChatsComponent } from './direct-chats/direct-chats.component';
import { GroupChatsComponent } from './group-chats/group-chats.component';

@Component({
  standalone: true,
  imports: [DirectChatsComponent, GroupChatsComponent],
  selector: 'app-chat-list',
  templateUrl: './chat-list.component.html',
  styleUrls: ['./chat-list.component.css'],
})
export class ChatListComponent {
  @Input() chatRooms: ChatRoom[] = [];
  @Input() currentUser: User | null = null;
  @Input() users: GetUserDto[] = [];
  @Input() avatarMap: Map<string, string> = new Map();
  @Input() selectedChatRoomId: string | undefined;

  @Output() chatRoomSelected = new EventEmitter<string>();
  @Output() openCreateGroup = new EventEmitter<void>();
}
