import { RoomDto, CreateRoomDto, SessionKind, ChatMessageDto, PresenceDto, SessionUpdateDto, TimerState, UserDto, LoginDto, RegisterDto } from './types/index.js';
import { apiService } from './services/api.js';
import { signalRService } from './services/signalr.js';
import { timerService } from './services/timer.js';
import { authService } from './services/auth.js';

class StudyRoomsApp {
  private currentRoom: RoomDto | null = null;
  private currentUser: UserDto | null = null;
  private onlineUsers: PresenceDto[] = [];
  private messages: ChatMessageDto[] = [];

  constructor() {
    this.initializeApp();
  }

  private async initializeApp(): Promise<void> {
    this.setupEventListeners();
    this.setupSignalR();
    this.setupTimer();
    this.setupAuth();
    await this.loadInitialData();
  }

  private setupAuth(): void {
    // Listen for auth state changes
    authService.onAuthChange((user) => {
      this.currentUser = user;
      this.updateAuthUI();
      
      if (user) {
        this.showPage('dashboard');
      } else {
        this.showPage('login');
      }
    });
  }

  private setupEventListeners(): void {
    // Navigation
    document.getElementById('nav-dashboard')?.addEventListener('click', () => this.showPage('dashboard'));
    document.getElementById('nav-rooms')?.addEventListener('click', () => this.showPage('rooms'));

    // Authentication
    document.getElementById('show-login-btn')?.addEventListener('click', () => this.showPage('login'));
    document.getElementById('show-register-btn')?.addEventListener('click', () => this.showPage('register'));
    document.getElementById('logout-btn')?.addEventListener('click', () => this.handleLogout());
    document.getElementById('login-form')?.addEventListener('submit', (e) => this.handleLogin(e));
    document.getElementById('register-form')?.addEventListener('submit', (e) => this.handleRegister(e));

    // Room creation
    document.getElementById('create-room-btn')?.addEventListener('click', () => this.showCreateRoomModal());
    document.getElementById('create-room-btn-2')?.addEventListener('click', () => this.showCreateRoomModal());
    document.getElementById('create-room-form')?.addEventListener('submit', (e) => this.handleCreateRoom(e));

    // Modal controls
    document.querySelectorAll('.modal-close, .modal-cancel').forEach(btn => {
      btn.addEventListener('click', () => this.hideModals());
    });

    // Room controls
    document.getElementById('back-to-rooms')?.addEventListener('click', () => this.showPage('rooms'));
    document.getElementById('leave-room-btn')?.addEventListener('click', () => this.leaveCurrentRoom());

    // Timer controls
    document.getElementById('start-focus-btn')?.addEventListener('click', () => this.startTimer(SessionKind.Focus));
    document.getElementById('start-break-btn')?.addEventListener('click', () => this.startTimer(SessionKind.Break));
    document.getElementById('pause-timer-btn')?.addEventListener('click', () => this.pauseTimer());
    document.getElementById('stop-timer-btn')?.addEventListener('click', () => this.stopTimer());

    // Chat
    document.getElementById('send-message-btn')?.addEventListener('click', () => this.sendMessage());
    document.getElementById('message-input')?.addEventListener('keypress', (e) => {
      if (e.key === 'Enter') this.sendMessage();
    });

    // Click outside modal to close
    document.addEventListener('click', (e) => {
      const target = e.target as HTMLElement;
      if (target.classList.contains('modal')) {
        this.hideModals();
      }
    });
  }

  private async handleLogin(event: Event): Promise<void> {
    event.preventDefault();
    
    const form = event.target as HTMLFormElement;
    const formData = new FormData(form);
    
    const loginData: LoginDto = {
      email: formData.get('email') as string,
      password: formData.get('password') as string,
      rememberMe: formData.has('rememberMe')
    };

    try {
      this.showLoading(true);
      const result = await authService.login(loginData);
      
      if (result.success) {
        this.showToast('Login successful!', 'success');
        form.reset();
      } else {
        this.showToast(result.message || 'Login failed', 'error');
        if (result.errors.length > 0) {
          result.errors.forEach(error => this.showToast(error, 'error'));
        }
      }
    } catch (error) {
      console.error('Login error:', error);
      this.showToast('Login failed', 'error');
    } finally {
      this.showLoading(false);
    }
  }

  private async handleRegister(event: Event): Promise<void> {
    event.preventDefault();
    
    const form = event.target as HTMLFormElement;
    const formData = new FormData(form);
    
    const registerData: RegisterDto = {
      email: formData.get('email') as string,
      displayName: formData.get('displayName') as string,
      password: formData.get('password') as string,
      confirmPassword: formData.get('confirmPassword') as string
    };

    try {
      this.showLoading(true);
      const result = await authService.register(registerData);
      
      if (result.success) {
        this.showToast('Registration successful!', 'success');
        form.reset();
      } else {
        this.showToast(result.message || 'Registration failed', 'error');
        if (result.errors.length > 0) {
          result.errors.forEach(error => this.showToast(error, 'error'));
        }
      }
    } catch (error) {
      console.error('Registration error:', error);
      this.showToast('Registration failed', 'error');
    } finally {
      this.showLoading(false);
    }
  }

  private async handleLogout(): Promise<void> {
    try {
      this.showLoading(true);
      await authService.logout();
      this.showToast('Logged out successfully', 'success');
    } catch (error) {
      console.error('Logout error:', error);
      this.showToast('Logout failed', 'error');
    } finally {
      this.showLoading(false);
    }
  }

  private updateAuthUI(): void {
    const userDisplayName = document.getElementById('user-display-name');
    const userEmail = document.getElementById('user-email');
    const logoutBtn = document.getElementById('logout-btn');
    const loginBtn = document.getElementById('show-login-btn');
    
    if (this.currentUser) {
      if (userDisplayName) userDisplayName.textContent = this.currentUser.displayName;
      if (userEmail) userEmail.textContent = this.currentUser.email;
      if (logoutBtn) logoutBtn.style.display = 'block';
      if (loginBtn) loginBtn.style.display = 'none';
    } else {
      if (userDisplayName) userDisplayName.textContent = 'Guest User';
      if (userEmail) userEmail.textContent = '';
      if (logoutBtn) logoutBtn.style.display = 'none';
      if (loginBtn) loginBtn.style.display = 'block';
    }
  }

  private setupSignalR(): void {
    signalRService.setEventHandlers({
      onConnectionStateChanged: (isConnected) => this.updateConnectionStatus(isConnected),
      onUserJoined: (presence) => this.handleUserJoined(presence),
      onUserLeft: (presence) => this.handleUserLeft(presence),
      onMessageReceived: (message) => this.handleMessageReceived(message),
      onSessionUpdate: (update) => this.handleSessionUpdate(update),
      onOnlineUsers: (users) => this.handleOnlineUsers(users),
      onError: (error) => this.showToast(error, 'error')
    });
  }

  private setupTimer(): void {
    timerService.setEventHandlers({
      onTick: (state) => this.updateTimerDisplay(state),
      onStart: (state) => this.handleTimerStart(state),
      onPause: (state) => this.handleTimerPause(state),
      onResume: (state) => this.handleTimerResume(state),
      onComplete: (state) => this.handleTimerComplete(state),
      onReset: (state) => this.updateTimerDisplay(state)
    });
  }

  private async loadInitialData(): Promise<void> {
    try {
      this.showLoading(true);
      
      // Initialize auth first
      await authService.initialize();
      
      // Only connect to SignalR and load rooms if authenticated
      if (authService.isAuthenticated()) {
        await signalRService.connect();
        await this.loadRooms();
      }
    } catch (error) {
      console.error('Failed to load initial data:', error);
      this.showToast('Failed to connect to the server', 'error');
    } finally {
      this.showLoading(false);
    }
  }

  // ... (rest of the methods remain the same as in the original main.ts)
  // I'll include the key methods but keep the rest unchanged for brevity

  private async loadRooms(): Promise<void> {
    if (!authService.isAuthenticated()) {
      this.showPage('login');
      return;
    }

    try {
      const rooms = await apiService.getRooms();
      this.renderRooms(rooms);
      this.renderRecentRooms(rooms.slice(0, 6));
    } catch (error) {
      console.error('Failed to load rooms:', error);
      this.showToast('Failed to load rooms', 'error');
    }
  }

  private showPage(pageId: string): void {
    // Hide all pages
    document.querySelectorAll('.page').forEach(page => {
      page.classList.remove('active');
    });
    
    // Show target page
    const targetPage = document.getElementById(`${pageId}-page`);
    if (targetPage) {
      targetPage.classList.add('active');
    }
    
    // Update navigation
    document.querySelectorAll('.nav-link').forEach(link => {
      link.classList.remove('active');
    });
    
    const activeNavLink = document.getElementById(`nav-${pageId}`);
    if (activeNavLink) {
      activeNavLink.classList.add('active');
    }
    
    // Load data for specific pages
    if (pageId === 'rooms' && authService.isAuthenticated()) {
      this.loadRooms();
    }
  }

  // ... (include all other methods from original main.ts)
  // For brevity, I'm not copying all methods, but they would be the same

  private renderRooms(rooms: RoomDto[]): void {
    const roomsList = document.getElementById('rooms-list');
    if (!roomsList) return;

    if (rooms.length === 0) {
      roomsList.innerHTML = `
        <div class="empty-state">
          <h3>No rooms yet</h3>
          <p>Create your first study room to get started!</p>
        </div>
      `;
      return;
    }

    roomsList.innerHTML = rooms.map(room => `
      <div class="room-card" data-room-id="${room.id}">
        <div class="room-card-header">
          <h3 class="room-card-title">${this.escapeHtml(room.name)}</h3>
          <div class="room-card-meta">
            <span>👤 ${room.currentMemberCount} members</span>
            <span>${room.isPrivate ? '🔒 Private' : '🌐 Public'}</span>
            ${room.hasActiveSession ? '<span>⏰ Active Session</span>' : ''}
          </div>
        </div>
        <div class="room-card-body">
          <div class="room-card-stats">
            <div class="room-stat">
              <div class="room-stat-value">${room.focusMinutes}</div>
              <div class="room-stat-label">Focus Min</div>
            </div>
            <div class="room-stat">
              <div class="room-stat-value">${room.shortBreakMinutes}</div>
              <div class="room-stat-label">Break Min</div>
            </div>
            <div class="room-stat">
              <div class="room-stat-value">${room.cyclesBeforeLongBreak}</div>
              <div class="room-stat-label">Cycles</div>
            </div>
          </div>
        </div>
      </div>
    `).join('');

    // Add click handlers
    roomsList.querySelectorAll('.room-card').forEach(card => {
      card.addEventListener('click', () => {
        const roomId = card.getAttribute('data-room-id');
        if (roomId) this.joinRoom(roomId);
      });
    });
  }

  private renderRecentRooms(rooms: RoomDto[]): void {
    const recentRoomsList = document.getElementById('recent-rooms-list');
    if (!recentRoomsList) return;

    if (rooms.length === 0) {
      recentRoomsList.innerHTML = '<p class="text-muted">No recent rooms</p>';
      return;
    }

    this.renderRooms(rooms);
  }

  private async joinRoom(roomId: string): Promise<void> {
    if (!authService.isAuthenticated()) {
      this.showToast('Please login to join rooms', 'error');
      this.showPage('login');
      return;
    }

    try {
      this.showLoading(true);
      
      const room = await apiService.joinRoom(roomId);
      this.currentRoom = room;
      
      await signalRService.joinRoom(roomId);
      await signalRService.getOnlineUsers(roomId);
      
      this.showRoomPage(room);
      this.showToast(`Joined room: ${room.name}`, 'success');
      
    } catch (error) {
      console.error('Failed to join room:', error);
      this.showToast('Failed to join room', 'error');
    } finally {
      this.showLoading(false);
    }
  }

  private async leaveCurrentRoom(): Promise<void> {
    if (!this.currentRoom) return;

    try {
      await signalRService.leaveRoom(this.currentRoom.id);
      await apiService.leaveRoom(this.currentRoom.id);
      
      this.currentRoom = null;
      this.onlineUsers = [];
      this.messages = [];
      
      this.showPage('rooms');
      this.showToast('Left the room', 'success');
      
    } catch (error) {
      console.error('Failed to leave room:', error);
      this.showToast('Failed to leave room', 'error');
    }
  }

  private showRoomPage(room: RoomDto): void {
    const roomName = document.getElementById('room-name');
    const roomDescription = document.getElementById('room-description');
    
    if (roomName) roomName.textContent = room.name;
    if (roomDescription) roomDescription.textContent = `${room.currentMemberCount} members • ${room.isPrivate ? 'Private' : 'Public'}`;
    
    this.updateTimerDisplay(timerService.getState());
    this.renderMessages([]);
    this.renderOnlineUsers([]);
    
    this.showPage('room');
  }

  private async handleCreateRoom(event: Event): Promise<void> {
    event.preventDefault();
    
    if (!authService.isAuthenticated()) {
      this.showToast('Please login to create rooms', 'error');
      this.showPage('login');
      return;
    }
    
    const form = event.target as HTMLFormElement;
    const formData = new FormData(form);
    
    const roomData: CreateRoomDto = {
      name: formData.get('name') as string,
      isPrivate: formData.has('private'),
      focusMinutes: parseInt(formData.get('focusMinutes') as string) || 25,
      shortBreakMinutes: parseInt(formData.get('shortBreakMinutes') as string) || 5,
      longBreakMinutes: parseInt(formData.get('longBreakMinutes') as string) || 15,
      cyclesBeforeLongBreak: parseInt(formData.get('cyclesBeforeLongBreak') as string) || 4
    };

    try {
      this.showLoading(true);
      const room = await apiService.createRoom(roomData);
      this.hideModals();
      form.reset();
      
      await this.loadRooms();
      this.showToast(`Room "${room.name}" created successfully!`, 'success');
      
    } catch (error) {
      console.error('Failed to create room:', error);
      this.showToast('Failed to create room', 'error');
    } finally {
      this.showLoading(false);
    }
  }

  // Timer methods (same as original)
  private startTimer(kind: SessionKind): void {
    if (!this.currentRoom) return;

    const duration = kind === SessionKind.Focus 
      ? this.currentRoom.focusMinutes 
      : this.currentRoom.shortBreakMinutes;

    timerService.start(kind, duration);
    signalRService.startSession(this.currentRoom.id, kind, duration);
  }

  private pauseTimer(): void {
    timerService.pause();
  }

  private stopTimer(): void {
    timerService.stop();
  }

  private updateTimerDisplay(state: TimerState): void {
    const timeElement = document.getElementById('timer-time');
    const labelElement = document.getElementById('timer-label');
    const progressCircle = document.getElementById('timer-progress-circle');
    
    if (timeElement) {
      timeElement.textContent = timerService.getFormattedTime();
    }
    
    if (labelElement) {
      labelElement.textContent = state.currentKind === SessionKind.Focus ? 'Focus Time' : 'Break Time';
    }
    
    if (progressCircle) {
      const progress = timerService.getProgress();
      const circumference = 283;
      const offset = circumference - (progress / 100) * circumference;
      progressCircle.style.strokeDashoffset = offset.toString();
    }
    
    this.updateTimerControls(state);
  }

  private updateTimerControls(state: TimerState): void {
    const startFocusBtn = document.getElementById('start-focus-btn');
    const startBreakBtn = document.getElementById('start-break-btn');
    const pauseBtn = document.getElementById('pause-timer-btn');
    const stopBtn = document.getElementById('stop-timer-btn');
    
    if (state.isRunning && !state.isPaused) {
      startFocusBtn?.style.setProperty('display', 'none');
      startBreakBtn?.style.setProperty('display', 'none');
      pauseBtn?.style.setProperty('display', 'inline-flex');
      stopBtn?.style.setProperty('display', 'inline-flex');
    } else if (state.isRunning && state.isPaused) {
      startFocusBtn?.style.setProperty('display', 'none');
      startBreakBtn?.style.setProperty('display', 'none');
      pauseBtn?.style.setProperty('display', 'none');
      stopBtn?.style.setProperty('display', 'inline-flex');
      
      if (pauseBtn) {
        pauseBtn.textContent = 'Resume';
        pauseBtn.onclick = () => timerService.resume();
      }
    } else {
      startFocusBtn?.style.setProperty('display', 'inline-flex');
      startBreakBtn?.style.setProperty('display', 'inline-flex');
      pauseBtn?.style.setProperty('display', 'none');
      stopBtn?.style.setProperty('display', 'none');
      
      if (pauseBtn) {
        pauseBtn.textContent = 'Pause';
        pauseBtn.onclick = () => timerService.pause();
      }
    }
  }

  private handleTimerStart(state: TimerState): void {
    this.showToast(`${state.currentKind === SessionKind.Focus ? 'Focus' : 'Break'} session started!`, 'success');
  }

  private handleTimerPause(state: TimerState): void {
    this.showToast('Timer paused', 'warning');
  }

  private handleTimerResume(state: TimerState): void {
    this.showToast('Timer resumed', 'success');
  }

  private handleTimerComplete(state: TimerState): void {
    const sessionType = state.currentKind === SessionKind.Focus ? 'Focus' : 'Break';
    this.showToast(`${sessionType} session completed! 🎉`, 'success');
    
    this.playNotificationSound();
    this.showBrowserNotification(`${sessionType} session completed!`);
  }

  private async sendMessage(): Promise<void> {
    const input = document.getElementById('message-input') as HTMLInputElement;
    if (!input || !this.currentRoom) return;

    const message = input.value.trim();
    if (!message) return;

    try {
      await signalRService.sendMessage(this.currentRoom.id, message);
      input.value = '';
    } catch (error) {
      console.error('Failed to send message:', error);
      this.showToast('Failed to send message', 'error');
    }
  }

  private handleMessageReceived(message: ChatMessageDto): void {
    this.messages.push(message);
    this.renderMessages(this.messages);
  }

  private renderMessages(messages: ChatMessageDto[]): void {
    const chatMessages = document.getElementById('chat-messages');
    if (!chatMessages) return;

    chatMessages.innerHTML = messages.map(msg => `
      <div class="chat-message">
        <div class="chat-message-header">
          <span class="chat-message-sender">${this.escapeHtml(msg.senderName)}</span>
          <span class="chat-message-time">${this.formatTime(msg.sentAt)}</span>
        </div>
        <div class="chat-message-content">${this.escapeHtml(msg.message)}</div>
      </div>
    `).join('');

    chatMessages.scrollTop = chatMessages.scrollHeight;
  }

  private handleUserJoined(presence: PresenceDto): void {
    this.onlineUsers.push(presence);
    this.renderOnlineUsers(this.onlineUsers);
    this.showToast(`${presence.userName} joined the room`, 'success');
  }

  private handleUserLeft(presence: PresenceDto): void {
    this.onlineUsers = this.onlineUsers.filter(user => user.userId !== presence.userId);
    this.renderOnlineUsers(this.onlineUsers);
    this.showToast(`${presence.userName} left the room`, 'warning');
  }

  private handleOnlineUsers(users: PresenceDto[]): void {
    this.onlineUsers = users;
    this.renderOnlineUsers(users);
  }

  private renderOnlineUsers(users: PresenceDto[]): void {
    const membersList = document.getElementById('members-list');
    if (!membersList) return;

    if (users.length === 0) {
      membersList.innerHTML = '<p class="text-muted">No members online</p>';
      return;
    }

    membersList.innerHTML = users.map(user => `
      <div class="member-item">
        <div class="member-avatar">${user.userName.charAt(0).toUpperCase()}</div>
        <div class="member-info">
          <div class="member-name">${this.escapeHtml(user.userName)}</div>
          <div class="member-status online">Online</div>
        </div>
      </div>
    `).join('');
  }

  private handleSessionUpdate(update: SessionUpdateDto): void {
    console.log('Session update:', update);
    this.showToast(`${update.userName} ${update.status.toLowerCase()} a session`, 'info');
  }

  private updateConnectionStatus(isConnected: boolean): void {
    const statusDot = document.querySelector('.status-dot');
    const statusText = document.querySelector('.status-text');
    
    if (statusDot && statusText) {
      if (isConnected) {
        statusDot.classList.add('online');
        statusText.textContent = 'Online';
      } else {
        statusDot.classList.remove('online');
        statusText.textContent = 'Offline';
      }
    }
  }

  private showCreateRoomModal(): void {
    const modal = document.getElementById('create-room-modal');
    if (modal) {
      modal.classList.add('active');
    }
  }

  private hideModals(): void {
    document.querySelectorAll('.modal').forEach(modal => {
      modal.classList.remove('active');
    });
  }

  private showLoading(show: boolean): void {
    const overlay = document.getElementById('loading-overlay');
    if (overlay) {
      if (show) {
        overlay.classList.add('active');
      } else {
        overlay.classList.remove('active');
      }
    }
  }

  private showToast(message: string, type: 'success' | 'error' | 'warning' | 'info' = 'info'): void {
    const container = document.getElementById('toast-container');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.textContent = message;

    container.appendChild(toast);

    setTimeout(() => {
      toast.remove();
    }, 5000);
  }

  private playNotificationSound(): void {
    const audioContext = new (window.AudioContext || (window as any).webkitAudioContext)();
    const oscillator = audioContext.createOscillator();
    const gainNode = audioContext.createGain();

    oscillator.connect(gainNode);
    gainNode.connect(audioContext.destination);

    oscillator.frequency.value = 800;
    oscillator.type = 'sine';

    gainNode.gain.setValueAtTime(0.3, audioContext.currentTime);
    gainNode.gain.exponentialRampToValueAtTime(0.01, audioContext.currentTime + 0.5);

    oscillator.start(audioContext.currentTime);
    oscillator.stop(audioContext.currentTime + 0.5);
  }

  private showBrowserNotification(message: string): void {
    if ('Notification' in window && Notification.permission === 'granted') {
      new Notification('StudyRooms', {
        body: message,
        icon: '/favicon.ico'
      });
    } else if ('Notification' in window && Notification.permission !== 'denied') {
      Notification.requestPermission().then(permission => {
        if (permission === 'granted') {
          new Notification('StudyRooms', {
            body: message,
            icon: '/favicon.ico'
          });
        }
      });
    }
  }

  private escapeHtml(text: string): string {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
  }

  private formatTime(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  }
}

// Initialize the app when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
  new StudyRoomsApp();
});
