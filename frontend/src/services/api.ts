import { RoomDto, CreateRoomDto, UpdateRoomDto, SessionDto, CreateSessionDto, MessageDto, CreateMessageDto } from '@/types';

class ApiService {
  private baseUrl: string;

  constructor(baseUrl: string = '/api') {
    this.baseUrl = baseUrl;
  }

  private async request<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
    const url = `${this.baseUrl}${endpoint}`;
    
    const config: RequestInit = {
      headers: {
        'Content-Type': 'application/json',
        ...options.headers,
      },
      ...options,
    };

    try {
      const response = await fetch(url, config);
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      // Handle empty responses (like DELETE operations)
      if (response.status === 204) {
        return {} as T;
      }

      return await response.json();
    } catch (error) {
      console.error(`API request failed: ${endpoint}`, error);
      throw error;
    }
  }

  // Room endpoints
  async getRooms(): Promise<RoomDto[]> {
    return this.request<RoomDto[]>('/rooms');
  }

  async getRoom(id: string): Promise<RoomDto> {
    return this.request<RoomDto>(`/rooms/${id}`);
  }

  async createRoom(room: CreateRoomDto): Promise<RoomDto> {
    return this.request<RoomDto>('/rooms', {
      method: 'POST',
      body: JSON.stringify(room),
    });
  }

  async updateRoom(id: string, room: UpdateRoomDto): Promise<RoomDto> {
    return this.request<RoomDto>(`/rooms/${id}`, {
      method: 'PUT',
      body: JSON.stringify(room),
    });
  }

  async deleteRoom(id: string): Promise<void> {
    await this.request<void>(`/rooms/${id}`, {
      method: 'DELETE',
    });
  }

  async joinRoom(id: string): Promise<RoomDto> {
    return this.request<RoomDto>(`/rooms/${id}/join`, {
      method: 'POST',
    });
  }

  async leaveRoom(id: string): Promise<void> {
    await this.request<void>(`/rooms/${id}/leave`, {
      method: 'POST',
    });
  }

  async getMyRooms(): Promise<RoomDto[]> {
    return this.request<RoomDto[]>('/rooms/my-rooms');
  }

  // Session endpoints (if they exist)
  async createSession(session: CreateSessionDto): Promise<SessionDto> {
    return this.request<SessionDto>('/sessions', {
      method: 'POST',
      body: JSON.stringify(session),
    });
  }

  async endSession(sessionId: string): Promise<void> {
    await this.request<void>(`/sessions/${sessionId}/end`, {
      method: 'POST',
    });
  }

  // Message endpoints (if they exist)
  async getRoomMessages(roomId: string): Promise<MessageDto[]> {
    return this.request<MessageDto[]>(`/rooms/${roomId}/messages`);
  }

  async sendMessage(message: CreateMessageDto): Promise<MessageDto> {
    return this.request<MessageDto>('/messages', {
      method: 'POST',
      body: JSON.stringify(message),
    });
  }

  // Authentication helpers (placeholder for future implementation)
  setAuthToken(token: string): void {
    // Store token for future requests
    localStorage.setItem('auth_token', token);
  }

  getAuthToken(): string | null {
    return localStorage.getItem('auth_token');
  }

  clearAuthToken(): void {
    localStorage.removeItem('auth_token');
  }
}

export const apiService = new ApiService();
