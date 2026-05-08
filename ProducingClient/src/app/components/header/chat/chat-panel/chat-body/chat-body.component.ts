import { CommonModule, NgClass, NgFor, NgIf } from '@angular/common';
import { AfterViewChecked, Component, ElementRef, Input, OnChanges, ViewChild } from '@angular/core';
import { FileAttachmentComponent } from 'src/app/components/shared/file-attachment/file-attachment.component';
import { Message } from 'src/models/chat/message';
import { ChatRoom } from 'src/models/chat/chatRoom';
import { User } from 'src/models/global/user';
import { GetUserDto } from 'src/DTOs/user/getUserDto';

export interface ProcessedMessage {
  message: Message;
  isSelf: boolean;
  showAvatar: boolean;
  showSenderName: boolean;
  showTimestamp: boolean;
  isFirstInGroup: boolean;
  isLastInGroup: boolean;
  dateSeparator?: string;
  senderAvatar: string;
  senderInitials: string;
  senderName: string;
}

@Component({
  standalone: true,
  imports: [NgClass, NgFor, NgIf, CommonModule, FileAttachmentComponent],
  selector: 'app-chat-body',
  templateUrl: './chat-body.component.html',
  styleUrls: ['./chat-body.component.css'],
})
export class ChatBodyComponent implements OnChanges, AfterViewChecked {
  @Input() messages: Message[] = [];
  @Input() currentUser: User | null = null;
  @Input() users: GetUserDto[] = [];
  @Input() selectedChatRoomId: string | undefined;
  @Input() selectedChatRoom: ChatRoom | undefined;
  @Input() avatarMap: Map<string, string> = new Map();

  @ViewChild('scrollAnchor') scrollAnchor: ElementRef | undefined;

  processed: ProcessedMessage[] = [];
  private shouldScroll = false;

  ngOnChanges() {
    this.buildProcessed();
    this.shouldScroll = true;
  }

  ngAfterViewChecked() {
    if (this.shouldScroll) {
      this.scrollToBottom();
      this.shouldScroll = false;
    }
  }

  private scrollToBottom() {
    this.scrollAnchor?.nativeElement.scrollIntoView({ behavior: 'smooth' });
  }

  private buildProcessed() {
    const msgs = [...this.messages].sort(
      (a, b) => new Date(a.timeStamp).getTime() - new Date(b.timeStamp).getTime()
    );

    this.processed = msgs.map((msg, i) => {
      const prev = msgs[i - 1];
      const next = msgs[i + 1];
      const isSelf = msg.senderId === this.currentUser?.userId;

      const sameGroupAsPrev = prev && prev.senderId === msg.senderId;
      const sameGroupAsNext = next && next.senderId === msg.senderId;

      const isFirstInGroup = !sameGroupAsPrev;
      const isLastInGroup = !sameGroupAsNext;

      const curDate = new Date(msg.timeStamp).toDateString();
      const prevDate = prev ? new Date(prev.timeStamp).toDateString() : null;
      const dateSeparator = curDate !== prevDate ? this.formatDateLabel(new Date(msg.timeStamp)) : undefined;

      const sender = this.getSender(msg.senderId);

      return {
        message: msg,
        isSelf,
        showAvatar: !isSelf && isLastInGroup,
        showSenderName: !isSelf && isFirstInGroup && (this.selectedChatRoom?.isGroup ?? false),
        showTimestamp: isLastInGroup,
        isFirstInGroup,
        isLastInGroup,
        dateSeparator,
        senderAvatar: this.avatarMap.get(msg.senderId) || '',
        senderInitials: sender ? `${sender.firstName?.charAt(0) ?? ''}${sender.lastName?.charAt(0) ?? ''}`.toUpperCase() : '?',
        senderName: sender ? `${sender.firstName} ${sender.lastName}` : '',
      };
    });
  }

  private getSender(senderId: string): { firstName?: string; lastName?: string } | undefined {
    if (this.currentUser?.userId === senderId) return this.currentUser ?? undefined;
    return this.users.find((u) => u.userId === senderId);
  }

  private formatDateLabel(date: Date): string {
    const today = new Date();
    const yesterday = new Date(today);
    yesterday.setDate(today.getDate() - 1);

    if (date.toDateString() === today.toDateString()) return 'Today';
    if (date.toDateString() === yesterday.toDateString()) return 'Yesterday';
    return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' });
  }
}
