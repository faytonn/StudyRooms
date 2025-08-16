// Backend DTO interfaces matching your C# DTOs

export enum SessionKind {
  Focus = 0,
  Break = 1
}

export enum RoomRole {
  Owner = 0,
  Member = 1
}

export interface RoomDto {
  id: string;
  name: string;
  isPrivate: boolean;
  ownerId: string;
  ownerDisplayName: string;
  bannerUrl?: string;
  focusMinutes: number;
  shortBreakMinutes: number;
  longBreakMinutes: number;
  cyclesBeforeLongBreak: number;
  createdAt: string;
  updatedAt?: string;
  currentMemberCount: number;
  hasActiveSession: boolean;
}

export interface CreateRoomDto {
  name: string;
  isPrivate: boolean;
  bannerUrl?: string;
  focusMinutes?: number;
  shortBreakMinutes?: number;
  longBreakMinutes?: number;
  cyclesBeforeLongBreak?: number;
}

export interface UpdateRoomDto {
  name?: string;
  isPrivate?: boolean;
  bannerUrl?: string;
  focusMinutes?: number;
  shortBreakMinutes?: number;
  longBreakMinutes?: number;
  cyclesBeforeLongBreak?: number;
}

export interface SessionDto {
  id: string;
  roomId: string;
  userId: string;
  kind: SessionKind;
  startedAt: string;
  endedAt?: string;
  plannedDurationMinutes: number;
}

export interface CreateSessionDto {
  roomId: string;
  kind: SessionKind;
  plannedDurationMinutes: number;
}

export interface MessageDto {
  id: string;
  roomId: string;
  senderId: string;
  senderName: string;
  content: string;
  sentAt: string;
}

export interface CreateMessageDto {
  roomId: string;
  content: string;
}

// SignalR DTOs
export interface ChatMessageDto {
  roomId: string;
  messageId: string;
  senderName: string;
  senderId: string;
  message: string;
  sentAt: string;
}

export interface SessionUpdateDto {
  roomId: string;
  sessionId: string;
  userId: string;
  userName: string;
  kind?: SessionKind;
  status: string;
  remainingSeconds?: number;
  plannedDurationMinutes?: number;
  updatedAt: string;
}

export interface PresenceDto {
  roomId: string;
  userId: string;
  userName: string;
  isOnline: boolean;
  updatedAt: string;
}

export interface RoomUpdateDto {
  roomId: string;
  updateType: string;
  data: any;
  updatedAt: string;
}

// Communication DTOs
export interface VideoCallRequest {
  roomId: string;
  participantIds: string[];
}

export interface UserTokenResponse {
  token: string;
  userId: string;
  expiresOn: string;
}

export interface JoinRoomRequest {
  roomId: string;
  displayName: string;
}

// Authentication DTOs
export interface LoginDto {
  email: string;
  password: string;
  rememberMe: boolean;
}

export interface RegisterDto {
  email: string;
  displayName: string;
  password: string;
  confirmPassword: string;
}

export interface UserDto {
  id: string;
  email: string;
  displayName: string;
  avatarUrl?: string;
  createdAt: string;
}

export interface AuthResponseDto {
  success: boolean;
  message: string;
  user?: UserDto;
  errors: string[];
}

// Frontend-specific types
export interface User {
  id: string;
  displayName: string;
  email?: string;
}

export interface TimerState {
  isRunning: boolean;
  isPaused: boolean;
  remainingSeconds: number;
  totalSeconds: number;
  currentKind: SessionKind;
}

export interface AppState {
  user?: User;
  currentRoom?: RoomDto;
  rooms: RoomDto[];
  isConnected: boolean;
  onlineUsers: PresenceDto[];
  messages: ChatMessageDto[];
  timer: TimerState;
}
