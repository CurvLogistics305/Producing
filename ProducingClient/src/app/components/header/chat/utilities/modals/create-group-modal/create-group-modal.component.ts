import { Component, OnInit } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { ChatService } from 'src/services/chat/chat.service';
import { ChatContainerComponent } from '../../../chat-container/chat-container.component';

@Component({
  standalone: true,
  imports: [FormsModule, NgFor, NgIf],
  selector: 'app-create-group-modal',
  templateUrl: './create-group-modal.component.html',
  styleUrls: ['./create-group-modal.component.css'],
})
export class CreateGroupModalComponent implements OnInit {
  users: GetUserDto[] = [];
  selectedUsers: { [key: string]: boolean } = {};
  avatarMap: Map<string, string> = new Map();
  groupName = '';

  constructor(
    private chatService: ChatService,
    private chatContainer: ChatContainerComponent
  ) {}

  ngOnInit() {
    this.users = this.chatContainer.users.filter(
      (u) => u.userId !== this.chatContainer.currentUser?.userId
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

  createGroupChat() {
    const selectedUserIds = Object.keys(this.selectedUsers).filter(
      (uid) => this.selectedUsers[uid]
    );
    if (!this.chatContainer.currentUser || !selectedUserIds.length) return;

    selectedUserIds.push(this.chatContainer.currentUser.userId);
    const roomName = this.groupName.trim() || `Group (${selectedUserIds.length})`;

    this.chatService.createChatRoom(roomName, selectedUserIds, true).subscribe((chatRoom) => {
      this.chatContainer.onChatRoomSelected(chatRoom.chatRoomId);
      this.chatContainer.loadChatRooms();
      this.closeModal();
    });
  }

  closeModal() {
    this.chatContainer.closeCreateGroupModal();
  }
}
