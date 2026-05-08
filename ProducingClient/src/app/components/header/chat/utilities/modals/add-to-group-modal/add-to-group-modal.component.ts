import { Component, OnInit } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { ChatService } from 'src/services/chat/chat.service';
import { ChatContainerComponent } from '../../../chat-container/chat-container.component';

@Component({
  standalone: true,
  imports: [FormsModule, NgFor, NgIf],
  selector: 'app-add-to-group-modal',
  templateUrl: './add-to-group-modal.component.html',
  styleUrls: ['./add-to-group-modal.component.css'],
})
export class AddToGroupModalComponent implements OnInit {
  users: GetUserDto[] = [];
  selectedUsers: { [key: string]: boolean } = {};
  avatarMap: Map<string, string> = new Map();

  constructor(
    private chatService: ChatService,
    private chatContainer: ChatContainerComponent
  ) {}

  ngOnInit() {
    const existingIds = new Set(
      this.chatContainer.selectedChatRoom?.chatRoomUsers?.map((cru) => cru.userId) ?? []
    );
    this.users = this.chatContainer.users.filter(
      (u) => u.userId !== this.chatContainer.currentUser?.userId && !existingIds.has(u.userId)
    );
    this.avatarMap = this.chatContainer.avatarMap;
  }

  getAvatar(user: GetUserDto): string {
    return this.avatarMap.get(user.userId) || '';
  }

  getInitials(user: GetUserDto): string {
    return `${user.firstName?.charAt(0) ?? ''}${user.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  get selectedCount(): number {
    return Object.values(this.selectedUsers).filter(Boolean).length;
  }

  addToGroup() {
    const selectedUserIds = Object.keys(this.selectedUsers).filter(
      (uid) => this.selectedUsers[uid]
    );
    if (!this.chatContainer.selectedChatRoomId || !selectedUserIds.length) return;

    const chatRoomId = this.chatContainer.selectedChatRoomId;
    this.chatService.addUsersToChatRoom(chatRoomId, selectedUserIds).subscribe(() => {
      this.chatContainer.loadChatRooms();
      this.chatContainer.loadMessages(chatRoomId);
      this.closeModal();
    });
  }

  closeModal() {
    this.chatContainer.closeAddToGroupModal();
  }
}
