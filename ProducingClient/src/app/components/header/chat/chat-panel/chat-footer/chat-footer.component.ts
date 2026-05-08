import { Component, ViewChild, ElementRef, Input, OnInit } from '@angular/core';
import { NgIf } from '@angular/common';
import { ChatService } from 'src/services/chat/chat.service';
import { User } from 'src/models/global/user';
import { FilePreviewListComponent } from './file-preview-list/file-preview-list.component';

@Component({
  standalone: true,
  imports: [FilePreviewListComponent, NgIf],
  selector: 'app-chat-footer',
  templateUrl: './chat-footer.component.html',
  styleUrls: ['./chat-footer.component.css'],
})
export class ChatFooterComponent implements OnInit {
  @ViewChild('messageInput') messageInput: ElementRef | undefined;
  @Input() currentUser: User | null = null;
  @Input() selectedChatRoomId: string | undefined;

  selectedFiles: File[] = [];

  constructor(private chatService: ChatService) {}

  ngOnInit() {
    this.chatService.startConnection();
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files) {
      for (let i = 0; i < input.files.length; i++) {
        this.selectedFiles.push(input.files[i]);
      }
      // Reset input so same file can be re-selected
      input.value = '';
    }
  }

  removeFile(file: File) {
    const index = this.selectedFiles.indexOf(file);
    if (index > -1) {
      this.selectedFiles.splice(index, 1);
    }
  }

  isInputEmpty(): boolean {
    const text = (this.messageInput?.nativeElement as HTMLTextAreaElement)?.value ?? '';
    return text.trim() === '' && this.selectedFiles.length === 0;
  }

  onEnter(event: Event) {
    const kb = event as KeyboardEvent;
    if (!kb.shiftKey) {
      kb.preventDefault();
      this.submitMessage();
    }
  }

  autoResize(event: Event) {
    const el = event.target as HTMLTextAreaElement;
    el.style.height = 'auto';
    el.style.height = Math.min(el.scrollHeight, 96) + 'px';
  }

  async submitMessage() {
    if (!this.messageInput || !this.selectedChatRoomId || !this.currentUser) return;

    const inputEl = this.messageInput.nativeElement as HTMLTextAreaElement;
    const messageText = inputEl.value;

    if (messageText.trim() === '' && this.selectedFiles.length === 0) return;

    this.chatService.sendMessage(
      this.selectedChatRoomId,
      this.currentUser.userId,
      messageText,
      this.selectedFiles
    );

    this.selectedFiles = [];
    inputEl.value = '';
    inputEl.style.height = 'auto';
  }
}
