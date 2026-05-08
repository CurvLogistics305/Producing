import { AppFile } from "../global/appFile";
import { User } from "../global/user";

export interface Message {
    messageId: string;
    chatRoomId: string;
    senderId: string;
    messageText: string;
    timeStamp: Date;
    attachments?: AppFile[];

    sender?: User;
}