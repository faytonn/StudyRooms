# StudyRooms Frontend

A modern TypeScript frontend for the StudyRooms collaborative study platform. Built with vanilla TypeScript, Vite, and modern web APIs.

## Features

- 🎯 **Pomodoro Timer**: Customizable focus and break sessions
- 💬 **Real-time Chat**: Live messaging with other room members
- 👥 **Presence Indicators**: See who's online in your study room
- 📱 **Responsive Design**: Works on desktop, tablet, and mobile
- 🔔 **Notifications**: Browser notifications and audio alerts
- 🎨 **Modern UI**: Clean, intuitive interface with smooth animations

## Tech Stack

- **TypeScript** - Type-safe JavaScript
- **Vite** - Fast build tool and dev server
- **SignalR Client** - Real-time communication
- **Modern CSS** - Grid, Flexbox, CSS Variables
- **Web APIs** - Notifications, Audio, Local Storage

## Getting Started

### Prerequisites

- Node.js 18+ 
- Your StudyRooms backend API running on `https://localhost:7001`

### Installation

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
npm run dev
```

4. Open your browser to `http://localhost:3000`

### Build for Production

```bash
npm run build
```

The built files will be in the `dist` directory.

## Project Structure

```
frontend/
├── src/
│   ├── types/           # TypeScript interfaces matching backend DTOs
│   ├── services/        # API client, SignalR, and Timer services
│   ├── styles/          # CSS styles
│   └── main.ts          # Main application entry point
├── index.html           # HTML template
├── package.json         # Dependencies and scripts
├── tsconfig.json        # TypeScript configuration
└── vite.config.ts       # Vite configuration
```

## Key Components

### Services

- **API Service** (`src/services/api.ts`) - REST API client for backend communication
- **SignalR Service** (`src/services/signalr.ts`) - Real-time communication with the backend
- **Timer Service** (`src/services/timer.ts`) - Pomodoro timer functionality

### Types

All TypeScript interfaces are defined in `src/types/index.ts` and match your backend DTOs:
- `RoomDto`, `CreateRoomDto`, `UpdateRoomDto`
- `SessionDto`, `CreateSessionDto`
- `ChatMessageDto`, `PresenceDto`, `SessionUpdateDto`
- And more...

## Usage

### Creating a Study Room

1. Click "Create New Room" on the dashboard
2. Fill in room details (name, privacy, Pomodoro settings)
3. Click "Create Room"

### Joining a Study Room

1. Click on any room card from the dashboard or rooms page
2. You'll automatically join the room and connect to real-time features

### Using the Pomodoro Timer

1. In a study room, click "Start Focus" or "Start Break"
2. The timer will start and sync with other room members
3. Use pause/resume controls as needed
4. Get notifications when sessions complete

### Real-time Chat

1. Type messages in the chat input at the bottom
2. Press Enter or click "Send"
3. See messages from other room members in real-time

## Configuration

### Backend API URL

The frontend is configured to proxy API requests to `https://localhost:7001`. Update `vite.config.ts` if your backend runs on a different URL:

```typescript
server: {
  proxy: {
    '/api': {
      target: 'https://your-backend-url',
      changeOrigin: true,
      secure: false
    }
  }
}
```

### SignalR Hub URL

The SignalR connection is configured in `src/services/signalr.ts`. Update the URL if needed:

```typescript
.withUrl('/studyroomhub', {
  withCredentials: true,
})
```

## Browser Support

- Chrome 90+
- Firefox 88+
- Safari 14+
- Edge 90+

## Development

### Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run type-check` - Run TypeScript type checking

### Code Style

The project uses TypeScript strict mode and follows modern ES6+ patterns:
- Async/await for asynchronous operations
- ES6 modules and imports
- Type-safe event handling
- Modern DOM APIs

## Troubleshooting

### Connection Issues

If you can't connect to the backend:
1. Ensure your backend API is running on `https://localhost:7001`
2. Check browser console for CORS errors
3. Verify SignalR hub is accessible at `/studyroomhub`

### TypeScript Errors

If you see TypeScript errors:
1. Run `npm run type-check` to see detailed errors
2. Ensure all dependencies are installed
3. Check that your backend DTOs match the frontend types

### Build Issues

If the build fails:
1. Clear node_modules and reinstall: `rm -rf node_modules && npm install`
2. Check for TypeScript errors: `npm run type-check`
3. Ensure all imports use correct paths with `@/` aliases

## Contributing

1. Follow the existing code style and patterns
2. Add TypeScript types for new features
3. Test real-time features with multiple browser tabs
4. Ensure responsive design works on mobile devices

## License

This project is part of the StudyRooms application.
