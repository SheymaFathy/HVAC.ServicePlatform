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
import { Logout as LogoutIcon, Assignment as AssignmentIcon } from '@mui/icons-material';
import { useAuth } from '../contexts/AuthContext';

interface EngineerLayoutProps {
  children: ReactNode;
}

export const EngineerLayout = ({ children }: EngineerLayoutProps) => {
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
            منصة خدمات التكييف والتهوية - مهندس
          </Typography>
          <Button
            color="inherit"
            endIcon={<AssignmentIcon />}
            onClick={() => navigate('/engineer')}
            sx={{ ml: 1, ...(isActive('/engineer') && { backgroundColor: 'rgba(255, 255, 255, 0.1)' }) }}
          >
            الطلبات الموكلة لي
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
