import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider, createTheme, CssBaseline } from '@mui/material';
import { CacheProvider } from '@emotion/react';
import createCache from '@emotion/cache';
import rtlPlugin from 'stylis-plugin-rtl';
import { prefixer } from 'stylis';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import { ProtectedRoute } from './components/ProtectedRoute';
import { Login } from './pages/Login';
import { AdminDashboard } from './pages/AdminDashboard';
import { AdminRequests } from './pages/AdminRequests';
import { AdminManageServices } from './pages/admin/AdminManageServices';
import { UserServices } from './pages/user/UserServices';
import { UserCreateRequest } from './pages/user/UserCreateRequest';
import { UserMyRequests } from './pages/user/UserMyRequests';
import { EngineerRequests } from './pages/engineer/EngineerRequests';
import { Role } from './types';

// Create RTL cache
const cacheRtl = createCache({
  key: 'muirtl',
  stylisPlugins: [prefixer, rtlPlugin],
});

const theme = createTheme({
  direction: 'rtl',
  palette: {
    primary: {
      main: '#1976d2',
    },
    secondary: {
      main: '#dc004e',
    },
  },
});

const AppContent = () => {
  const { role } = useAuth();

  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />
        
        {/* User Routes */}
        <Route
          path="/user/services"
          element={
            <ProtectedRoute allowedRoles={[Role.User]}>
              <UserServices />
            </ProtectedRoute>
          }
        />
        <Route
          path="/user/request"
          element={
            <ProtectedRoute allowedRoles={[Role.User]}>
              <UserCreateRequest />
            </ProtectedRoute>
          }
        />
        <Route
          path="/user/my-requests"
          element={
            <ProtectedRoute allowedRoles={[Role.User]}>
              <UserMyRequests />
            </ProtectedRoute>
          }
        />

        {/* Engineer Routes */}
        <Route
          path="/engineer"
          element={
            <ProtectedRoute allowedRoles={[Role.Engineer]}>
              <EngineerRequests />
            </ProtectedRoute>
          }
        />

        {/* Admin Routes */}
        <Route
          path="/admin/dashboard"
          element={
            <ProtectedRoute allowedRoles={[Role.Admin]}>
              <AdminDashboard />
            </ProtectedRoute>
          }
        />
        <Route
          path="/admin/services"
          element={
            <ProtectedRoute allowedRoles={[Role.Admin]}>
              <AdminManageServices />
            </ProtectedRoute>
          }
        />
        <Route
          path="/admin/requests"
          element={
            <ProtectedRoute allowedRoles={[Role.Admin]}>
              <AdminRequests />
            </ProtectedRoute>
          }
        />

        {/* Default redirect */}
        <Route path="/" element={<Navigate to="/login" replace />} />
      </Routes>
    </BrowserRouter>
  );
};

export const App = () => {
  return (
    <CacheProvider value={cacheRtl}>
      <ThemeProvider theme={theme}>
        <CssBaseline />
        <AuthProvider>
          <AppContent />
        </AuthProvider>
      </ThemeProvider>
    </CacheProvider>
  );
};
