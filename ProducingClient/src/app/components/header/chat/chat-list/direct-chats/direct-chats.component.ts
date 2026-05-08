import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NgClass, NgFor, NgIf } from '@angular/common';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { ChatRoom } from 'src/models/chat/chatRoom';
import { ChatService } from 'src/services/chat/chat.service';

@Component({
  standalone: true,
  imports: [NgFor, NgIf, NgClass],
  selector: 'app-direct-chats',
  templateUrl: './direct-chats.component.html',
  styleUrls: ['./direct-chats.component.css'],
})
export class DirectChatsComponent {
  @Input() users: GetUserDto[] = [];
  @Input() currentUser: User | null = null;
  @Input() avatarMap: Map<string, string> = new Map();
  @Input() selectedChatRoomId: string | undefined;
  @Input() chatRooms: ChatRoom[] = [];

  @Output() chatRoomSelected = new EventEmitter<string>();

  showDirectChats = true;

  constructor(private chatService: ChatService) {}

  get otherUsers(): GetUserDto[] {
    return this.users.filter((u) => u.userId !== this.currentUser?.userId);
  }

  toggleDirectChats() {
    this.showDirectChats = !this.showDirectChats;
  }

  getAvatar(user: GetUserDto): string {
    return this.avatarMap.get(user.userId) || '';
  }

  getInitials(user: GetUserDto): string {
    return `${user.firstName?.charAt(0) ?? ''}${user.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  getDirectRoomId(user: GetUserDto): string | undefined {
    const dm = this.chatRooms.find(
      (r) =>
        !r.isGroup &&
        r.chatRoomUsers?.some((cru) => cru.userId === user.userId) &&
        r.chatRoomUsers?.some((cru) => cru.userId === this.currentUser?.userId)
    );
    return dm?.chatRoomId;
  }

  selectUser(user: GetUserDto) {
    if (!this.currentUser) return;
    this.chatService
      .createChatRoom('', [this.currentUser.userId, user.userId], false)
      .subscribe((chatRoom) => {
        this.chatRoomSelected.emit(chatRoom.chatRoomId);
        this.chatService.joinRoom(chatRoom.chatRoomId);
      });
  }
}
