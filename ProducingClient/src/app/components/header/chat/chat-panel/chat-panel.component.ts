import { Component, Input } from '@angular/core';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { ChatRoom } from 'src/models/chat/chatRoom';
import { Message } from 'src/models/chat/message';
import { ChatHeaderComponent } from './chat-header/chat-header.component';
import { ChatBodyComponent } from './chat-body/chat-body.component';
import { ChatFooterComponent } from './chat-footer/chat-footer.component';
import { ChatContainerComponent } from '../chat-container/chat-container.component';

@Component({
  standalone: true,
  imports: [ChatHeaderComponent, ChatBodyComponent, ChatFooterComponent],
  selector: 'app-chat-panel',
  templateUrl: './chat-panel.component.html',
  styleUrls: ['./chat-panel.component.css'],
})
export class ChatPanelComponent {
  @Input() currentUser: User | null = null;
  @Input() messages: Message[] = [];
  @Input() selectedChatRoomId: string | undefined;
  @Input() selectedChatRoom: ChatRoom | undefined;
  @Input() users: GetUserDto[] = [];
  @Input() avatarMap: Map<string, string> = new Map();

  constructor(private chatContainer: ChatContainerComponent) {}

  closePanel() {
    this.chatContainer.selectedChatRoomId = undefined;
    this.chatContainer.selectedChatRoom = undefined;
  }
}
