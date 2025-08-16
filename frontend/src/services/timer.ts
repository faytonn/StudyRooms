import { SessionKind, TimerState } from '@/types';

export type TimerEventHandlers = {
  onTick: (state: TimerState) => void;
  onComplete: (state: TimerState) => void;
  onStart: (state: TimerState) => void;
  onPause: (state: TimerState) => void;
  onResume: (state: TimerState) => void;
  onReset: (state: TimerState) => void;
};

class TimerService {
  private intervalId: number | null = null;
  private state: TimerState = {
    isRunning: false,
    isPaused: false,
    remainingSeconds: 0,
    totalSeconds: 0,
    currentKind: SessionKind.Focus
  };
  private eventHandlers: Partial<TimerEventHandlers> = {};

  constructor() {
    // Default Pomodoro settings
    this.reset(SessionKind.Focus, 25 * 60); // 25 minutes
  }

  start(kind: SessionKind, durationMinutes: number): void {
    this.reset(kind, durationMinutes * 60);
    this.state.isRunning = true;
    this.state.isPaused = false;
    
    this.eventHandlers.onStart?.(this.getState());
    this.startInterval();
  }

  pause(): void {
    if (this.state.isRunning && !this.state.isPaused) {
      this.state.isPaused = true;
      this.stopInterval();
      this.eventHandlers.onPause?.(this.getState());
    }
  }

  resume(): void {
    if (this.state.isRunning && this.state.isPaused) {
      this.state.isPaused = false;
      this.startInterval();
      this.eventHandlers.onResume?.(this.getState());
    }
  }

  stop(): void {
    this.state.isRunning = false;
    this.state.isPaused = false;
    this.stopInterval();
    this.eventHandlers.onReset?.(this.getState());
  }

  reset(kind: SessionKind, totalSeconds: number): void {
    this.stopInterval();
    this.state = {
      isRunning: false,
      isPaused: false,
      remainingSeconds: totalSeconds,
      totalSeconds: totalSeconds,
      currentKind: kind
    };
    this.eventHandlers.onReset?.(this.getState());
  }

  private startInterval(): void {
    this.stopInterval();
    this.intervalId = window.setInterval(() => {
      if (this.state.remainingSeconds > 0) {
        this.state.remainingSeconds--;
        this.eventHandlers.onTick?.(this.getState());
      } else {
        this.complete();
      }
    }, 1000);
  }

  private stopInterval(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
  }

  private complete(): void {
    this.state.isRunning = false;
    this.state.isPaused = false;
    this.stopInterval();
    this.eventHandlers.onComplete?.(this.getState());
  }

  getState(): TimerState {
    return { ...this.state };
  }

  setEventHandlers(handlers: Partial<TimerEventHandlers>): void {
    this.eventHandlers = { ...this.eventHandlers, ...handlers };
  }

  removeEventHandlers(): void {
    this.eventHandlers = {};
  }

  // Utility methods
  getFormattedTime(): string {
    const minutes = Math.floor(this.state.remainingSeconds / 60);
    const seconds = this.state.remainingSeconds % 60;
    return `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
  }

  getProgress(): number {
    if (this.state.totalSeconds === 0) return 0;
    return ((this.state.totalSeconds - this.state.remainingSeconds) / this.state.totalSeconds) * 100;
  }

  isActive(): boolean {
    return this.state.isRunning && !this.state.isPaused;
  }
}

export const timerService = new TimerService();
