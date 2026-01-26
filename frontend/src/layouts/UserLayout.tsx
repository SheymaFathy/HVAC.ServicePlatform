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
import { Logout as LogoutIcon, Home as HomeIcon, Build as BuildIcon, Add as AddIcon, List as ListIcon } from '@mui/icons-material';
import { useAuth } from '../contexts/AuthContext';

interface UserLayoutProps {
  children: ReactNode;
}

export const UserLayout = ({ children }: UserLayoutProps) => {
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
            منصة خدمات التكييف والتهوية
          </Typography>
          <Button
            color="inherit"
            endIcon={<BuildIcon />}
            onClick={() => navigate('/user/services')}
            sx={{ ml: 1, ...(isActive('/user/services') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            الخدمات
          </Button>
          <Button
            color="inherit"
            endIcon={<AddIcon />}
            onClick={() => navigate('/user/request')}
            sx={{ ml: 1, ...(isActive('/user/request') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            طلب خدمة
          </Button>
          <Button
            color="inherit"
            endIcon={<ListIcon />}
            onClick={() => navigate('/user/my-requests')}
            sx={{ ml: 1, ...(isActive('/user/my-requests') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            طلباتي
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
