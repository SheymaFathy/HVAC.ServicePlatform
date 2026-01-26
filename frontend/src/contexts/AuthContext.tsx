import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { authApi } from '../api/authApi';
import { LoginRequest, Role } from '../types';

interface AuthContextType {
  isAuthenticated: boolean;
  isLoading: boolean;
  role: Role | null;
  login: (credentials: LoginRequest) => Promise<Role>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [isAuthenticated, setIsAuthenticated] = useState<boolean>(false);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [role, setRole] = useState<Role | null>(null);

  useEffect(() => {
    // Check if token exists in localStorage
    const token = localStorage.getItem('token');
    const storedRole = localStorage.getItem('role') as Role | null;
    setIsAuthenticated(!!token);
    setRole(storedRole);
    setIsLoading(false);
  }, []);

  const decodeToken = (token: string): Role | null => {
    try {
      const base64Url = token.split('.')[1];
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      const jsonPayload = decodeURIComponent(
        atob(base64)
          .split('')
          .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
          .join('')
      );
      const decoded = JSON.parse(jsonPayload);
      const roleString = decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || decoded.role;
      if (roleString === 'Admin') return Role.Admin;
      if (roleString === 'Engineer') return Role.Engineer;
      if (roleString === 'User' || roleString === 'Customer') return Role.User;
      return null;
    } catch {
      return null;
    }
  };

  const login = async (credentials: LoginRequest): Promise<Role> => {
    const response = await authApi.login(credentials);
    const decodedRole = decodeToken(response.token);
    if (!decodedRole) {
      throw new Error('Failed to decode user role from token');
    }
    localStorage.setItem('token', response.token);
    localStorage.setItem('role', decodedRole);
    setIsAuthenticated(true);
    setRole(decodedRole);
    return decodedRole;
  };

  const logout = (): void => {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    setIsAuthenticated(false);
    setRole(null);
  };

  return (
    <AuthContext.Provider value={{ isAuthenticated, isLoading, role, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = (): AuthContextType => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
