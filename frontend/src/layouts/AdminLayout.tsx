import { ReactNode } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import {
  Box,
  AppBar,
  Toolbar,
  Typography,
  Button,
  Container,
} from '@mui/material';
import { Logout as LogoutIcon, Dashboard as DashboardIcon, Build as BuildIcon, Assignment as AssignmentIcon } from '@mui/icons-material';
import { useAuth } from '../contexts/AuthContext';

interface AdminLayoutProps {
  children: ReactNode;
}

export const AdminLayout = ({ children }: AdminLayoutProps) => {
  const { logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const handleLogout = (): void => {
    logout();
    navigate('/login');
  };

  const isActive = (path: string): boolean => {
    return location.pathname === path;
  };

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            منصة خدمات التكييف والتهوية - مدير
          </Typography>
          <Button
            color="inherit"
            endIcon={<DashboardIcon />}
            onClick={() => navigate('/admin/dashboard')}
            sx={{ ml: 1, ...(isActive('/admin/dashboard') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            لوحة التحكم
          </Button>
          <Button
            color="inherit"
            endIcon={<BuildIcon />}
            onClick={() => navigate('/admin/services')}
            sx={{ ml: 1, ...(isActive('/admin/services') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            إدارة الخدمات
          </Button>
          <Button
            color="inherit"
            endIcon={<AssignmentIcon />}
            onClick={() => navigate('/admin/requests')}
            sx={{ ml: 1, ...(isActive('/admin/requests') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            عرض كل الطلبات
          </Button>
          <Button
            color="inherit"
            endIcon={<LogoutIcon />}
            onClick={handleLogout}
          >
            تسجيل الخروج
          </Button>
        </Toolbar>
      </AppBar>
      <Container maxWidth="xl" sx={{ mt: 4, mb: 4, flex: 1 }}>
        {children}
      </Container>
    </Box>
  );
};
