import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { ChatMessageDto, SessionUpdateDto, PresenceDto, SessionKind } from '@/types';

export type SignalREventHandlers = {
  onUserJoined: (presence: PresenceDto) => void;
  onUserLeft: (presence: PresenceDto) => void;
  onMessageReceived: (message: ChatMessageDto) => void;
  onSessionUpdate: (update: SessionUpdateDto) => void;
  onOnlineUsers: (users: PresenceDto[]) => void;
  onError: (error: string) => void;
  onConnectionStateChanged: (isConnected: boolean) => void;
};

class SignalRService {
  private connection: HubConnection | null = null;
  private eventHandlers: Partial<SignalREventHandlers> = {};
  private reconnectAttempts = 0;
  private maxReconnectAttempts = 5;

  constructor() {
    this.initializeConnection();
  }

  private initializeConnection(): void {
    this.connection = new HubConnectionBuilder()
      .withUrl('/studyroomhub', {
        withCredentials: true,
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (retryContext) => {
          if (retryContext.previousRetryCount < this.maxReconnectAttempts) {
            return Math.min(1000 * Math.pow(2, retryContext.previousRetryCount), 30000);
          }
          return null; // Stop reconnecting
        }
      })
      .configureLogging(LogLevel.Information)
      .build();

    this.setupEventListeners();
  }

  private setupEventListeners(): void {
    if (!this.connection) return;

    // Connection state events
    this.connection.onclose(() => {
      console.log('SignalR connection closed');
      this.eventHandlers.onConnectionStateChanged?.(false);
    });

    this.connection.onreconnecting(() => {
      console.log('SignalR reconnecting...');
      this.eventHandlers.onConnectionStateChanged?.(false);
    });

    this.connection.onreconnected(() => {
      console.log('SignalR reconnected');
      this.eventHandlers.onConnectionStateChanged?.(true);
      this.reconnectAttempts = 0;
    });

    // Hub events
    this.connection.on('UserJoined', (presence: PresenceDto) => {
      console.log('User joined:', presence);
      this.eventHandlers.onUserJoined?.(presence);
    });

    this.connection.on('UserLeft', (presence: PresenceDto) => {
      console.log('User left:', presence);
      this.eventHandlers.onUserLeft?.(presence);
    });

    this.connection.on('ReceiveMessage', (message: ChatMessageDto) => {
      console.log('Message received:', message);
      this.eventHandlers.onMessageReceived?.(message);
    });

    this.connection.on('SessionUpdate', (update: SessionUpdateDto) => {
      console.log('Session update:', update);
      this.eventHandlers.onSessionUpdate?.(update);
    });

    this.connection.on('OnlineUsers', (users: PresenceDto[]) => {
      console.log('Online users:', users);
      this.eventHandlers.onOnlineUsers?.(users);
    });

    this.connection.on('Error', (error: string) => {
      console.error('SignalR error:', error);
      this.eventHandlers.onError?.(error);
    });
  }

  async connect(): Promise<void> {
    if (!this.connection) {
      this.initializeConnection();
    }

    if (this.connection?.state === 'Disconnected') {
      try {
        await this.connection.start();
        console.log('SignalR connected');
        this.eventHandlers.onConnectionStateChanged?.(true);
      } catch (error) {
        console.error('SignalR connection failed:', error);
        this.eventHandlers.onConnectionStateChanged?.(false);
        throw error;
      }
    }
  }

  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      console.log('SignalR disconnected');
      this.eventHandlers.onConnectionStateChanged?.(false);
    }
  }

  // Room operations
  async joinRoom(roomId: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('JoinRoom', roomId);
    }
  }

  async leaveRoom(roomId: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('LeaveRoom', roomId);
    }
  }

  // Chat operations
  async sendMessage(roomId: string, message: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('SendMessage', roomId, message);
    }
  }

  // Session operations
  async startSession(roomId: string, sessionKind: SessionKind, durationMinutes: number): Promise<void> {
    if (this.connection?.state === 'Connected') {
      const kindString = sessionKind === SessionKind.Focus ? 'Focus' : 'Break';
      await this.connection.invoke('StartSession', roomId, kindString, durationMinutes);
    }
  }

  async pauseSession(roomId: string, sessionId: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('PauseSession', roomId, sessionId);
    }
  }

  async resumeSession(roomId: string, sessionId: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('ResumeSession', roomId, sessionId);
    }
  }

  async endSession(roomId: string, sessionId: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('EndSession', roomId, sessionId);
    }
  }

  // Presence operations
  async getOnlineUsers(roomId: string): Promise<void> {
    if (this.connection?.state === 'Connected') {
      await this.connection.invoke('GetOnlineUsers', roomId);
    }
  }

  // Event handler management
  setEventHandlers(handlers: Partial<SignalREventHandlers>): void {
    this.eventHandlers = { ...this.eventHandlers, ...handlers };
  }

  removeEventHandlers(): void {
    this.eventHandlers = {};
  }

  // Connection state
  get isConnected(): boolean {
    return this.connection?.state === 'Connected';
  }

  get connectionState(): string {
    return this.connection?.state || 'Disconnected';
  }
}

export const signalRService = new SignalRService();
