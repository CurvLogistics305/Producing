import { NgClass, NgIf } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { filter, Subscription } from 'rxjs';
import { Message } from 'src/models/chat/message';
import { ChatRoom } from 'src/models/chat/chatRoom';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { ChatService } from 'src/services/chat/chat.service';
import { UserService } from 'src/services/shared/user.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { ChatListComponent } from '../chat-list/chat-list.component';
import { ChatPanelComponent } from '../chat-panel/chat-panel.component';
import { CreateGroupModalComponent } from '../utilities/modals/create-group-modal/create-group-modal.component';
import { AddToGroupModalComponent } from '../utilities/modals/add-to-group-modal/add-to-group-modal.component';

@Component({
  standalone: true,
  imports: [
    NgClass,
    NgIf,
    ChatListComponent,
    ChatPanelComponent,
    CreateGroupModalComponent,
    AddToGroupModalComponent,
  ],
  selector: 'app-chat-container',
  templateUrl: './chat-container.component.html',
  styleUrls: ['./chat-container.component.css'],
})
export class ChatContainerComponent implements OnInit, OnDestroy {
  isVisible = false;
  newMessageNotification = false;
  isCreateGroupModalOpen = false;
  isAddToGroupModalOpen = false;

  selectedChatRoomId: string | undefined;
  selectedChatRoom: ChatRoom | undefined;

  messages: Message[] = [];
  messagesLoaded = false;
  chatRooms: ChatRoom[] = [];

  currentUser: User | null = null;
  users: GetUserDto[] = [];
  avatarMap: Map<string, string> = new Map();

  private subscriptions: Subscription = new Subscription();

  constructor(
    private userService: UserService,
    private chatService: ChatService,
    private fileService: FileService
  ) {}

  ngOnInit() {
    this.subscriptions.add(
      this.userService.currentUser$
        .pipe(filter((user) => user !== null))
        .subscribe((user) => {
          if (user) {
            this.currentUser = { ...user, avatarUrl: this.userService.getUserAvatar(user) };
            this.loadAllUsers();
            this.loadChatRooms();
          }
        })
    );

    this.chatService.startConnection();

    this.subscriptions.add(
      this.chatService.messages$.subscribe((newMessages: Message[]) => {
        if (this.selectedChatRoomId) {
          this.messages = newMessages.filter(
            (msg) => msg.chatRoomId === this.selectedChatRoomId
          );
        }
        if (!this.isVisible) {
          this.newMessageNotification = true;
        }
      })
    );
  }

  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }

  toggleChat() {
    this.isVisible = !this.isVisible;
    if (this.isVisible) {
      this.newMessageNotification = false;
    }
  }

  openCreateGroupModal() {
    this.isCreateGroupModalOpen = true;
  }

  closeCreateGroupModal() {
    this.isCreateGroupModalOpen = false;
  }

  openAddToGroupModal() {
    this.isAddToGroupModalOpen = true;
  }

  closeAddToGroupModal() {
    this.isAddToGroupModalOpen = false;
  }

  loadChatRooms() {
    if (!this.currentUser) return;
    this.chatService.getAllChatRooms(this.currentUser.userId).subscribe((rooms: ChatRoom[]) => {
      this.chatRooms = rooms;
    });
  }

  loadAllUsers() {
    this.userService.getAllUsers().subscribe((users) => {
      this.users = users;
      this.resolveAvatars(users);
    });
  }

  private resolveAvatars(users: GetUserDto[]) {
    users.forEach((user) => {
      this.fileService.getUserAvatarFile(user.userId).subscribe({
        next: (file) => {
          const url = file
            ? this.fileService.constructFileUrl(file.filePath)
            : this.userService.getUserAvatar(user);
          this.avatarMap = new Map(this.avatarMap).set(user.userId, url);
        },
        error: () => {
          this.avatarMap = new Map(this.avatarMap).set(
            user.userId,
            this.userService.getUserAvatar(user)
          );
        },
      });
    });
  }

  onChatRoomSelected(chatRoomId: string) {
    this.selectedChatRoomId = chatRoomId;
    this.selectedChatRoom = this.chatRooms.find((r) => r.chatRoomId === chatRoomId);
    this.chatService.joinRoom(chatRoomId);
    this.loadMessages(chatRoomId);
  }

  loadMessages(chatRoomId: string) {
    this.chatService
      .getChatRoomMessages(chatRoomId)
      .subscribe((messages: Message[]) => {
        this.chatService.mergeMessages(messages);
        this.messagesLoaded = true;
      });
  }
}
