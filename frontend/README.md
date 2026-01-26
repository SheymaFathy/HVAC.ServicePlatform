# HVAC Service Platform - Frontend

React + Vite + TypeScript frontend application for the HVAC Service Platform.

## Setup

1. Install dependencies:
```bash
npm install
```

2. Start development server:
```bash
npm run dev
```

The application will be available at `http://localhost:3000`

## Build

```bash
npm run build
```

## Project Structure

- `src/api` - Axios instance and API functions
- `src/components` - Reusable UI components
- `src/contexts` - React contexts (AuthContext)
- `src/layouts` - Layout components
- `src/pages` - Page components
- `src/types` - TypeScript type definitions

## Backend Configuration

The backend API base URL is configured in `src/api/axiosInstance.ts`. Default is `http://localhost:5000`.

JWT tokens are automatically added to requests via the axios interceptor from `localStorage.getItem('token')`.
