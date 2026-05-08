import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NgClass, NgFor, NgIf } from '@angular/common';
import { ChatRoom } from 'src/models/chat/chatRoom';

@Component({
  standalone: true,
  imports: [NgFor, NgIf, NgClass],
  selector: 'app-group-chats',
  templateUrl: './group-chats.component.html',
  styleUrls: ['./group-chats.component.css'],
})
export class GroupChatsComponent {
  @Input() chatRooms: ChatRoom[] = [];
  @Input() avatarMap: Map<string, string> = new Map();
  @Input() selectedChatRoomId: string | undefined;

  @Output() chatRoomSelected = new EventEmitter<string>();
  @Output() openCreateGroup = new EventEmitter<void>();

  showGroupChats = true;

  get groupRooms(): ChatRoom[] {
    return this.chatRooms.filter((r) => r.isGroup);
  }

  toggleGroupChats() {
    this.showGroupChats = !this.showGroupChats;
  }

  selectChatRoom(chatRoom: ChatRoom) {
    if (chatRoom.chatRoomId) {
      this.chatRoomSelected.emit(chatRoom.chatRoomId);
    }
  }

  getMemberCount(chatRoom: ChatRoom): number {
    return chatRoom.chatRoomUsers?.length ?? 0;
  }
}
