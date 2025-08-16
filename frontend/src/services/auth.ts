import { LoginDto, RegisterDto, AuthResponseDto, UserDto } from '../types/index.js';

class AuthService {
  private baseUrl = '/api/auth';
  private currentUser: UserDto | null = null;

  async login(loginData: LoginDto): Promise<AuthResponseDto> {
    try {
      const response = await fetch(`${this.baseUrl}/login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        credentials: 'include', // Important for cookie-based auth
        body: JSON.stringify(loginData),
      });

      const result: AuthResponseDto = await response.json();
      
      if (result.success && result.user) {
        this.currentUser = result.user;
        this.notifyAuthChange();
      }

      return result;
    } catch (error) {
      console.error('Login error:', error);
      return {
        success: false,
        message: 'Network error occurred',
        errors: ['Failed to connect to server']
      };
    }
  }

  async register(registerData: RegisterDto): Promise<AuthResponseDto> {
    try {
      const response = await fetch(`${this.baseUrl}/register`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        credentials: 'include',
        body: JSON.stringify(registerData),
      });

      const result: AuthResponseDto = await response.json();
      
      if (result.success && result.user) {
        this.currentUser = result.user;
        this.notifyAuthChange();
      }

      return result;
    } catch (error) {
      console.error('Registration error:', error);
      return {
        success: false,
        message: 'Network error occurred',
        errors: ['Failed to connect to server']
      };
    }
  }

  async logout(): Promise<AuthResponseDto> {
    try {
      const response = await fetch(`${this.baseUrl}/logout`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        credentials: 'include',
      });

      const result: AuthResponseDto = await response.json();
      
      if (result.success) {
        this.currentUser = null;
        this.notifyAuthChange();
      }

      return result;
    } catch (error) {
      console.error('Logout error:', error);
      // Even if logout fails on server, clear local state
      this.currentUser = null;
      this.notifyAuthChange();
      return {
        success: false,
        message: 'Network error occurred',
        errors: ['Failed to connect to server']
      };
    }
  }

  async getCurrentUser(): Promise<AuthResponseDto> {
    try {
      const response = await fetch(`${this.baseUrl}/me`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
        credentials: 'include',
      });

      const result: AuthResponseDto = await response.json();
      
      if (result.success && result.user) {
        this.currentUser = result.user;
        this.notifyAuthChange();
      } else {
        this.currentUser = null;
        this.notifyAuthChange();
      }

      return result;
    } catch (error) {
      console.error('Get current user error:', error);
      this.currentUser = null;
      this.notifyAuthChange();
      return {
        success: false,
        message: 'Network error occurred',
        errors: ['Failed to connect to server']
      };
    }
  }

  isAuthenticated(): boolean {
    return this.currentUser !== null;
  }

  getUser(): UserDto | null {
    return this.currentUser;
  }

  // Event system for auth state changes
  private authChangeListeners: Array<(user: UserDto | null) => void> = [];

  onAuthChange(callback: (user: UserDto | null) => void): () => void {
    this.authChangeListeners.push(callback);
    
    // Return unsubscribe function
    return () => {
      const index = this.authChangeListeners.indexOf(callback);
      if (index > -1) {
        this.authChangeListeners.splice(index, 1);
      }
    };
  }

  private notifyAuthChange(): void {
    this.authChangeListeners.forEach(callback => callback(this.currentUser));
  }

  // Initialize auth state on app start
  async initialize(): Promise<void> {
    await this.getCurrentUser();
  }
}

export const authService = new AuthService();
