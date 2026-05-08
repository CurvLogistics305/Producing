import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NgIf } from '@angular/common';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { ChatRoom } from 'src/models/chat/chatRoom';

@Component({
  standalone: true,
  imports: [NgIf],
  selector: 'app-chat-header',
  templateUrl: './chat-header.component.html',
  styleUrls: ['./chat-header.component.css'],
})
export class ChatHeaderComponent {
  @Input() currentUser: User | null = null;
  @Input() selectedChatRoom: ChatRoom | undefined;
  @Input() users: GetUserDto[] = [];
  @Input() avatarMap: Map<string, string> = new Map();

  @Output() closePanel = new EventEmitter<void>();

  get recipient(): GetUserDto | undefined {
    if (!this.selectedChatRoom || this.selectedChatRoom.isGroup) return undefined;
    const otherMember = this.selectedChatRoom.chatRoomUsers?.find(
      (cru) => cru.userId !== this.currentUser?.userId
    );
    return this.users.find((u) => u.userId === otherMember?.userId);
  }

  get recipientAvatar(): string {
    const r = this.recipient;
    if (!r) return '';
    return this.avatarMap.get(r.userId) || '';
  }

  get recipientInitials(): string {
    const r = this.recipient;
    if (!r) return '';
    return `${r.firstName?.charAt(0) ?? ''}${r.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  get displayName(): string {
    if (!this.selectedChatRoom) return '';
    if (this.selectedChatRoom.isGroup) return this.selectedChatRoom.roomName;
    const r = this.recipient;
    return r ? `${r.firstName} ${r.lastName}` : this.selectedChatRoom.roomName;
  }

  get memberCount(): number {
    return this.selectedChatRoom?.chatRoomUsers?.length ?? 0;
  }
}
