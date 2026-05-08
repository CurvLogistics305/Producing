import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';
import { ApiService } from '../global/api.service';
import { environment } from 'src/environments/environment';
import { Message } from 'src/models/chat/message';


@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private hubConnection: signalR.HubConnection | undefined;
  private messagesSubject = new BehaviorSubject<Message[]>([]);
  messages$ = this.messagesSubject.asObservable();

  constructor(private apiService: ApiService
  ) { }

  startConnection() {
    if (this.hubConnection) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/chat`)
      .withAutomaticReconnect([0, 2000, 10000, 30000]) // Automatically reconnect after 0s, 2s, 10s, 30s
      .build();

    this.hubConnection
      .start()
      .then(() => console.log('Connection started'))
      .catch(err => console.log('Error while starting connection: ' + err));

    this.hubConnection.on('ReceiveMessage', (messageId, senderId, messageText, timeStamp, chatRoomId, attachments) => {
      const newMessage: Message = {
        messageId: messageId,
        senderId: senderId,
        messageText: messageText,
        timeStamp: new Date(timeStamp),
        chatRoomId: chatRoomId,
        attachments: attachments ?? []
      };
      this.addMessage(newMessage);
    });

    this.hubConnection.onreconnecting(error => {
      console.warn('SignalR connection lost due to error. Reconnecting...', error);
    });

    this.hubConnection.onreconnected(connectionId => {
      console.log('SignalR reconnected. Connection ID:', connectionId);
    });

    this.hubConnection.onclose(error => {
      console.error('SignalR connection closed due to error.', error);
      this.reconnect();
    });
  }

  private reconnect() {
    setTimeout(() => {
      this.hubConnection?.start()
        .then(() => console.log('Reconnection successful'))
        .catch(err => {
          console.log('Reconnection failed: ' + err);
          this.reconnect();
        });
    }, 5000);
  }

  private addMessage(newMessage: Message) {
    const messages = [...this.messagesSubject.value, newMessage];
    messages.sort((a, b) => new Date(a.timeStamp).getTime() - new Date(b.timeStamp).getTime());
    this.messagesSubject.next(messages);
  }

  mergeMessages(newMessages: Message[]) {
    const existingMessages = this.messagesSubject.value;
    const mergedMessages = existingMessages.concat(newMessages);
    const uniqueMessages = mergedMessages.filter((msg, index, self) =>
      index === self.findIndex((m) => m.messageId === msg.messageId)
    );
    uniqueMessages.sort((a, b) => new Date(a.timeStamp).getTime() - new Date(b.timeStamp).getTime());
    this.messagesSubject.next(uniqueMessages);
  }

  joinRoom(chatRoomId: string) {
    this.hubConnection?.invoke('JoinRoom', chatRoomId)
      .then(() => console.log(`Joined room ${chatRoomId}`))
      .catch(err => console.error('Error joining room: ' + err));
  }

  leaveRoom(chatRoomId: string) {
    this.hubConnection?.invoke('LeaveRoom', chatRoomId)
      .then(() => console.log(`Left room ${chatRoomId}`))
      .catch(err => console.error('Error leaving room: ' + err));
  }

  private isMessageSending = false;

  sendMessage(chatRoomId: string, userId: string, message: string, attachments: File[] = []) {
    if (this.isMessageSending) {
      console.warn('Message already being sent. Ignoring duplicate call.');
      return;
    }

    this.isMessageSending = true;

    if (attachments.length > 0) {
      Promise.all(attachments.map(file => this.convertToBase64(file).then(base64 => ({
        name: file.name,
        size: file.size,
        type: file.type,
        lastModified: file.lastModified,
        base64: base64
      }))))
        .then(files => {
          this.hubConnection?.invoke('SendMessage', chatRoomId, userId, message, files)
            .then(() => console.log('Message sent successfully'))
            .catch(err => console.error('Error sending message: ', err))
            .finally(() => (this.isMessageSending = false));
        })
        .catch(err => {
          console.error('Error converting files: ', err);
          this.isMessageSending = false;
        });
    } else {
      this.hubConnection?.invoke('SendMessage', chatRoomId, userId, message, [])
        .then(() => console.log('Message sent successfully'))
        .catch(err => console.error('Error sending message: ', err))
        .finally(() => (this.isMessageSending = false));
    }
  }

  sendMessageV1(chatRoomId: string, userId: string, message: string, attachments: File[] = []) {
    console.log(`Invoking SendMessage with chatRoomId: ${chatRoomId}, userId: ${userId}, message: ${message}`);

    if (attachments.length > 0) {
      // Upload each file and collect the metadata
      Promise.all(attachments.map(file => this.convertToBase64(file).then(base64 => ({
        name: file.name,
        size: file.size,
        type: file.type,
        lastModified: file.lastModified,
        base64: base64
      }))))
        .then(files => {
          // Send the message with file metadata
          this.hubConnection?.invoke('SendMessage', chatRoomId, userId, message, files)
            .then(() => console.log('Message sent successfully'))
            .catch(err => console.error('Error sending message: ' + err));
        })
        .catch(err => console.error('Error converting files: ' + err));
    } else {
      // Send the message without attachments
      this.hubConnection?.invoke('SendMessage', chatRoomId, userId, message, [])
        .then(() => console.log('Message sent successfully'))
        .catch(err => console.error('Error sending message: ' + err));
    }
  }

  private convertToBase64(file: File): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(file);
      reader.onload = () => resolve(reader.result as string);
      reader.onerror = error => reject(error);
    });
  }

  getChatRoomMessages(chatRoomId: string): Observable<Message[]> {
    return this.apiService.get<Message[]>(`chat/rooms/${chatRoomId}/messages`);
  }

  createChatRoom(roomName: string, userIds: string[], isGroup: boolean) {
    const chatRoom = { roomName, userIds, isGroup };
    return this.apiService.post<any, any>('chat/rooms', chatRoom);
  }

  addUsersToChatRoom(chatRoomId: string, userIds: string[]) {
    return this.apiService.post<any, any>(`chat/rooms/${chatRoomId}/add-users`, { userIds });
  }

  getAllChatRooms(userId: string) {
    return this.apiService.get<any>(`chat/rooms?userId=${userId}`);
  }

  createGroupChat(userIds: string[]) {
    const chatRoom = { userIds, isGroup: true };
    return this.apiService.post<any, any>('chat/rooms/group', chatRoom);
  }
}